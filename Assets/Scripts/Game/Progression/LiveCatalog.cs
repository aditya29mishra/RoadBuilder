using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace RoadBuilderGame
{
    public enum Launch { On, Soon, Hidden }

    /// <summary>
    /// Published prices and release dates of cars and worlds (<see cref="LiveConfig"/>). Anything not published keeps the value of its gate table.
    /// It only decides what can be bought: whatever a player already owns stays theirs, whatever is published.
    /// </summary>
    public static class LiveCatalog
    {
        public const int MaxPrice = 100000;     // the same limit as in Website/public/admin/settings.js
        public const string On = "on", Soon = "soon", Hidden = "hidden", DateFormat = "yyyy-MM-dd", StartVehicle = "vehicle-car";

        private struct Rule { public int coins; public Launch state; public DateTime opens; }
        private static readonly Dictionary<string, Rule> Rules = new Dictionary<string, Rule>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear() { Rules.Clear(); }

        /// <summary>The first car and the first world: always there and always free, so nobody can be locked out of the game.</summary>
        public static bool IsStarter(string id) => id == StartVehicle || id == WorldGateSO.StartWorld;

        /// <summary>Replaces everything published before. Wrong entries are skipped.</summary>
        public static void Set(LiveConfig.Item[] items)
        {
            Rules.Clear();
            if (items == null) return;
            foreach (var i in items)
            {
                if (i == null || string.IsNullOrEmpty(i.id) || IsStarter(i.id) || i.coins < 0 || i.coins > MaxPrice || !TryState(i.state, out var state)) continue;
                DateTime opens = DateTime.MaxValue;
                if (!string.IsNullOrEmpty(i.from) && !DateTime.TryParseExact(i.from, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out opens)) continue;
                Rules[i.id] = new Rule { coins = i.coins, state = state, opens = opens };
            }
        }

        private static bool TryState(string s, out Launch state)
        {
            state = s == Soon ? Launch.Soon : s == Hidden ? Launch.Hidden : Launch.On;
            return s == On || s == Soon || s == Hidden;
        }

        public static int Price(string id, int builtIn) => Rules.TryGetValue(id, out var r) ? r.coins : builtIn;

        /// <summary>Whether a car or world is on sale at this moment. "Soon" and "hidden" end by themselves at the start of the release day (UTC).</summary>
        public static Launch State(string id, DateTime utc)
        {
            if (string.IsNullOrEmpty(id) || IsStarter(id)) return Launch.On;
            if (Rules.TryGetValue(id, out var r)) return utc >= r.opens ? Launch.On : r.state;
            return BuiltInHidden(id) ? Launch.Hidden : Launch.On;
        }

        // A new car or world ships with "hidden" ticked in its gate table and is switched on from the admin page.
        private static bool BuiltInHidden(string id)
        {
            foreach (var g in VehicleGateSO.Load().gates) if (g.vehicleId == id) return g.hidden;
            foreach (var g in WorldGateSO.Load().gates) if (g.worldId == id) return g.hidden;
            return false;
        }

        /// <summary>The ids that are on sale; the full list when none is, so a daily challenge always has something to pick.</summary>
        public static string[] OnSale(string[] ids, DateTime utc)
        {
            if (ids == null || Array.TrueForAll(ids, i => State(i, utc) == Launch.On)) return ids;
            var open = Array.FindAll(ids, i => State(i, utc) == Launch.On);
            return open.Length > 0 ? open : ids;
        }
    }
}
