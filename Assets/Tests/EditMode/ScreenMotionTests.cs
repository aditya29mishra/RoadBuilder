using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using RoadBuilderGame.UI;
using UnityEngine;
using UnityEngine.TestTools;

namespace RoadBuilderGame.Tests
{
    /// <summary>The rules behind the UI motion (Docs/ANIMATION_SPEC.md): the cover always ends, navigation works without a wipe, counters and staggers stay in their limits.</summary>
    public class ScreenMotionTests
    {
        private sealed class FakeWipe : IScreenWipe
        {
            public Action Waiting;
            public void Cover(Action whenCovered) { Waiting = whenCovered; }
        }

        [Test]
        public void Wipe_RunsItsActionExactlyOnce_AndIgnoresASecondCall()
        {
            var gate = new WipeGate(); int first = 0, second = 0; bool coveredInside = false;
            Assert.IsTrue(gate.TryBegin(() => { first++; coveredInside = ScreenNav.Covered; }));
            Assert.IsFalse(gate.TryBegin(() => second++), "a second call during a cover is ignored");
            Assert.AreEqual(0, first, "nothing changes before the screen is covered");
            gate.Finish(); gate.Finish();
            Assert.AreEqual(1, first); Assert.AreEqual(0, second);
            Assert.IsTrue(coveredInside); Assert.IsFalse(ScreenNav.Covered); Assert.IsFalse(gate.Covering);
        }

        [Test]
        public void Wipe_EndsWhenTheActionThrows()
        {
            var gate = new WipeGate();
            gate.TryBegin(() => throw new InvalidOperationException("broken screen"));
            LogAssert.Expect(LogType.Exception, new Regex("broken screen"));
            gate.Finish();
            Assert.IsFalse(gate.Covering); Assert.IsFalse(ScreenNav.Covered);
            Assert.IsTrue(gate.TryBegin(null), "the next change must work");
            gate.Finish();
            Assert.IsFalse(gate.Covering);
        }

        [Test]
        public void Wipe_IgnoresACallMadeByItsOwnAction()
        {
            var gate = new WipeGate(); bool nested = true;
            gate.TryBegin(() => nested = gate.TryBegin(() => { }));
            gate.Finish();
            Assert.IsFalse(nested);
        }

        [Test]
        public void Nav_WithoutAWipe_RunsAtOnce_AndWithOne_Waits()
        {
            int ran = 0;
            ScreenNav.Go(() => ran++);
            Assert.AreEqual(1, ran);
            ScreenNav.Go(null);

            var wipe = new FakeWipe();
            ScreenNav.Register(wipe);
            try
            {
                ScreenNav.Go(() => ran++);
                Assert.AreEqual(1, ran, "the change waits for the cover");
                wipe.Waiting(); Assert.AreEqual(2, ran);
                ScreenNav.Unregister(new FakeWipe());
                ScreenNav.Go(() => ran++); Assert.AreEqual(2, ran, "only the registered wipe can take itself out");
            }
            finally { ScreenNav.Unregister(wipe); }
            ScreenNav.Go(() => ran++);
            Assert.AreEqual(3, ran);
        }

        [TestCase(1440f, 1080f)] [TestCase(1920f, 1080f)] [TestCase(2520f, 1080f)] [TestCase(1920f, 4480f)]
        public void Stroke_SolidPart_CoversEveryScreenShape(float w, float h)
        {
            var solid = new Rect(0.05f, 0.12f, 0.9f, 0.76f);
            var size = MotionMath.StrokeSize(new Vector2(w, h), solid, 1536f / 540f, 0.03f, 1.6f);
            Assert.Greater(size.x * solid.width, w); Assert.Greater(size.y * solid.height, h);
        }

        [Test]
        public void Stagger_And_CountTime()
        {
            Assert.AreEqual(0.5f, MotionMath.StaggerAt(0.5f, 0.1f, 0), 1e-5f);
            Assert.AreEqual(0.8f, MotionMath.StaggerAt(0.5f, 0.1f, 3), 1e-5f);
            Assert.AreEqual(0f, MotionMath.CountTime(0, 100f, 0.4f, 1.1f));
            Assert.AreEqual(0.4f, MotionMath.CountTime(1, 100f, 0.4f, 1.1f), 1e-5f);
            Assert.AreEqual(0.8f, MotionMath.CountTime(80, 100f, 0.4f, 1.1f), 1e-5f);
            Assert.AreEqual(1.1f, MotionMath.CountTime(100000, 100f, 0.4f, 1.1f), 1e-5f);
        }

        [Test]
        public void LineCount_And_LoadFraction()
        {
            Assert.AreEqual(0, MotionMath.LineCount("")); Assert.AreEqual(0, MotionMath.LineCount(null));
            Assert.AreEqual(1, MotionMath.LineCount("FLIP  +5")); Assert.AreEqual(3, MotionMath.LineCount("a\nb\nc"));
            Assert.AreEqual(0.5f, MotionMath.LoadFraction(0.45f, false), 1e-4f);
            Assert.AreEqual(1f, MotionMath.LoadFraction(0.9f, false), 1e-4f);
            Assert.AreEqual(1f, MotionMath.LoadFraction(0f, true));
        }

        [Test]
        public void Burst_StartsAtItsCentre_AndPiecesSpread()
        {
            for (int i = 0; i < 12; i++) Assert.Less(MotionMath.BurstOffset(i, 12, 0f, 560f, 620f).magnitude, 0.01f);
            Assert.Greater((MotionMath.BurstOffset(0, 12, 0.5f, 560f, 620f) - MotionMath.BurstOffset(6, 12, 0.5f, 560f, 620f)).magnitude, 300f);
        }

        [Test]
        public void Motion_DefaultsKeepTheAgreedTimes()
        {
            var m = ScriptableObject.CreateInstance<UIMotionSO>();
            try
            {
                Assert.AreEqual(0.22f, m.wipeCover, 1e-4f); Assert.AreEqual(0.26f, m.wipeReveal, 1e-4f);
                Assert.AreEqual(1.4f, m.introPlayAt + m.introPlayTime, 1e-3f, "the first entrance takes 1.4 s");
                Assert.LessOrEqual(MotionMath.StaggerAt(m.introButtonsAt, m.introButtonGap, 7) + m.introButtonTime, m.introPlayAt + m.introPlayTime, "Play lands last");
                Assert.GreaterOrEqual(m.introSeenAt, 1.6f, "the car arrives in 1.1 s and settles in 0.5 s");
                Assert.LessOrEqual(m.resultPanelTime, m.stampAt + m.stampTime, "the panel stands still before the stamp shakes it");
            }
            finally { UnityEngine.Object.DestroyImmediate(m); }
        }
    }
}
