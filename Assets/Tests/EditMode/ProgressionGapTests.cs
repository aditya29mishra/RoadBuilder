using System;
using NUnit.Framework;
using UnityEngine;

namespace RoadBuilderGame.Tests
{
    /// <summary>Section D gap work: tiers and prices, profiles, mastery rewards, gates, earnings, scrap, daily/weekly/album/gems.</summary>
    public class ProgressionGapTests
    {
        private static readonly DateTime Day = new DateTime(2026, 11, 18, 12, 0, 0, DateTimeKind.Utc);   // a Wednesday

        private static PlayerProfile Fresh() { var p = new PlayerProfile(); p.Sanitize(); return p; }

        [Test] public void Gates_CoverEveryCatalogueVehicleWorldAndSurface()
        {
            var cat = AssetCatalog.Load();
            Assert.IsNotNull(cat);
            var vg = VehicleGateSO.CreateInstance<VehicleGateSO>(); var wg = ScriptableObject.CreateInstance<WorldGateSO>(); var sg = ScriptableObject.CreateInstance<SurfaceGateSO>();
            foreach (var e in cat.entries)
            {
                if (e.kind == CatalogKind.Vehicle) Assert.IsTrue(vg.TryGet(e.id, out _), "vehicle gate " + e.id);
                if (e.kind == CatalogKind.World) Assert.IsTrue(wg.TryGet(e.id, out _), "world gate " + e.id);
                if (e.kind == CatalogKind.Surface) Assert.IsTrue(sg.TryGet(e.id, out _), "surface gate " + e.id);
            }
        }

        [Test] public void VehiclePrices_SliceAndBlueprintAnchors()
        {
            var vg = ScriptableObject.CreateInstance<VehicleGateSO>();
            void Chk(string id, int c) { Assert.IsTrue(vg.TryGet(id, out var g)); Assert.AreEqual(0, g.unlockMetres, id + " asks for coins only"); Assert.AreEqual(c, g.coins, id); }
            Chk("vehicle-car", 0); Chk("vehicle-sports-car", 600); Chk("vehicle-monster-truck", 2000); Chk("vehicle-bicycle", 1500);
            Chk("vehicle-dune-buggy", 4000); Chk("vehicle-race-car", 8000); Chk("vehicle-tank", 28000); Chk("vehicle-moon-rover", 50000);
        }

        [Test] public void Profiles_NoVehicleIsStrictlyBetterThanAnother()
        {
            var ps = VehicleProfileSO.Defaults();
            Assert.AreEqual(32, ps.Length);
            foreach (var a in ps) foreach (var b in ps) if (a != b) Assert.IsFalse(VehicleProfileSO.StrictlyBetter(a, b), a.vehicleId + " beats " + b.vehicleId);
        }

        [Test] public void Profiles_DifferentDrawingStrategies()
        {
            var so = ScriptableObject.CreateInstance<VehicleProfileSO>();
            var bike = so.Find("vehicle-bicycle"); var tank = so.Find("vehicle-tank");
            Assert.Less(bike.ink, 1f); Assert.Less(bike.flip, 1f);
            Assert.Greater(tank.impact, 1.4f); Assert.Less(tank.speed, 1f); Assert.IsTrue(tank.crushesFragile);
            Assert.Less(so.Find("vehicle-moon-rover").accel, 0.7f);
        }

        [Test] public void Mastery_GrantsStickerColourTrim_DuplicateGivesCoins()
        {
            var p = Fresh(); var t = ScriptableObject.CreateInstance<ProgressionTuningSO>();
            MasteryService.RecordDistance(p, t, "vehicle-bicycle", 20000f);
            foreach (var id in new[] { "sticker:vehicle-bicycle", "colour:vehicle-bicycle", "trim:vehicle-bicycle" }) Assert.IsTrue(Cosmetics.Owned(p, id), id);
            Assert.IsTrue(Cosmetics.IsEquipped(p, "vehicle-bicycle", "colour:vehicle-bicycle"));
            int before = p.coins;
            Assert.IsFalse(Cosmetics.Grant(p, t, "sticker:vehicle-bicycle"));
            Assert.AreEqual(before + t.duplicateCoins, p.coins);
        }

