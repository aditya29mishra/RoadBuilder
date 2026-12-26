using System.IO;
using NUnit.Framework;
using RoadBuilderGame.Editor;
using RoadBuilderGame.UI;
using TMPro;
using UnityEngine;

namespace RoadBuilderGame.Tests
{
    public class LiveConfigTests
    {
        private ProgressionTuningSO _t;
        [SetUp] public void Make() { _t = Object.Instantiate(ProgressionTuningSO.Load()); }
        [TearDown] public void Drop() { Object.DestroyImmediate(_t); LiveCatalog.Clear(); }

        private static string Json(System.Action<LiveConfig.Settings> edit, ProgressionTuningSO t) { var s = LiveConfig.From(t); edit(s); return JsonUtility.ToJson(s); }

        [Test]
        public void PublishedValues_ReachGiftsAdsAndChallenge()
        {
            Assert.IsTrue(LiveConfig.Apply(Json(s => { s.calendar[0].coins = 300; s.calendar[0].gems = 2; s.calendar[0].item = "sticker-flame"; s.ads.revivePerRun = 3; s.ads.doubleGiftPerDay = 0; s.dailyChallenge.coinsMin = 10; s.dailyChallenge.coinsMax = 20; }, _t), _t));
            Assert.AreEqual(3, _t.revivePerRun); Assert.AreEqual(0, _t.doubleGiftPerDay); Assert.AreEqual(10, _t.dailyCoinsMin); Assert.AreEqual(20, _t.dailyCoinsMax);
            var p = new PlayerProfile(); int coins = p.coins, gems = p.gems;
            Assert.IsTrue(AlbumService.Claim(p, _t, new System.DateTime(2026, 12, 26), 1));
            Assert.AreEqual(coins + 300, p.coins); Assert.AreEqual(gems + 2, p.gems); Assert.IsTrue(Cosmetics.Owned(p, "sticker-flame"));
        }

        [Test]
        public void MasterSwitch_TurnsEveryOfferOff()
        {
            LiveConfig.Apply(Json(s => s.ads.enabled = false, _t), _t);
            var o = new AdOffers(new PlayerProfile(), _t, new EditorFakeAdService(), null);
            foreach (AdPlacement a in System.Enum.GetValues(typeof(AdPlacement))) Assert.IsFalse(o.CanOffer(a), a.ToString());
        }

        [Test]
        public void WrongValues_KeepTheBuiltInOnes()
        {
            string before = JsonUtility.ToJson(LiveConfig.From(_t));
            LiveConfig.Apply(Json(s =>
            {
                s.calendar[0].coins = 1000000; s.calendar[1].gems = -4; s.calendar[2].item = "no-such-item"; s.calendar[3].day = 99;
                s.calendar[4].item = ""; s.calendar[4].coins = 0; s.calendar[4].gems = 0;
                s.ads.doubleCoinsPerDay = 999; s.dailyChallenge.coinsMin = 500; s.dailyChallenge.coinsMax = 5;
            }, _t), _t);
            Assert.AreEqual(before, JsonUtility.ToJson(LiveConfig.From(_t)));
            Assert.IsTrue(LiveConfig.Apply("{}", _t)); Assert.AreEqual(before, JsonUtility.ToJson(LiveConfig.From(_t)));
            Assert.IsFalse(LiveConfig.Apply("not json", _t)); Assert.AreEqual(before, JsonUtility.ToJson(LiveConfig.From(_t)));
        }

        [Test]
        public void FirestoreAnswer_IsRead()
        {
            const string answer = "{\"name\":\"projects/x/databases/(default)/documents/config/live\",\"fields\":{\"version\":{\"integerValue\":\"3\"},\"payload\":{\"stringValue\":\"{\\\"ads\\\":{\\\"enabled\\\":false}}\"}},\"updateTime\":\"2026-12-26T00:00:00Z\"}";
            Assert.AreEqual("{\"ads\":{\"enabled\":false}}", LiveConfig.ReadAnswer(answer));
            Assert.IsNull(LiveConfig.ReadAnswer("<html>")); Assert.IsTrue(string.IsNullOrEmpty(LiveConfig.ReadAnswer("{\"error\":{\"code\":404}}")));
        }

        private static readonly System.DateTime Nov = new System.DateTime(2026, 11, 30, 23, 59, 0, System.DateTimeKind.Utc), Dec = new System.DateTime(2026, 12, 1, 0, 0, 0, System.DateTimeKind.Utc);
        private void Publish(string id, int coins, string state, string from = "") { LiveConfig.Apply(Json(s => s.catalog = new[] { new LiveConfig.Item { id = id, coins = coins, state = state, from = from } }, _t), _t); }

