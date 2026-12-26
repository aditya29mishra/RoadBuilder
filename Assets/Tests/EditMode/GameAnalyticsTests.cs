using System.Collections.Generic;
using System.Xml;
using NUnit.Framework;
using RoadBuilderGame.Ads.Editor;
using UnityEngine;

namespace RoadBuilderGame.Tests
{
    public class GameAnalyticsTests
    {
        private System.Action<string, Dictionary<string, object>> _before;
        [SetUp] public void Keep() { _before = GameAnalytics.Sink; }
        [TearDown] public void Restore() { GameAnalytics.Sink = _before; }

        [Test]
        public void ARunIsReportedWithPlainValues()
        {
            string name = null; Dictionary<string, object> got = null;
            GameAnalytics.Sink = (n, v) => { name = n; got = v; };
            GameAnalytics.RunEnd("Taxi", null, 812.7f, 64.9f, 30, "FELL INTO THE CHASM!");
            Assert.AreEqual("run_end", name);
            Assert.AreEqual(812L, got["metres"]); Assert.AreEqual(64L, got["seconds"]); Assert.AreEqual(30L, got["coins"]);
            Assert.AreEqual("fell into the chasm", got["outcome"]); Assert.AreEqual("taxi", got["vehicle"]); Assert.AreEqual("none", got["world"]);
            GameAnalytics.RunStart("a", new string('x', 200), true, false);
            Assert.AreEqual("run_start", name); Assert.AreEqual(1L, got["daily"]); Assert.AreEqual(0L, got["revived"]); Assert.AreEqual(100, ((string)got["world"]).Length);
            GameAnalytics.AdReward(AdPlacement.Revive);
            Assert.AreEqual("reward_watched", name); Assert.AreEqual("revive", got["placement"]);
        }

        [Test]
        public void ABrokenOrMissingSinkNeverStopsTheGame()
        {
            GameAnalytics.Sink = null;
            Assert.DoesNotThrow(() => GameAnalytics.AdReward(AdPlacement.Revive));
            GameAnalytics.Sink = (n, v) => throw new System.InvalidOperationException("x");
            UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, "[Analytics] x");
            Assert.DoesNotThrow(() => GameAnalytics.AdReward(AdPlacement.Revive));
        }

        [Test]
        public void TheManifestSwitchesAdIdsOffInAnalytics()
        {
            const string android = "http://schemas.android.com/apk/res/android";
            var doc = new XmlDocument(); doc.LoadXml("<manifest xmlns:android=\"" + android + "\"><application/></manifest>");
            ChildSafeManifest.Strip(doc); ChildSafeManifest.Strip(doc);
            var app = doc.DocumentElement["application"];
            Assert.AreEqual(ChildSafeManifest.AnalyticsOff.Length, app.ChildNodes.Count, "one entry each, also when run twice");
            foreach (XmlElement e in app.ChildNodes) Assert.AreEqual("false", e.GetAttribute("value", android));
        }

        [Test]
        public void TheFirebaseFileBelongsToThisGame()
        {
            string id = UnityEditor.PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android);
            StringAssert.Contains("\"package_name\": \"" + id + "\"", System.IO.File.ReadAllText("Assets/Firebase/google-services.json"));
        }
    }
}