        [Test] public void Goals_FragileAndLowGravityCountersCreditTheActiveVehicle()
        {
            var p = Fresh(); var t = ScriptableObject.CreateInstance<ProgressionTuningSO>();
            ProgressionEvents.ActiveVehicle = "vehicle-tank";
            ProgressionEvents.Record(p, ProgressionEvent.FragileBroken, 20);
            Assert.IsTrue(MasteryService.GoalDone(p, t, "vehicle-tank", "fragile-breaks"));
            Assert.IsTrue(Cosmetics.CheckGoal(p, t, "vehicle-tank"));
            Assert.IsTrue(Cosmetics.Owned(p, Cosmetics.GoalStickerId("vehicle-tank")));
            RunProgress.Record(p, t, null, new RunSummary { vehicleKey = "vehicle-moon-rover", worldId = "world-moon", distance = 5200f, utc = Day });
            Assert.IsTrue(MasteryService.GoalDone(p, t, "vehicle-moon-rover", "low-gravity-stages"));
            ProgressionEvents.ActiveVehicle = "";
        }

        [Test] public void Save_V3_TurnsScrapIntoCoins_AndOpensTheStartWorld()
        {
            var p = new PlayerProfile { version = 3, coins = 100, scrap = 12 };
            p.unlockedWorldIds.Clear(); p.unlockedWorldIds.Add("world-moon");
            p.Sanitize();
            Assert.AreEqual(220, p.coins); Assert.AreEqual(0, p.scrap);
            Assert.Contains("world-moon", p.unlockedWorldIds); Assert.Contains(WorldGateSO.StartWorld, p.unlockedWorldIds);
            p.Sanitize(); Assert.AreEqual(220, p.coins, "paid once");
        }

        [Test] public void NewPlayer_OwnsOnlyTheStartWorld_EverythingElseCostsCoins()
        {
            var p = Fresh(); int free = 0; int last = -1;
            foreach (var table in new[] { WorldGateSO.Defaults(), WorldGateSO.Load().gates })
            {
                free = 0; last = -1;
                foreach (var g in table)
                {
                    Assert.AreEqual(0, g.unlockMetres, g.worldId); Assert.AreEqual(ExtraGate.None, g.extra, g.worldId);
                    Assert.Greater(g.coins, last, g.worldId + " must cost more than the world before"); last = g.coins;
                    if (g.coins == 0) free++;
                }
                Assert.AreEqual(1, free);
            }
            var wg = ScriptableObject.CreateInstance<WorldGateSO>();
            Assert.IsFalse(GateText.WorldLocked(p, wg, WorldGateSO.StartWorld)); Assert.IsTrue(GateText.WorldLocked(p, wg, "world-christmas"));
            foreach (var g in SurfaceGateSO.Load().gates) { Assert.AreEqual(0, g.unlockMetres, g.surfaceId); Assert.AreEqual(ExtraGate.None, g.extra, g.surfaceId); }
            foreach (var g in VehicleGateSO.Load().gates) Assert.AreEqual(0, g.unlockMetres, g.vehicleId);
        }

        [Test] public void SurfaceGates_CostCoins()
        {
            var p = Fresh(); var sg = ScriptableObject.CreateInstance<SurfaceGateSO>();
            Assert.IsFalse(GateService.TryUnlockSurface(p, sg, "surface-ice"));
            p.coins = 5000;
            Assert.IsTrue(GateService.TryUnlockSurface(p, sg, "surface-ice"));
            Assert.AreEqual(5000 - 2200, p.coins);
            Assert.AreEqual("", GateText.Surface(p, sg, "surface-ice"));
            Assert.AreEqual(SurfaceCategory.Exotic, sgCat(sg, "surface-cloud"));
        }
        private static SurfaceCategory sgCat(SurfaceGateSO s, string id) { s.TryGet(id, out var g); return g.category; }