        [Test]
        public void PublishedPrices_AreShownAndCharged()
        {
            Publish("vehicle-taxi", 1234, "on"); Assert.IsTrue(VehicleGateSO.Load().TryGet("vehicle-taxi", out var car)); Assert.AreEqual(1234, car.coins);
            Publish("world-moon", 77, "on"); var p = new PlayerProfile { coins = 100 };
            Assert.IsTrue(GateService.TryUnlockWorld(p, WorldGateSO.Load(), "world-moon")); Assert.AreEqual(23, p.coins);
            VehicleGateSO.Load().TryGet("vehicle-taxi", out car); Assert.AreEqual(2800, car.coins, "a new version replaces the old one completely");
        }

        [TestCase("soon", Launch.Soon)] [TestCase("hidden", Launch.Hidden)]
        public void ReleaseDate_OpensByItself(string state, Launch before)
        {
            Publish("world-christmas", 400, state, "2026-12-01");
            Assert.AreEqual(before, LiveCatalog.State("world-christmas", Nov)); Assert.AreEqual(Launch.On, LiveCatalog.State("world-christmas", Dec));
            Publish("world-christmas", 400, state); Assert.AreEqual(before, LiveCatalog.State("world-christmas", Dec), "without a date it stays closed");
        }

        [Test]
        public void WrongOrStarterEntries_AreIgnored()
        {
            Publish("vehicle-car", 500, "hidden"); Assert.AreEqual(Launch.On, LiveCatalog.State("vehicle-car", Dec)); Assert.AreEqual(0, LiveCatalog.Price("vehicle-car", 0));
            Publish(WorldGateSO.StartWorld, 500, "hidden"); Assert.AreEqual(Launch.On, LiveCatalog.State(WorldGateSO.StartWorld, Dec));
            Publish("vehicle-taxi", LiveCatalog.MaxPrice + 1, "hidden"); Assert.AreEqual(Launch.On, LiveCatalog.State("vehicle-taxi", Dec));
            Publish("vehicle-taxi", 5, "gone"); Assert.AreEqual(9, LiveCatalog.Price("vehicle-taxi", 9));
            Publish("vehicle-taxi", 5, "soon", "1 December"); Assert.AreEqual(9, LiveCatalog.Price("vehicle-taxi", 9));
        }

        [Test]
        public void DailyChallenge_SkipsWhatIsNotOnSale()
        {
            LiveConfig.Apply(Json(s => s.catalog = System.Array.ConvertAll(new[] { "vehicle-sports-car", "vehicle-monster-truck", "world-christmas" }, i => new LiveConfig.Item { id = i, coins = 1, state = "hidden" }), _t), _t);
            for (int d = 0; d < 40; d++) { var c = DailyChallenge.Build(Dec.AddDays(d), _t); Assert.AreEqual("vehicle-car", c.vehicleId); Assert.AreNotEqual("world-christmas", c.worldId); }
        }

        [Test]
        public void SoonAndHidden_InTheModel()
        {
            var m = new GameModel(); var e = new CatalogEntry { id = "vehicle-new", kind = CatalogKind.Vehicle, cost = 0 };
            m.Launches[e.id] = Launch.Soon; Assert.IsTrue(m.IsSoon(e)); Assert.IsFalse(m.IsHidden(e)); Assert.IsFalse(m.IsVehicleUnlocked(e), "a free car that is not out yet cannot be driven");
            m.Launches[e.id] = Launch.Hidden; Assert.IsTrue(m.IsHidden(e));
        }

        [Test]
        public void EditMode_UsesTheAssetItself() { Assert.IsTrue(UnityEditor.AssetDatabase.Contains(ProgressionTuningSO.Load())); }

        [Test]
        public void AdminPage_HasTheCurrentDefaults()
        {
            Assert.AreEqual(LiveConfigExport.Json(), File.ReadAllText(LiveConfigExport.FilePath), "Run Road Builder/Website/Update Admin Page Defaults");
        }

        [TestCase(LegalPage.Privacy)] [TestCase(LegalPage.Terms)]
        public void LegalText_IsInTheGame_AndTheFontCanShowIt(LegalPage page)
        {
            var text = Resources.Load<TextAsset>(LegalScreen.ResourcePath(page));
            Assert.IsNotNull(text); Assert.Greater(text.text.Length, 1000);
            var body = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/Screens/LegalScreen.prefab").transform.Find("Content/Frame/Board/Scroll/Viewport/Body").GetComponent<TMP_Text>();
            foreach (char ch in text.text) if (ch > ' ') Assert.IsTrue(body.font.HasCharacter(ch, true, true), "The font has no '" + ch + "'");
        }
    }
}
