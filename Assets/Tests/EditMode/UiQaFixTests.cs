using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using RoadBuilderGame.UI;

namespace RoadBuilderGame.Tests
{
    /// <summary>QA pass 1 UI fixes: pause model state, the pause screen prefab, offer plates that fit their text, and the legacy upgrade migration.</summary>
    public class UiQaFixTests
    {
        private const string Screens = "Assets/Prefabs/UI/Screens/";

        private static GameObject Prefab(string name)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(Screens + name + ".prefab");
            Assert.IsNotNull(go, name + " prefab missing: run Road Builder > UI > Build Screen Prefabs");
            return go;
        }

        [Test]
        public void Pause_Model_RaisesOnlyOnChange()
        {
            var m = new GameModel();
            int raised = 0;
            m.PausedChanged += () => raised++;
            Assert.IsFalse(m.Paused);
            m.SetPaused(true); m.SetPaused(true);
            Assert.IsTrue(m.Paused);
            Assert.AreEqual(1, raised);
            m.SetPaused(false);
            Assert.AreEqual(2, raised);
        }

        [Test]
        public void PauseScreen_Prefab_IsAPopupWithAllButtonsWired()
        {
            var go = Prefab("PauseScreen");
            var screen = go.GetComponent<PauseScreen>();
            Assert.IsNotNull(screen);
            Assert.IsTrue(screen.IsPopup, "the HUD stays visible under the pause popup");
            Assert.IsTrue(screen.BackCloses);
            var so = new SerializedObject(screen);
            foreach (var f in new[] { "resumeButton", "quitButton", "soundButton", "soundButtonImage", "soundLabel" })
                Assert.IsNotNull(so.FindProperty(f).objectReferenceValue, f);
        }

        [Test]
        public void Hud_Prefab_HasPauseButton_AndBackPauses()
        {
            var go = Prefab("HudScreen");
            var hud = go.GetComponent<HudScreen>();
            Assert.IsTrue(hud.BackCloses, "Android Back on the HUD opens the pause popup");
            Assert.IsNotNull(new SerializedObject(hud).FindProperty("pauseButton").objectReferenceValue);
        }

        [Test]
        public void Home_BackAsksBeforeExit()
        {
            Assert.IsTrue(Prefab("HomeScreen").GetComponent<HomeScreen>().BackCloses);
        }

        [Test]
        public void Home_ClearSky_EverythingIsWiredAndTappable()
        {
            var go = Prefab("HomeScreen");
            var so = new SerializedObject(go.GetComponent<HomeScreen>());
            foreach (var f in new[] { "coinsText", "bestText", "titlePlate", "rewardsDot", "progressDot", "dailyText", "exitHint" })
                Assert.IsNotNull(so.FindProperty(f).objectReferenceValue, f);
            foreach (var f in new[] { "playButton", "garageButton", "worldsButton", "settingsButton", "rewardsButton", "progressButton", "dailyButton" })
            {
                var b = (Button)so.FindProperty(f).objectReferenceValue;
                Assert.IsNotNull(b, f);
                var size = ((RectTransform)b.transform).sizeDelta;
                Assert.GreaterOrEqual(Mathf.Min(size.x, size.y), 96f, f + " is too small to tap");
                Assert.IsTrue(b.targetGraphic.raycastTarget, f);
                foreach (var g in b.GetComponentsInChildren<Graphic>(true))
                    if (g.gameObject != b.gameObject) Assert.IsFalse(g.raycastTarget, f + "/" + g.name + " must not take taps");
            }
            foreach (var img in go.GetComponentsInChildren<Image>(true))
                if (img.color.a > 0f) Assert.IsNotNull(img.sprite, img.name + " has no picture");
        }

        [TestCase("WorldsScreen")] [TestCase("GarageScreen")] [TestCase("HudScreen")] [TestCase("PauseScreen")] [TestCase("ResultScreen")]
        [TestCase("RewardsScreen")] [TestCase("ProgressHubScreen")] [TestCase("SettingsScreen")] [TestCase("CollectionScreen")]
        public void Screens_ClearSky_NoOldArt_ButtonsTappable(string name)
        {
            var go = Prefab(name);
            foreach (var ti in go.GetComponentsInChildren<ThemedImage>(true))
                Assert.IsFalse(ti.slot >= SpriteSlot.ButtonArcade && ti.slot <= SpriteSlot.BgDoor, name + "/" + ti.name + " still uses workshop art: " + ti.slot);
            foreach (var img in go.GetComponentsInChildren<Image>(true))
                if (img.color.a > 0f && img.GetComponent<ThemedImage>() != null && img.GetComponent<ThemedImage>().slot != SpriteSlot.None) Assert.IsNotNull(img.sprite, name + "/" + img.name + " has no picture");
            foreach (var b in go.GetComponentsInChildren<Button>(true))
            {
                Assert.IsTrue(b.targetGraphic != null && b.targetGraphic.raycastTarget, name + "/" + b.name + " cannot be tapped");
                var r = (RectTransform)b.transform; var pad = b.targetGraphic.raycastPadding;
                Assert.GreaterOrEqual(r.rect.height - pad.y - pad.w, 88f, name + "/" + b.name + " is too low to tap");
                Assert.GreaterOrEqual(r.rect.width - pad.x - pad.z, 96f, name + "/" + b.name + " is too narrow to tap");
                foreach (var g in b.GetComponentsInChildren<Graphic>(true))
                    if (g.gameObject != b.gameObject) Assert.IsFalse(g.raycastTarget, name + "/" + b.name + "/" + g.name + " must not take taps");
            }
        }

