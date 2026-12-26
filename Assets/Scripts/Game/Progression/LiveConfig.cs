using System;
using UnityEngine;
using UnityEngine.Networking;

namespace RoadBuilderGame
{
    /// <summary>
    /// Settings published from the admin page (Website/public/admin): daily gifts, ad limits, daily challenge coins, prices and release dates of cars and worlds.
    /// The game downloads one public document, keeps the last good copy and works without internet. Every value is checked here again:
    /// a wrong value is skipped and the built-in one stays. No player information is sent.
    /// </summary>
    public static class LiveConfig
    {
        public const string Url = "https://firestore.googleapis.com/v1/projects/road-builder-racer/databases/(default)/documents/config/live";
        // The same limits as in Website/public/admin/settings.js.
        public const int MaxCoins = 1000, MaxGems = 5, MaxAds = 10;
        // How old the settings may get before the game asks again (each question counts toward Firebase's free daily limit). Test builds ask at every start.
#if TEST_BUILD || UNITY_EDITOR
        private const double RefreshHours = 0;
#else
        private const double RefreshHours = 3;
#endif

        // -1 = not in the download, so the built-in value stays.
        [Serializable] public class Settings { public Ads ads = new Ads(); public Daily dailyChallenge = new Daily(); public Gift[] calendar = Array.Empty<Gift>(); public Item[] catalog = Array.Empty<Item>(); }
        [Serializable] public class Ads { public bool enabled = true; public int doubleCoinsPerDay = -1, revivePerRun = -1, doubleGiftPerDay = -1, extraDailyPerDay = -1; }
        [Serializable] public class Daily { public int coinsMin = -1, coinsMax = -1; }
        [Serializable] public class Gift { public int day = -1, coins = -1, gems = -1; public string item = ""; }

        /// <summary>One car or world: price, "on" / "soon" / "hidden", and the day (yyyy-MM-dd, UTC) it opens by itself. Only what differs from the built-in values is published.</summary>
        [Serializable] public class Item { public string id = ""; public int coins = -1; public string state = "", from = ""; }

        // The shape of a Firestore answer.
        [Serializable] private class Doc { public Fields fields; }
        [Serializable] private class Fields { public Text payload; }
        [Serializable] private class Text { public string stringValue; }

        /// <summary>New settings are in use. Raised on the main thread.</summary>
        public static event Action Changed;

        private static bool _loading;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { Changed = null; _loading = false; Application.focusChanged -= OnFocus; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Begin() { Application.focusChanged += OnFocus; RefreshIfOld(); }

        private static void OnFocus(bool focused) { if (focused) RefreshIfOld(); }
        private static void RefreshIfOld() { double age = SaveService.LiveConfigAgeHours(); if (age < 0 || age >= RefreshHours) Refresh(); }     // below 0: the phone's clock was changed

        public static void Refresh()
        {
            if (_loading || !Application.isPlaying) return;
            _loading = true;
            var web = UnityWebRequest.Get(Url); web.timeout = 10;
            web.SendWebRequest().completed += _ =>
            {
                _loading = false;
                bool ok = web.result == UnityWebRequest.Result.Success, empty = web.responseCode == 404; string text = ok ? web.downloadHandler.text : null;
                web.Dispose();
                if (ok || empty) SaveService.MarkLiveConfigChecked();
                if (!ok) return;                        // offline or nothing published: keep what we have
                Use(ReadAnswer(text));
            };
        }

        private static void Use(string payload)
        {
            if (string.IsNullOrEmpty(payload) || payload == SaveService.ReadLiveConfig() || !Apply(payload, ProgressionTuningSO.Load())) return;
            SaveService.SaveLiveConfig(payload);
            Changed?.Invoke();
        }

        /// <summary>The settings text inside a Firestore answer, or null.</summary>
        public static string ReadAnswer(string answer)
        {
            try { return JsonUtility.FromJson<Doc>(answer)?.fields?.payload?.stringValue; }
            catch (ArgumentException) { return null; }
        }

        public static void ApplySaved(ProgressionTuningSO t) { var s = SaveService.ReadLiveConfig(); if (!string.IsNullOrEmpty(s)) Apply(s, t); }

        /// <summary>Copies every valid value into <paramref name="t"/>. False when the text cannot be read at all.</summary>
        public static bool Apply(string payload, ProgressionTuningSO t)
        {
            Settings s;
            try { s = JsonUtility.FromJson<Settings>(payload); } catch (ArgumentException) { return false; }
            if (s == null) return false;

            if (s.ads != null)
            {
                t.doubleCoinsPerDay = Limit(s.ads, s.ads.doubleCoinsPerDay, t.doubleCoinsPerDay);
                t.revivePerRun = Limit(s.ads, s.ads.revivePerRun, t.revivePerRun);
                t.doubleGiftPerDay = Limit(s.ads, s.ads.doubleGiftPerDay, t.doubleGiftPerDay);
                t.extraDailyRewardPerDay = Limit(s.ads, s.ads.extraDailyPerDay, t.extraDailyRewardPerDay);
            }
            var c = s.dailyChallenge;
            if (c != null && In(c.coinsMin, MaxCoins) && In(c.coinsMax, MaxCoins) && c.coinsMin <= c.coinsMax) { t.dailyCoinsMin = c.coinsMin; t.dailyCoinsMax = c.coinsMax; }

            LiveCatalog.Set(s.catalog);
            if (s.calendar != null && t.album != null)
                foreach (var g in s.calendar)
                {
                    if (g == null || g.day < 1 || g.day > t.album.Length || !In(g.coins, MaxCoins) || !In(g.gems, MaxGems)) continue;
                    string item = g.item ?? "";
                    if (item.Length == 0 ? g.coins + g.gems == 0 : !Array.Exists(t.cosmetics, x => x.id == item)) continue;     // an empty gift, or an item this version does not have
                    t.album[g.day - 1] = new AlbumDay { day = g.day, coins = g.coins, gems = g.gems, cosmeticId = item };
                }
            return true;
        }

        private static bool In(int v, int max) => v >= 0 && v <= max;
        private static int Limit(Ads a, int v, int builtIn) => !a.enabled ? 0 : In(v, MaxAds) ? v : builtIn;

        public static Settings From(ProgressionTuningSO t) => new Settings
        {
            ads = new Ads { doubleCoinsPerDay = t.doubleCoinsPerDay, revivePerRun = t.revivePerRun, doubleGiftPerDay = t.doubleGiftPerDay, extraDailyPerDay = t.extraDailyRewardPerDay },
            dailyChallenge = new Daily { coinsMin = t.dailyCoinsMin, coinsMax = t.dailyCoinsMax },
            calendar = Array.ConvertAll(t.album, d => new Gift { day = d.day, coins = d.coins, gems = d.gems, item = d.cosmeticId ?? "" }),
        };
    }
}
