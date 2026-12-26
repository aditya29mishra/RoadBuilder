using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace RoadBuilderGame.Tests
{
    /// <summary>Easter eggs and hidden items: found once, paid once, remembered in the profile.</summary>
    public class SecretHuntTests
    {
        private static SecretHunt Make(PlayerProfile p, List<string> labels, RoadBuilder road)
        {
            var h = new SecretHunt(ScriptableObject.CreateInstance<SecretTuning>(), road, () => p, 5); h.Reward = (l, c, g, f) => labels.Add(l + "|" + c + "|" + g + "|" + f); return h;
        }

        [Test]
        public void Secret_PaysOnce_AndIsRemembered()
        {
            var p = new PlayerProfile(); var got = new List<string>(); var h = Make(p, got, null);
            Assert.AreEqual(9 + 5, h.Total); Assert.IsTrue(h.Find(SecretTuning.Pepper)); Assert.IsFalse(h.Find(SecretTuning.Pepper)); Assert.IsFalse(h.Find("no-such-secret"));
            Assert.AreEqual(1, got.Count); Assert.AreEqual("SECRET 1/14: SPICY CHEF|50|1|True", got[0]);
            var again = Make(JsonUtility.FromJson<PlayerProfile>(JsonUtility.ToJson(p)), got, null); Assert.IsTrue(again.Has(SecretTuning.Pepper), "kept in the save"); Assert.AreEqual(1, again.FoundCount);
        }

        [Test]
        public void OddDistances_FireOncePerRun_AndNotAfterAJump()
        {
            var go = new GameObject("r"); var rb = go.AddComponent<RoadBuilder>();
            try
            {
                var p = new PlayerProfile(); var got = new List<string>(); var said = new List<string>(); var h = Make(p, got, rb); h.Say = s => said.Add(s);
                h.BeginRun("w", 0f, 3u); h.Tick(0.02f, new Vector2(-900f, 0f), 403f, true, false); h.Tick(0.02f, new Vector2(-900f, 0f), 405f, true, false); h.Tick(0.02f, new Vector2(-900f, 0f), 406f, true, false);
                Assert.AreEqual(1, got.Count); Assert.AreEqual(0, said.Count);
                h.BeginRun("w", 0f, 3u); h.Tick(0.02f, new Vector2(-900f, 0f), 405f, true, false); Assert.AreEqual(1, got.Count); Assert.AreEqual(1, said.Count, "found before: only the line");
                h.BeginRun("w", 0f, 3u); h.OnJumped(800f); h.Tick(0.02f, new Vector2(-900f, 0f), 801f, true, false); Assert.AreEqual(1, got.Count, "a revive at 800 m did not drive past 777");
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void GoldenCog_SamePlaceEveryTime_DifferentPerWorld_OncePerWorld()
        {
            var t = ScriptableObject.CreateInstance<SecretTuning>(); var seen = new HashSet<int>();
            foreach (var w in new[] { "world-rolling-hills", "world-moon", "world-mars", "world-cave" }) { float at = t.CogAt(w); Assert.AreEqual(at, t.CogAt(w)); Assert.That(at, Is.InRange(t.cogMinM, t.cogMinM + t.cogSpanM)); seen.Add((int)at); }
            Assert.Greater(seen.Count, 2);
            var go = new GameObject("r"); var rb = go.AddComponent<RoadBuilder>();
            try
            {
                var p = new PlayerProfile(); var got = new List<string>(); var h = Make(p, got, rb); t = SecretTuning.Load(); float x = ScriptableObject.CreateInstance<SecretTuning>().CogAt("w");
                for (int run = 0; run < 2; run++) { h.BeginRun("w", 0f, 3u); h.Tick(0.02f, new Vector2(x - 11f, 0f), 1f, true, false); for (float y = 0f; y < 9f; y += 0.5f) h.Tick(0.02f, new Vector2(x, y), 1f, true, false); h.Stop(); }
                Assert.AreEqual(1, got.FindAll(s => s.Contains("GOLDEN COG")).Count);
            }
            finally { Object.DestroyImmediate(go); foreach (var n in new[] { "GoldenCog", "GiftBalloon" }) { var o = GameObject.Find(n); if (o != null) Object.DestroyImmediate(o); } }
        }

        [Test]
        public void AfterARevive_PassedItemsStayHidden_AndStopHidesTheRest()
        {
            var go = new GameObject("r"); var rb = go.AddComponent<RoadBuilder>();
            try
            {
                var got = new List<string>(); var h = Make(new PlayerProfile(), got, rb);
                for (uint seed = 1; seed < 30; seed++) { h.BeginRun("w", 0f, seed * 7919u); h.OnJumped(2000f); h.Tick(0.02f, new Vector2(2000f, 0f), 2000f, true, false); }
                Assert.IsNull(GameObject.Find("GiftBalloon")); Assert.IsNull(GameObject.Find("GoldenCog")); Assert.AreEqual(0, got.Count);
                h.BeginRun("w", 0f, 3u); h.Tick(0.02f, new Vector2(ScriptableObject.CreateInstance<SecretTuning>().CogAt("w") - 11f, 0f), 1f, true, false);
                var cog = GameObject.Find("GoldenCog"); Assert.IsNotNull(cog); h.Stop(); Assert.IsFalse(cog.activeSelf); Object.DestroyImmediate(cog);
            }
            finally { Object.DestroyImmediate(go); var b = GameObject.Find("GiftBalloon"); if (b != null) Object.DestroyImmediate(b); }
        }

        [Test]
        public void TicklingTheCar_FiveQuickTaps_SlowTapsNever()
        {
            var p = new PlayerProfile(); var got = new List<string>(); var h = Make(p, got, null);
            for (int i = 0; i < 8; i++) { Assert.Greater(h.TickHome(0.02f, true, Vector2.zero, Vector2.zero, "world-coast"), 0f); h.TickHome(3f, false, Vector2.zero, Vector2.zero, "world-coast"); }
            Assert.AreEqual(0, got.Count); Assert.AreEqual(0f, h.TickHome(0.02f, true, new Vector2(5f, 0f), Vector2.zero, "world-coast"), "a tap beside the car does nothing");
            for (int i = 0; i < 5; i++) h.TickHome(0.2f, true, Vector2.zero, Vector2.zero, "world-coast"); Assert.AreEqual(1, got.Count); Assert.IsTrue(h.Has(SecretTuning.Tickle));
        }
    }
}