        [Test] public void WorldGates_LavaAndRhythmFallbackAndWater()
        {
            var p = Fresh(); var t = ProgressionTuningSO.Load();
            Assert.AreEqual(0, GateCounters.Value(p, ExtraGate.SurviveLava));
            RunProgress.Record(p, t, null, new RunSummary { vehicleKey = "vehicle-car", worldId = "world-rolling-hills", surfaceId = "surface-river", distance = 3200f, utc = Day });
            Assert.AreEqual(0, GateCounters.Value(p, ExtraGate.SurviveLava), "lava has real raisers: a long run on river does not count");
            Assert.GreaterOrEqual(GateCounters.Value(p, ExtraGate.RhythmChallenge), t.fallbackForMissingEvents && !GateCounters.RhythmEventExists() ? 1 : 0);
            RunProgress.Record(p, t, null, new RunSummary { vehicleKey = "vehicle-car", worldId = "world-volcano", surfaceId = "surface-lava-crust", distance = 600f, utc = Day });
            Assert.AreEqual(1, GateCounters.Value(p, ExtraGate.SurviveLava), "driving a lava surface 500 m counts");
            Assert.GreaterOrEqual(GateCounters.Value(p, ExtraGate.WaterMastery), 1);
            Assert.AreEqual(1, GateCounters.MasteredWorlds(p, t));
        }

        [Test] public void Earnings_MedianProfileMeetsD5Bands_AndOldChestsDidNot()
        {
            var g = GameplayTuning.Load(); var t = ProgressionTuningSO.Load();
            foreach (var b in t.runBands)
            {
                float c = EarningsModel.Expected(g, EarningsModel.Profile.Median, b.metres);
                Assert.That(c, Is.InRange(b.minCoins, b.maxCoins), b.metres + " m");
            }
            Assert.Greater(EarningsModel.UncappedChests(g, 8000f), 5000f);   // the old quadratic chest formula alone
        }

        [Test] public void PlayerLevel_BarAndGifts()
        {
            var p = Fresh(); var t = ScriptableObject.CreateInstance<ProgressionTuningSO>(); var c = new ProgressionController(p) { T = t, Utc = () => Day, Local = () => Day };
            Assert.AreEqual(1, PlayerLevel.Of(t, 0f)); Assert.AreEqual(1, PlayerLevel.Of(t, 249f)); Assert.AreEqual(2, PlayerLevel.Of(t, 250f)); Assert.AreEqual(3, PlayerLevel.Of(t, 750f));
            Assert.IsFalse(c.Rewards(false).Any, "a new player has nothing to collect");
            p.lifetimeDistance = 760f;
            int coins = p.coins; var shown = c.Rewards(false);
            Assert.IsTrue(shown.Any); Assert.AreEqual(coins, p.coins, "looking pays nothing");
            var paid = c.Rewards(true);
            Assert.AreEqual(shown.coins, paid.coins); Assert.AreEqual(shown.gems, paid.gems);
            Assert.AreEqual(coins + paid.coins, p.coins);
            Assert.IsFalse(c.Rewards(false).Any, "paid once");
        }

        [Test] public void RewardPopup_ShowsExactlyWhatItPays()
        {
            var p = Fresh(); var c = new ProgressionController(p) { Utc = () => Day, Local = () => Day };
            p.bestDistance = 2600f;
            RunProgress.Record(p, c.T, null, new RunSummary { vehicleKey = "vehicle-car", worldId = WorldGateSO.StartWorld, distance = 7000f, cleanJumps = 60, nearMisses = 40, flips = 30, coins = 3000, utc = Day });
            p.lifetimeDistance = 7000f; p.weeklyTokens = 2;
            DailyChallenge.SubmitScore(p, Day, 500);
            var shown = c.Rewards(false); int coins = p.coins, gems = p.gems;
            c.Rewards(true);
            Assert.AreEqual(coins + shown.coins, p.coins); Assert.AreEqual(gems + shown.gems, p.gems);
        }

