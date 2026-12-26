using System;
using UnityEngine;

namespace RoadBuilderGame
{
    public enum CosmeticKind { Sticker, Colour, Trim }
    public enum WeeklyKind { Distance, CleanJumps, NearMisses, Flips, CoinsEarned, SpecialSurfaceMetres, BossDefeats }
    public enum AchievementMetric { LifetimeMetres, BossDefeats, MissionsDone, CleanJumps, VehiclesOwned, WorldsOwned, UpgradeLevels, MasteryLevels, BestRunMetres, DailyClaims }

    /// <summary>A cosmetic from the gem shop or the album. Mastery cosmetics are generated from the vehicle id and are not listed here.</summary>
    [Serializable] public struct CosmeticDef { public string id, label; public CosmeticKind kind; public Color color; [Tooltip("Gems to buy in the shop; 0 = not sold (album reward only).")] public int gems; }
    [Serializable] public struct WeeklyChallengeDef { public string id, label; public WeeklyKind kind; public int target, coins; }
    [Serializable] public struct AlbumDay { public int day; public int coins, gems; [Tooltip("Cosmetic id (optional cosmetic reward). Empty = a coin or gem reward.")] public string cosmeticId; }
    [Serializable] public struct AchievementDef { public string id, label; public AchievementMetric metric; public int target, gems; }
    [Serializable] public struct StageEventRule { [Tooltip("Matches when the stage event id contains this text (case-insensitive).")] public string idContains; public ProgressionEvent raises; }
    [Serializable] public struct RunBand { public int metres, minCoins, maxCoins; }

    /// <summary>What a finished run reports to the progression layer (one call per run end).</summary>
    public struct RunSummary
    {
        public string vehicleKey, worldId, surfaceId;
        public float distance;
        /// <summary>Metres of this run that an earlier settlement already counted (a revived run); 0 for a normal run.</summary>
        public float creditedDistance;
        public int cleanJumps, nearMisses, flips, coins;
        public bool finished, daily;
        public DateTime utc;
    }

    /// <summary>Rewards that wait and are handed over with one tap.</summary>
    public struct RewardBundle
    {
        public int coins, gems, count;
        public bool Any => count > 0;
        public void Add(int c, int g) { coins += c; gems += g; count++; }
    }

    public enum CalendarDayState { Taken, Ready, Future }

    /// <summary>One day of the gift calendar. What a future day holds is not told.</summary>
    public struct CalendarDay
    {
        public int day, coins, gems;
        public CalendarDayState state;
        public bool today;
        /// <summary>Paint or sticker gift ("" = none) and its colour.</summary>
        public string cosmeticId;
        public CosmeticKind cosmeticKind;
        public Color cosmeticColor;
    }

    /// <summary>One thing in the gem shop, for the vehicle in use.</summary>
    public struct ShopItem { public string id; public CosmeticKind kind; public Color color; public int gems; public bool owned, equipped, affordable; }
}
