using System;
using System.Xml;
using NUnit.Framework;
using RoadBuilderGame.Ads;
using RoadBuilderGame.Ads.Editor;
using UnityEngine;

namespace RoadBuilderGame.Tests
{
    public class AdServiceTests
    {
        private sealed class StubAds : IAdService
        {
            public bool Ready;
            public event Action ReadyChanged;
            public bool IsRewardedReady(AdPlacement p) { return Ready; }
            public void ShowRewarded(AdPlacement p, Action<bool> r) { r(true); }
            public void Load() { Ready = true; ReadyChanged?.Invoke(); }
        }

        [Test]
        public void ADevelopmentBuildNeverLoadsARealAd()
        {
            var c = ScriptableObject.CreateInstance<AdConfigSO>();
            c.useTestAds = false; c.androidRewardedUnitId = " real/unit ";
            Assert.AreEqual(AdConfigSO.TestRewardedUnit, c.RewardedUnit(true));
            Assert.AreEqual("real/unit", c.RewardedUnit(false));
            c.androidRewardedUnitId = ""; Assert.AreEqual("", c.RewardedUnit(false), "no id means no ads, not a broken button");
            c.useTestAds = true; Assert.AreEqual(AdConfigSO.TestRewardedUnit, c.RewardedUnit(false));
            UnityEngine.Object.DestroyImmediate(c);
        }

        [Test] public void TheConfigIsInResources() { Assert.IsNotNull(Resources.Load<AdConfigSO>(AdConfigSO.ResourcePath)); }

        [Test]
        public void TheFactoryIsUsedAndANullResultFallsBack()
        {
            var before = AdOffers.ServiceFactory;
            try
            {
                var stub = new StubAds();
                AdOffers.ServiceFactory = () => stub; Assert.AreSame(stub, AdOffers.CreateDefaultService());
                AdOffers.ServiceFactory = () => null; Assert.IsNotNull(AdOffers.CreateDefaultService());
                UnityEngine.TestTools.LogAssert.Expect(LogType.Exception, "InvalidOperationException: broken SDK");
                AdOffers.ServiceFactory = () => throw new InvalidOperationException("broken SDK"); Assert.IsNotNull(AdOffers.CreateDefaultService(), "a broken ad SDK must not stop the game from starting");
            }
            finally { AdOffers.ServiceFactory = before; }
        }

        [Test]
        public void AnOfferAppearsWhenItsAdHasLoaded()
        {
            var ads = new StubAds(); var t = ScriptableObject.CreateInstance<ProgressionTuningSO>();
            var o = new AdOffers(new PlayerProfile(), t, ads, () => new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
            int told = 0; Action hear = () => told++;
            o.ReadyChanged += hear;
            Assert.IsFalse(o.CanOffer(AdPlacement.DoubleCoins));
            ads.Load(); Assert.AreEqual(1, told); Assert.IsTrue(o.CanOffer(AdPlacement.DoubleCoins));
            o.ReadyChanged -= hear; ads.Load(); Assert.AreEqual(1, told);
            UnityEngine.Object.DestroyImmediate(t);
        }

        [Test]
        public void TheAdvertisingIdIsTakenOutOfTheManifestOnce()
        {
            var d = new XmlDocument();
            d.LoadXml("<manifest xmlns:android=\"http://schemas.android.com/apk/res/android\"><uses-permission android:name=\"" + ChildSafeManifest.Removed[0] + "\"/><application/></manifest>");
            ChildSafeManifest.Strip(d); ChildSafeManifest.Strip(d);
            var list = d.GetElementsByTagName("uses-permission");
            Assert.AreEqual(ChildSafeManifest.Removed.Length, list.Count);
            foreach (XmlElement e in list) Assert.AreEqual("remove", e.GetAttribute("node", "http://schemas.android.com/tools"));
        }
    }
}