        [Test] public void Calendar_HidesTheFuture_AndStartsAgainAfterTheLastDay()
        {
            var p = Fresh(); var day = Day; var c = new ProgressionController(p) { Utc = () => day, Local = () => day };
            var list = new System.Collections.Generic.List<CalendarDay>(); c.Calendar(list);
            Assert.AreEqual(30, list.Count); Assert.AreEqual(CalendarDayState.Ready, list[0].state); Assert.IsTrue(list[0].today);
            for (int i = 1; i < 30; i++) { Assert.AreEqual(CalendarDayState.Future, list[i].state); Assert.AreEqual(0, list[i].coins); Assert.AreEqual("", list[i].cosmeticId); }
            Assert.IsTrue(c.OpenDay(1)); Assert.IsFalse(c.OpenDay(1)); Assert.IsFalse(c.OpenDay(2)); Assert.IsFalse(c.CalendarWaiting());
            day = Day.AddDays(40); for (int d = 2; d <= 30; d++) Assert.IsTrue(c.OpenDay(d), "day " + d);
            c.Calendar(list); Assert.AreEqual(CalendarDayState.Ready, list[0].state, "a new month begins");
        }

        [Test] public void ResultStars() 
        {
            Assert.AreEqual(3, RunResult.StarsFor(10f, 0f, false)); Assert.AreEqual(1, RunResult.StarsFor(100f, 1000f, false));
            Assert.AreEqual(2, RunResult.StarsFor(600f, 1000f, false)); Assert.AreEqual(3, RunResult.StarsFor(1001f, 1000f, false)); Assert.AreEqual(3, RunResult.StarsFor(1f, 1000f, true));
        }

        [Test] public void Leaderboard_KeepsTopTenPerDay()
        {
            var p = Fresh();
            for (int i = 1; i <= 15; i++) LeaderboardService.Submit(p, "2026-11-18", i * 10, "vehicle-car", 10);
            var top = LeaderboardService.Top(p, "2026-11-18", 10);
            Assert.AreEqual(10, top.Count); Assert.AreEqual(150, top[0].score); Assert.AreEqual(60, top[9].score);
            Assert.AreEqual(10, p.dailyBoard.Count);
        }

        [Test] public void DailyForcedEvents_HookCarriesTheIds()
        {
            ForcedEvents.Current = new FixedForcedEventList(new[] { "EVT-ICE", "EVT-MUD" });
            Assert.IsTrue(ForcedEvents.Active); Assert.AreEqual("EVT-MUD", ForcedEvents.Current.EventIds[1]);
            ForcedEvents.Current = null; Assert.IsFalse(ForcedEvents.Active);
        }

        [Test] public void Weekly_ChallengesProgressClaimAndTokens()
        {
            var p = Fresh(); var t = ScriptableObject.CreateInstance<ProgressionTuningSO>();
            var list = WeeklyService.Challenges(t, Day);
            Assert.AreEqual(5, list.Count);
            RunProgress.Record(p, t, null, new RunSummary { vehicleKey = "vehicle-car", distance = 7000f, cleanJumps = 50, nearMisses = 30, flips = 25, coins = 2000, utc = Day });
            WeeklyService.AddProgress(p, Day, WeeklyKind.BossDefeats, 1);
            int claimed = 0;
            foreach (var d in list) if (WeeklyService.Claim(p, t, Day, d.id)) claimed++;
            Assert.GreaterOrEqual(claimed, 4);
            Assert.IsFalse(WeeklyService.Claim(p, t, Day, list[0].id), "once");
            p.weeklyTokens = t.weeklyTokensNeeded;
            Assert.IsTrue(WeeklyService.ClaimTokens(p, t, Day)); Assert.IsFalse(WeeklyService.ClaimTokens(p, t, Day));
            WeeklyService.Roll(p, Day.AddDays(7)); Assert.AreEqual(0, p.weeklyTokens);
        }

