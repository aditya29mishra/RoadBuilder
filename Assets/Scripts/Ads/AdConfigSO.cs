using UnityEngine;

namespace RoadBuilderGame.Ads
{
    /// <summary>Which rewarded ad unit to use. The AdMob app id lives in Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset.</summary>
    [CreateAssetMenu(menuName = "Road Builder/Ad Config")]
    public sealed class AdConfigSO : ScriptableObject
    {
        public const string ResourcePath = "Ads/AdConfig";
        /// <summary>Google's public sample unit: always a test ad, never earns, safe to tap.</summary>
        public const string TestRewardedUnit = "ca-app-pub-3940256099942544/5224354917";

        [Tooltip("Keep on until the final Play Store build. Development builds always use test ads.")]
        public bool useTestAds = true;
        [Tooltip("The real rewarded ad unit id from AdMob (has a / in it).")]
        public string androidRewardedUnitId = "";

        /// <summary>The unit to load, or empty when no ad may be shown. A development build can never load a real ad.</summary>
        public string RewardedUnit(bool developmentBuild)
        {
            if (useTestAds || developmentBuild) return TestRewardedUnit;
            return string.IsNullOrWhiteSpace(androidRewardedUnitId) ? "" : androidRewardedUnitId.Trim();
        }
    }
}
