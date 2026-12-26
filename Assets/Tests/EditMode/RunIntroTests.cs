using NUnit.Framework;
using UnityEngine;

namespace RoadBuilderGame.Tests
{
    /// <summary>The held start, the arrival curve on Home, and the messages the UI listens to.</summary>
    public class RunIntroTests
    {
        private const float Dt = 1f / 60f;

        private static float ReleaseTime(RunIntro r)
        {
            float t = 0f; int released = 0; float at = -1f;
            for (int i = 0; i < 300; i++) { t += Dt; if (r.Tick(Dt)) { released++; at = t; } }
            Assert.AreEqual(1, released, "released exactly once"); Assert.IsFalse(r.Held);
            return at;
        }

        [Test] public void Menu_IsHeldLong_AndAnnounced()
        {
            foreach (var from in new[] { ScreenState.HomeDashboard, ScreenState.GarageMenu, ScreenState.StageSelect, ScreenState.Calendar })
            {
                var r = new RunIntro(); r.Begin(from, 0.9f, 0.25f);
                Assert.IsTrue(r.Held); Assert.IsTrue(r.Announced); Assert.AreEqual(0.9f, r.Seconds);
                Assert.AreEqual(0.9f, ReleaseTime(r), 2f * Dt);
            }
        }

        [Test] public void RetryOrRevive_IsHeldShort_AndSilent()
        {
            var r = new RunIntro(); r.Begin(ScreenState.GameOver, 0.9f, 0.25f);
            Assert.IsTrue(r.Held); Assert.IsFalse(r.Announced);
            Assert.AreEqual(0.25f, ReleaseTime(r), 2f * Dt);
        }

        [Test] public void RebuiltWhileRacing_IsReleasedOnTheFirstFrame()
        {
            var r = new RunIntro(); r.Begin(ScreenState.Playing, 0.9f, 0.25f);
            Assert.IsFalse(r.Announced); Assert.IsTrue(r.Tick(Dt)); Assert.IsFalse(r.Tick(Dt));
        }

        [Test] public void Pause_StopsTheHold_AndAHitchDoesNotEatIt()
        {
            var r = new RunIntro(); r.Begin(ScreenState.HomeDashboard, 0.9f, 0.25f);
            for (int i = 0; i < 500; i++) Assert.IsFalse(r.Tick(0f));
            Assert.AreEqual(0f, r.Progress01);
            Assert.IsFalse(r.Tick(3f)); Assert.LessOrEqual(r.Elapsed, RunIntro.MaxStep + 1e-4f);
        }

        [Test] public void QuitDuringTheHold_NeverReleases_AndTheNextRunIsFresh()
        {
            var r = new RunIntro(); r.Begin(ScreenState.HomeDashboard, 0.9f, 0.25f); r.Tick(Dt); r.Cancel();
            for (int i = 0; i < 200; i++) Assert.IsFalse(r.Tick(Dt));
            r.Begin(ScreenState.HomeDashboard, 0.9f, 0.25f); Assert.AreEqual(0f, r.Elapsed); Assert.IsTrue(r.Held);
        }

        [Test] public void Arrival_OnlyMovesForward_BrakesToAStop_AndEndsAtThePlace()
        {
            foreach (float brake in new[] { 0.3f, 0.6f, 1f })
            {
                Assert.AreEqual(0f, HomeArrival.Travel01(0f, brake), 1e-5f); Assert.AreEqual(1f, HomeArrival.Travel01(1f, brake), 1e-4f); Assert.AreEqual(1f, HomeArrival.Travel01(2f, brake), 1e-4f);
                float last = 0f, lastStep = float.MaxValue;
                for (int i = 1; i <= 100; i++) { float p = HomeArrival.Travel01(i / 100f, brake), step = p - last; Assert.GreaterOrEqual(step, -1e-5f); Assert.LessOrEqual(step, lastStep + 1e-4f); last = p; lastStep = step; }
                Assert.Less(lastStep, 0.001f, "no speed left at the end");
            }
        }

        [Test] public void Gesture_FadesInAndOut()
        {
            Assert.AreEqual(0f, DriverRig.GestureWeight(0f, 1.5f), 1e-4f); Assert.AreEqual(1f, DriverRig.GestureWeight(0.75f, 1.5f), 1e-4f);
            Assert.AreEqual(0f, DriverRig.GestureWeight(1.5f, 1.5f), 1e-4f); Assert.AreEqual(0f, DriverRig.GestureWeight(9f, 1.5f), 1e-4f);
        }

        [Test] public void Model_TellsTheUi()
        {
            var m = new GameModel(); float ready = 0f; int go = 0;
            m.RunReady += s => ready = s; m.RunGo += () => go++;
            m.RaiseRunReady(0.9f); m.RaiseRunGo();
            Assert.AreEqual(0.9f, ready); Assert.AreEqual(1, go);
            Assert.IsTrue(m.FirstHome); m.EndFirstHome(); Assert.IsFalse(m.FirstHome);
        }
    }
}
