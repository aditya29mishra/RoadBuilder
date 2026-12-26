using System.Collections.Generic;
using Firebase;
using Firebase.Analytics;
using Firebase.Extensions;
using UnityEngine;
using UnityEngine.Scripting;

[assembly: AlwaysLinkAssembly]      // nothing references this assembly, it plugs itself in below

namespace RoadBuilderGame.Analytics
{
    /// <summary>
    /// Sends GameAnalytics events to Google Analytics for Firebase, on a phone only. No user id, no user properties.
    /// The advertising and device ids are switched off in the manifest (ChildSafeManifest).
    /// </summary>
    public static class FirebaseAnalyticsSink
    {
        private const int MaxWaiting = 32;
        private static readonly List<KeyValuePair<string, Parameter[]>> Waiting = new List<KeyValuePair<string, Parameter[]>>();
        private static bool _ready;

        [Preserve, RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Begin()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            GameAnalytics.Sink = Log;
            // Check only: CheckAndFix could open a Google Play services window over a child's game.
            FirebaseApp.CheckDependenciesAsync().ContinueWithOnMainThread(t =>
            {
                if (t.IsFaulted || t.IsCanceled || t.Result != DependencyStatus.Available)
                {
                    Debug.LogWarning("[Analytics] Firebase is not available on this phone: " + (t.IsFaulted || t.IsCanceled ? "check failed" : t.Result.ToString()));
                    GameAnalytics.Sink = null; Waiting.Clear();
                    return;
                }
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                _ready = true;
                foreach (var e in Waiting) FirebaseAnalytics.LogEvent(e.Key, e.Value);
                Waiting.Clear();
                Debug.Log("[Analytics] Firebase ready");
            });
#endif
        }

        public static void Log(string name, Dictionary<string, object> values)
        {
            var p = Convert(values);
            if (_ready) FirebaseAnalytics.LogEvent(name, p);
            else if (Waiting.Count < MaxWaiting) Waiting.Add(new KeyValuePair<string, Parameter[]>(name, p));
        }

        private static Parameter[] Convert(Dictionary<string, object> values)
        {
            var list = new Parameter[values.Count]; int i = 0;
            foreach (var v in values)
                list[i++] = v.Value is long l ? new Parameter(v.Key, l) : v.Value is double d ? new Parameter(v.Key, d) : new Parameter(v.Key, v.Value.ToString());
            return list;
        }
    }
}
