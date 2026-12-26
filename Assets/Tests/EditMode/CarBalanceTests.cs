using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace RoadBuilderGame.Tests
{
    /// <summary>The car that keeps its nose down, whole flips in the air, the ten-day calendar page and the 2x on a gift.</summary>
    public class CarBalanceTests
    {
        [Test] public void Motor_GivesWay_BeforeTheCarTipsOver()
        {
            Assert.AreEqual(1f, CarBalance.Drive01(0f)); Assert.AreEqual(1f, CarBalance.Drive01(CarBalance.LiftFree));
            Assert.Less(CarBalance.Drive01(20f), 0.6f); Assert.AreEqual(0f, CarBalance.Drive01(45f));
        }

        [Test] public void Ramp_BackFlip_Edge_FrontFlip_SmallJump_Nothing()
        {
            Assert.AreEqual(1, CarBalance.TrickFor(40f, 1.3f, 3f)); Assert.AreEqual(-1, CarBalance.TrickFor(0f, 1f, 5f));
            Assert.AreEqual(0, CarBalance.TrickFor(40f, 0.5f, 3f), "too short"); Assert.AreEqual(0, CarBalance.TrickFor(15f, 1.3f, 3f), "a gentle hill"); Assert.AreEqual(0, CarBalance.TrickFor(0f, 1f, 1f), "a low edge");
        }

        [Test] public void Spin_EndsTheFlipInTime_OrTurnsBackEarly()
        {
            float turned = 0f, left = 1.2f; const float dt = 0.02f;
            while (left > 0.08f && turned < 335f) { turned += CarBalance.Spin(turned, left, out bool stop) * dt; Assert.IsFalse(stop); left -= dt; }
            Assert.GreaterOrEqual(turned, 330f);
            CarBalance.Spin(40f, 0.3f, out bool early); Assert.IsTrue(early); CarBalance.Spin(250f, 0.2f, out bool late); Assert.IsFalse(late, "past half way it goes on");
        }

        [Test] public void AirTime_IsTheFallTime() { Assert.AreEqual(1f, CarBalance.AirTime(0f, 5f, 10f), 0.001f); Assert.AreEqual(0f, CarBalance.AirTime(3f, 1f, 0f)); }

        [Test] public void RoadsCanBeDrawnOverTheGround_ButNotToItsFoot()
        {
            Assert.Less(RoadGround.RoadFloorY, -1.5f); Assert.Greater(RoadGround.RoadFloorY, -2.8f, "the screen ends about 3.2 m below the start road");
            Assert.Greater(RoadGround.SurfaceY, RoadGround.RoadFloorY);
        }

        private static List<CalendarDay> Days(int today, params int[] ready)
        {
            var l = new List<CalendarDay>();
            for (int d = 1; d <= 30; d++) l.Add(new CalendarDay { day = d, today = d == today, state = Array.IndexOf(ready, d) >= 0 ? CalendarDayState.Ready : d <= today ? CalendarDayState.Taken : CalendarDayState.Future });
            return l;
        }

        [Test] public void Calendar_ShowsTenDays_AndNeverHidesAWaitingGift()
        {
            Assert.AreEqual(0, AlbumService.PageStart(Days(1, 1), 10)); Assert.AreEqual(0, AlbumService.PageStart(Days(10), 10)); Assert.AreEqual(10, AlbumService.PageStart(Days(11, 11), 10));
            Assert.AreEqual(0, AlbumService.PageStart(Days(12, 4, 12), 10), "day 4 still waits"); Assert.AreEqual(20, AlbumService.PageStart(Days(30, 30), 10));
        }

        [Test] public void DoubleGift_HasItsOwnDailyLimit()
        {
            var now = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc); var t = ScriptableObject.CreateInstance<ProgressionTuningSO>(); var p = new PlayerProfile();
            var o = new AdOffers(p, t, new EditorFakeAdService(), () => now);
            for (int i = 0; i < t.doubleGiftPerDay; i++) Assert.IsTrue(o.TryOffer(AdPlacement.DoubleGift, null));
            Assert.IsFalse(o.CanOffer(AdPlacement.DoubleGift)); Assert.IsTrue(o.CanOffer(AdPlacement.DoubleCoins));
            now = now.AddDays(1); Assert.IsTrue(o.CanOffer(AdPlacement.DoubleGift));
            Assert.IsFalse(new AdOffers(p, t, new NoOpAdService(), () => now).CanOffer(AdPlacement.DoubleGift), "no ad provider, no button");
        }
    }
}