        [Test]
        public void HazardHud_BossMeter_WidthFollowsValue()
        {
            var go = Object.Instantiate(Resources.Load<HazardHudView>("UI/HazardHud"));
            try
            {
                var fill = (RectTransform)go.transform.Find("BossMeter/BarFrame/Fill"); var theme = UIThemeManager.Current;
                go.ShowMeter(theme, 0.6f, 2);
                Assert.AreEqual(0.6f, fill.anchorMax.x, 0.001f, "the bar must show 60 percent, not full");
                go.ShowMeter(theme, 0f, 1);
                Assert.IsFalse(fill.GetComponent<Image>().enabled, "an empty meter shows no bar");
            }
            finally { Object.DestroyImmediate(go.gameObject); }
        }

        [Test]
        public void Hud_WorldText_HasOutlineMaterial()
        {
            var mat = new SerializedObject(Prefab("HudScreen").GetComponent<HudScreen>()).FindProperty("worldTextMaterial").objectReferenceValue as Material;
            Assert.IsNotNull(mat, "messages over the sky need the outlined font material");
            Assert.IsTrue(mat.IsKeywordEnabled("OUTLINE_ON"), "without the keyword the outline does not draw");
        }

        [Test]
        public void Home_BrushPrefab_IsComplete()
        {
            var painter = Resources.Load<HomeRoadPainter>(HomeRoadPainter.ResourcePath);
            Assert.IsNotNull(painter);
            var so = new SerializedObject(painter);
            foreach (var f in new[] { "brush", "glow", "line" }) Assert.IsNotNull(so.FindProperty(f).objectReferenceValue, f);
            foreach (var r in painter.GetComponentsInChildren<SpriteRenderer>(true)) Assert.IsNotNull(r.sprite, r.name);
        }

        [Test]
        public void Result_OfferPlates_FitTheirLabels()
        {
            var go = Prefab("ResultScreen");
            var screen = go.GetComponent<ResultScreen>();
            var so = new SerializedObject(screen);
            var cases = new[] { ("doubleButton", "2X COINS (2 LEFT)"), ("reviveButton", "REVIVE"), ("extraDailyButton", "EXTRA DAILY") };
            foreach (var (field, line) in cases)
            {
                var button = (Button)so.FindProperty(field).objectReferenceValue;
                Assert.IsNotNull(button, field);
                var plate = (RectTransform)button.transform;
                var label = button.GetComponentInChildren<TMP_Text>(true);
                var lr = label.rectTransform;
                label.text = line + "\n<size=62%>OPTIONAL AD</size>";
                label.enableAutoSizing = false;
                label.fontSize = 20f;                           // even at a comfortable 20 px the first line must fit its box without wrapping
                label.ForceMeshUpdate();
                float room = plate.rect.width + lr.offsetMin.x + lr.offsetMax.x;       // label box inside the plate (offsets are the padding)
                Assert.LessOrEqual(label.GetPreferredValues(line).x, room, field + ": the offer text must fit on its plate");
                Assert.GreaterOrEqual(plate.rect.width, 300f, field + " plate is no longer 210 px wide");
            }
        }

        [Test]
        public void LegacyOneBasedUpgradeLevels_MigrateWithoutLosingPurchases()
        {
            // An old save stored 1..5 (1 = nothing bought). Each purchase must still show: level 3 means two upgrades owned.
            var json = "{\"version\":1,\"engineLevel\":3,\"suspensionLevel\":1,\"inkTankLevel\":5,\"boostLevel\":2}";
            var p = JsonUtility.FromJson<PlayerProfile>(json);
            p.Sanitize();
            Assert.AreEqual(new[] { 2, 0, 4, 1, 0 }, p.UpgradesFor("vehicle-car").levels);
            // The migrated entry is then stored as is (no second -1 on the next load).
            var again = JsonUtility.FromJson<PlayerProfile>(JsonUtility.ToJson(p));
            again.Sanitize();
            Assert.AreEqual(new[] { 2, 0, 4, 1, 0 }, again.UpgradesFor("vehicle-car").levels);
        }
    }
}
