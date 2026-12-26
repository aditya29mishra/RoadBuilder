using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// The few things the game reports, and nothing about the person playing. The game knows only this class;
    /// the Firebase version lives in RB.Analytics and sets <see cref="Sink"/>. With no sink every call does nothing.
    /// </summary>
    public static class GameAnalytics
    {
        /// <summary>Event name and its values (string, long or double).</summary>
        public static Action<string, Dictionary<string, object>> Sink;

        public static void RunStart(string vehicle, string world, bool daily, bool revived)
        {
            if (Sink == null) return;
            Send("run_start", new Dictionary<string, object> { { "vehicle", Text(vehicle) }, { "world", Text(world) }, { "daily", daily ? 1L : 0L }, { "revived", revived ? 1L : 0L } });
        }

        public static void RunEnd(string vehicle, string world, float metres, float seconds, int coins, string outcome)
        {
            if (Sink == null) return;
            Send("run_end", new Dictionary<string, object>
            {
                { "vehicle", Text(vehicle) }, { "world", Text(world) }, { "metres", (long)Mathf.Max(0f, metres) }, { "seconds", (long)Mathf.Max(0f, seconds) },
                { "coins", (long)coins }, { "outcome", Text(outcome) },
            });
        }

        public static void AdReward(AdPlacement placement)
        {
            if (Sink == null) return;
            Send("reward_watched", new Dictionary<string, object> { { "placement", Text(placement.ToString()) } });
        }

        private static string Text(string s)
        {
            if (string.IsNullOrEmpty(s)) return "none";
            s = s.Trim().TrimEnd('!').ToLowerInvariant();
            return s.Length > 100 ? s.Substring(0, 100) : s;         // Google drops longer values
        }

        private static void Send(string name, Dictionary<string, object> values)
        {
            try { Sink(name, values); }
            catch (Exception e) { Debug.LogWarning("[Analytics] " + e.Message); }      // counting plays must never break a run
        }
    }
}