        [Test] public void Album_ThirtyDays_TwentyFreeTenCosmetic_AlwaysClaimable()
        {
            var t = ScriptableObject.CreateInstance<ProgressionTuningSO>(); var p = Fresh();
            Assert.AreEqual(30, t.album.Length);
            int cos = 0; foreach (var d in t.album) if (!string.IsNullOrEmpty(d.cosmeticId)) cos++;
            Assert.AreEqual(10, cos);
            Assert.IsTrue(AlbumService.Claim(p, t, Day, 1));
            Assert.IsFalse(AlbumService.Claim(p, t, Day, 5), "day 5 not reached yet");
            var later = Day.AddDays(200);
            for (int d = 1; d <= 30; d++) AlbumService.Claim(p, t, later, d);
            Assert.AreEqual(0, AlbumService.ClaimableCount(p, t, later));
            Assert.IsTrue(Cosmetics.Owned(p, "paint-gold"));
        }

        [Test] public void Achievements_PayGemsOnce()
        {
            var p = Fresh(); var t = ProgressionTuningSO.Load(); p.lifetimeDistance = 1200;
            Assert.IsTrue(AchievementService.Claim(p, t, "ach-dist-1k")); Assert.AreEqual(1, p.gems);
            Assert.IsFalse(AchievementService.Claim(p, t, "ach-dist-1k"));
        }

        [Test] public void FirstHour_TicksItselfAndClaims()
        {
            var p = Fresh(); var t = ProgressionTuningSO.Load();
            Assert.IsFalse(FirstHourTracker.IsDone(p, "first-500m"));
            p.bestDistance = 600;
            Assert.IsTrue(FirstHourTracker.IsDone(p, "first-500m"));
            Assert.IsTrue(FirstHour.Claim(p, t, "first-500m")); Assert.AreEqual(PlayerProfile.StartCoins + 500, p.coins);
        }

        [Test] public void Shop_BuysWithGems_WearsAndTakesOff()
        {
            var p = Fresh(); var c = new ProgressionController(p) { SelectedVehicle = "vehicle-car" };
            Assert.IsFalse(c.UseShopItem("paint-sunset"), "no gems");
            p.gems = 5;
            Assert.IsTrue(c.UseShopItem("paint-sunset")); Assert.AreEqual(0, p.gems); Assert.IsTrue(Cosmetics.IsEquipped(p, "vehicle-car", "paint-sunset"));
            Assert.IsTrue(c.UseShopItem("paint-sunset")); Assert.IsFalse(Cosmetics.IsEquipped(p, "vehicle-car", "paint-sunset")); Assert.AreEqual(0, p.gems);
            Assert.IsFalse(c.UseShopItem("paint-trip-1"), "calendar gifts are not for sale");
            var list = new System.Collections.Generic.List<ShopItem>(); c.Shop(list);
            Assert.That(list.Count, Is.InRange(5, 16)); foreach (var i in list) Assert.IsTrue(i.gems > 0 || i.owned, i.id);
        }

        [Test] public void SaveMigration_V2_KeepsFreeVehiclesAndSurface()
        {
            var p = new PlayerProfile { version = 2, selectedSurfaceId = "surface-gravel" };
            p.Sanitize();
            Assert.AreEqual(PlayerProfile.CurrentVersion, p.version);
            Assert.Contains("vehicle-bicycle", p.unlockedVehicleIds); Assert.Contains("surface-gravel", p.unlockedSurfaceIds);
            Assert.IsNotNull(p.cosmeticsOwned); Assert.IsNotNull(p.claims); Assert.IsNotNull(p.dailyBoard);
        }
    }
}
