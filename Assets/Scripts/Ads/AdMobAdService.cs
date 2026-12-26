using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;
using UnityEngine.Scripting;

[assembly: AlwaysLinkAssembly]      // nothing references this assembly, it plugs itself in below

namespace RoadBuilderGame.Ads
{
    /// <summary>
    /// Rewarded ads through AdMob. Every player is treated as a child: G rated, no personalised ads (Google Play Families).
    /// One ad is kept loaded. The SDK calls back on other threads, so each callback is moved to the main thread first.
    /// </summary>
    public sealed class AdMobAdService : IAdService
    {
        private const float MaxAdAge = 55f * 60f;                    // Google drops a loaded ad after an hour
        private const float FirstRetry = 10f, LongestRetry = 300f;

        private static AdMobAdService _instance;

        private readonly string _unit;
        private RewardedAd _ad;
        private bool _ready, _loading, _showing, _earned;
        private float _loadedAt, _retryAt, _retryWait = FirstRetry;
        private Action<bool> _onResult;

        public event Action ReadyChanged;

        [Preserve, RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            AdOffers.ServiceFactory = Create;                        // the Editor keeps its instant fake ad
#endif
        }

        private static IAdService Create()
        {
            if (_instance != null) return _instance;
            var config = Resources.Load<AdConfigSO>(AdConfigSO.ResourcePath);
            string unit = config != null ? config.RewardedUnit(Debug.isDebugBuild) : "";
            if (unit.Length == 0) return null;                       // not set up: no offers instead of broken buttons
            return _instance = new AdMobAdService(unit);
        }

        private AdMobAdService(string unit)
        {
            _unit = unit;
            MobileAds.SetRequestConfiguration(ChildSafe());          // before Initialize, which may already ask for ads
            _loading = true;                                         // no load before the SDK is up and the first-party id is off
            MobileAds.Initialize(_ => OnMain(() =>
            {
                var c = ChildSafe(); c.PublisherFirstPartyIdEnabled = false;      // on a phone the SDK throws when this one is set before it has started
                MobileAds.SetRequestConfiguration(c);
                _loading = false; Load();
            }));
        }

        private static RequestConfiguration ChildSafe() => new RequestConfiguration
        {
            AgeRestrictedTreatment = AgeRestrictedTreatment.Child,
            MaxAdContentRating = MaxAdContentRating.G,
            PublisherPrivacyPersonalizationState = PublisherPrivacyPersonalizationState.Disabled,
        };

        private static void OnMain(Action a) { MobileAdsEventExecutor.ExecuteInUpdate(a); }

        public bool IsRewardedReady(AdPlacement placement)
        {
            if (_showing) return false;
            if (_ready && Time.realtimeSinceStartup - _loadedAt < MaxAdAge && _ad.CanShowAd()) return true;
            if (_ready) Drop();
            if (Time.realtimeSinceStartup >= _retryAt) Load();
            return false;
        }

        public void ShowRewarded(AdPlacement placement, Action<bool> onResult)
        {
            if (!IsRewardedReady(placement)) { onResult?.Invoke(false); return; }
            _showing = true; _earned = false; _onResult = onResult;
            _ad.Show(_ => OnMain(() => _earned = true));
        }

        private void Load()
        {
            if (_loading || _ready || _showing) return;
            _loading = true;
            RewardedAd.Load(_unit, new AdRequest(), (ad, error) => OnMain(() => Loaded(ad, error)));
        }

        private void Loaded(RewardedAd ad, LoadAdError error)
        {
            _loading = false;
            if (error != null || ad == null)
            {
                _retryAt = Time.realtimeSinceStartup + _retryWait;    // offline is normal: wait longer each time
                _retryWait = Mathf.Min(LongestRetry, _retryWait * 2f);
                return;
            }
            _retryWait = FirstRetry;
            _ad = ad; _ready = true; _loadedAt = Time.realtimeSinceStartup;
            ad.OnAdFullScreenContentClosed += () => OnMain(Finish);
            ad.OnAdFullScreenContentFailed += _ => OnMain(Finish);
            ReadyChanged?.Invoke();
        }

        /// <summary>The ad is gone from the screen: pay out (or not) once, then fetch the next one.</summary>
        private void Finish()
        {
            if (!_showing) return;
            var done = _onResult; bool earned = _earned;
            _showing = false; _onResult = null;
            Drop();
            Load();
            done?.Invoke(earned);
        }

        private void Drop()
        {
            _ready = false;
            if (_ad != null) { _ad.Destroy(); _ad = null; }
        }
    }
}
