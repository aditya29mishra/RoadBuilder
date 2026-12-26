using NUnit.Framework;
using UnityEngine;

namespace RoadBuilderGame.Tests
{
    public class StuckWatchTests
    {
        private static StuckWatch Watch(out GameplayTuning t) { t = ScriptableObject.CreateInstance<GameplayTuning>(); var w = new StuckWatch(t); w.Reset(0f); return w; }

        [Test] public void MovingCar_IsLeftAlone()
        {
            var w = Watch(out _);
            for (int i = 1; i < 2000; i++) Assert.IsFalse(w.Tick(0.02f, i * 0.1f, false));
        }

        [Test] public void StraddlingCar_IsFreedQuickly_ButATouchIsNot()
        {
            var w = Watch(out var t);
            Assert.IsFalse(w.Tick(t.straddleSeconds * 0.5f, 5f, true)); Assert.IsFalse(w.Tick(0.02f, 5.2f, false));       // one bump resets it
            Assert.IsFalse(w.Tick(t.straddleSeconds * 0.9f, 5.3f, true)); Assert.IsTrue(w.Tick(t.straddleSeconds * 0.2f, 5.3f, true));
        }

        [Test] public void HoppingOnTheSpot_CountsAsStuck()
        {
            var w = Watch(out var t); float time = 0f; bool freed = false;
            while (time < t.stuckSeconds + 0.1f && !freed) { time += 0.02f; freed = w.Tick(0.02f, 0.3f * Mathf.Sin(time * 9f), false); }
            Assert.IsTrue(freed);
        }
    }
}
