using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RoadBuilderGame.UI.Editor
{
    /// <summary>Garage, Worlds and the card they share. The live world and the showcase car fill the screen behind them (RoadGameManager.FrameShowcase).</summary>
    public static partial class UIPrefabBuilder
    {
        private static GameObject BuildWorlds(CollectionCard cardPrefab)
        {
            var root = ScreenRoot<WorldsScreen>("WorldsScreen", ShowStyle.Fade, out var full);
            var c = DesignFrameRect(full);
            var header = Group(c, "Header"); var tabs = Group(c, "Tabs"); var rightPanel = Group(c, "RightPanel");
            var back = SkyHeader(header, "WORLDS", out _);

            // Left: what the card rail below shows. Both also say what is picked now.
            var worldTab = SkyBtn(tabs, "WorldTab", SpriteSlot.SkyButtonCoral, "WORLD", 44, ColorToken.TextOnAccent, TL, TL, new Vector2(44, -190), new Vector2(400, 132));
            var roadTab = SkyBtn(tabs, "RoadTab", SpriteSlot.SkyButtonCalm, "ROAD", 44, ColorToken.TextPrimary, TL, TL, new Vector2(44, -340), new Vector2(400, 132));
            foreach (var t in new[] { worldTab, roadTab }) { t.label.textWrappingMode = TextWrappingModes.Normal; t.label.lineSpacing = -12f; }

            // Right: the way out to a race, with the picked combination under it.
            var race = SkyBtn(rightPanel, "RaceButton", SpriteSlot.SkyButtonCoral, "RACE!", 88, ColorToken.TextOnAccent, TR, TR, new Vector2(-44, -52), new Vector2(480, 170), 0f, 86f);
            SkyIcon(race.rt, SpriteSlot.SkyIconPlay, R, new Vector2(-112, 6), 96, "Arrow");
            var plate = SkyShape(rightPanel, "SummaryPlate", SpriteSlot.SkyPill, TR, TR, new Vector2(-44, -244), new Vector2(480, 68));
            var summary = SkyText(plate.transform, "Summary", "", TextStyle.Button, 32, 18, new Vector4(40, 20, 40, 14));

            var rail = BuildRail(full, "Rail", cardPrefab, BC, BC, new Vector2(0, 6), new Vector2(1920, 300));

            // Road traits, or why something is locked.
            var hintBanner = SkyShape(c, "HintBanner", SpriteSlot.SkyPill, TC, TC, new Vector2(0, -344), new Vector2(860, 76));
            var hint = SkyText(hintBanner.transform, "Hint", "", TextStyle.Button, 32, 18, new Vector4(44, 22, 44, 16));
            hintBanner.gameObject.SetActive(false);

            Port(worldTab.rt, TC, TC, new Vector2(-450, -350), 1.9f);
            Port(roadTab.rt, TC, TC, new Vector2(450, -350), 1.9f);
            Port(hintBanner.rectTransform, TC, TC, new Vector2(0, -680), 1.9f);
            Port(plate.rectTransform, BC, BC, new Vector2(0, 660), 1.8f);
            Port(race.rt, BC, BC, new Vector2(0, 830), 1.9f);
            PortRail(rail.GetComponent<RectTransform>(), 2f, 300);
            PortraitDone(c);

            var s = root.GetComponent<WorldsScreen>();
            Ref(s, "rail", rail);
            Ref(s, "worldTab", worldTab.button); Ref(s, "roadTab", roadTab.button);
            Ref(s, "worldTabImage", worldTab.image); Ref(s, "roadTabImage", roadTab.image);
            Ref(s, "worldTabLabel", worldTab.label); Ref(s, "roadTabLabel", roadTab.label);
            Ref(s, "raceButton", race.button); Ref(s, "summaryText", summary);
            Ref(s, "hintText", hint); Ref(s, "hintBanner", hintBanner.gameObject); Ref(s, "backButton", back.button);
            return root;
        }

        private static GameObject BuildGarage(CollectionCard cardPrefab)
        {
            var root = ScreenRoot<GarageScreen>("GarageScreen", ShowStyle.Fade, out var full);
            var c = DesignFrameRect(full);
            var header = Group(c, "Header"); var rightPanel = Group(c, "RightPanel");
            var back = SkyHeader(header, "GARAGE", out _);
            SkyCounter(header, "CoinCounter", "CoinsText", SpriteSlot.SkyIconCoin, 44, 280, new Vector2(-60, -170), out var coinsText);
            SkyCounter(header, "ScrapCounter", "ScrapText", SpriteSlot.SkyIconScrap, 366, 210, new Vector2(-540, -170), out var scrapText);

            // Left: the five upgrades on one board, all visible at once.
            const float rowW = 596f, rowH = 112f, pitch = 116f;
            var board = SkyShape(c, "UpgradeBoard", SpriteSlot.SkyPanel, TL, TL, new Vector2(40, -174), new Vector2(620, pitch * 5 + 20));
            string[] names = { "ENGINE", "SUSPENSION", "INK TANK", "BOOST", "SHIELD" };
            SpriteSlot[] icons = { SpriteSlot.SkyIconEngine, SpriteSlot.SkyIconSpring, SpriteSlot.SkyIconInk, SpriteSlot.SkyIconBoost, SpriteSlot.SkyIconShield };
            var g = root.GetComponent<GarageScreen>();
            for (int i = 0; i < 5; i++)
            {
                var r = SkyShape(board.transform, "Upgrade_" + names[i], SpriteSlot.SkyRow, TC, TC, new Vector2(0, -(SkyPad + 10 + i * pitch)), new Vector2(rowW, rowH)).transform;
                SkyIcon(r, icons[i], L, new Vector2(60, 0), 84);
                var t = SkyLabel(r, "Title", names[i], TextStyle.Button, ColorToken.TextPrimary, 34, 20, TextAlignmentOptions.MidlineLeft, L, L, new Vector2(116, 31), new Vector2(256, 40));
                var h = SkyLabel(r, "Hint", "", TextStyle.Button, ColorToken.TextSecondary, 24, 18, TextAlignmentOptions.MidlineLeft, L, L, new Vector2(116, 0), new Vector2(256, 30));
                var pips = new Object[5];
                for (int p = 0; p < 5; p++) pips[p] = SkyShape(r, "Pip" + p, SpriteSlot.SkyPipOff, L, L, new Vector2(116 + p * 48, -31), new Vector2(42, 20));
                var up = SkyBtn(r, "UpgradeButton", SpriteSlot.SkyButtonCoral, "UPGRADE", 28, ColorToken.TextOnAccent, R, R, new Vector2(-12, 0), new Vector2(200, 98));
                // Two lines on the button: the word, then coin and price. The word moves to the middle when there is no price (GarageScreen).
                up.label.rectTransform.anchorMin = new Vector2(0, 0.5f); up.label.rectTransform.offsetMin = new Vector2(28, 2);
                var costIcon = SkyIcon(up.rt, SpriteSlot.SkyIconCoin, C, new Vector2(-38, -16), 34, "CostIcon");
                var cost = SkyLabel(up.rt, "Cost", "", TextStyle.Number, ColorToken.TextOnAccent, 34, 20, TextAlignmentOptions.MidlineLeft, C, L, new Vector2(-14, -16), new Vector2(92, 38));

                string row = "rows.Array.data[" + i + "]";
                Ref(g, row + ".title", t); Ref(g, row + ".hint", h); Ref(g, row + ".cost", cost); Ref(g, row + ".costIcon", costIcon.gameObject);
                Ref(g, row + ".buttonLabel", up.label); Ref(g, row + ".button", up.button); Ref(g, row + ".buttonImage", up.image);
                Refs(g, row + ".pips", pips);
            }

            // Right: which vehicle this is and what it is good at, the main action, and its mastery.
            var info = SkyShape(rightPanel, "NamePlate", SpriteSlot.SkyPanel, TR, TR, new Vector2(-40, -174), new Vector2(480, 158));
            var carName = SkyLabel(info.transform, "CarName", "", TextStyle.Heading, ColorToken.TextPrimary, 46, 26, TextAlignmentOptions.Center, TC, TC, new Vector2(0, -30), new Vector2(430, 58));
            var profile = SkyLabel(info.transform, "ProfileText", "", TextStyle.Button, ColorToken.TextSecondary, 28, 18, TextAlignmentOptions.Top, TC, TC, new Vector2(0, -94), new Vector2(430, 66));
            profile.textWrappingMode = TextWrappingModes.Normal;
            var action = SkyBtn(rightPanel, "ActionButton", SpriteSlot.SkyButtonCoral, "EQUIP", 56, ColorToken.TextOnAccent, TR, TR, new Vector2(-40, -352), new Vector2(480, 150));
            var mastery = SkyBtn(rightPanel, "MasteryButton", SpriteSlot.SkyButtonCream, "MASTERY AND STYLE", 34, ColorToken.TextPrimary, TR, TR, new Vector2(-40, -522), new Vector2(480, 108), 84f);
            SkyIcon(mastery.rt, SpriteSlot.SkyIconMedal, L, new Vector2(70, 4), 76);

            var rail = BuildRail(full, "VehicleRail", cardPrefab, BC, BC, new Vector2(0, 6), new Vector2(1920, 272));

            Port(board.rectTransform, TL, TL, new Vector2(40, -330), 1.55f);
            Port(info.rectTransform, TR, TR, new Vector2(-40, -330), 1.6f);
            Port(mastery.rt, TR, TR, new Vector2(-40, -610), 1.6f);
            Port(action.rt, BC, BC, new Vector2(0, 680), 1.9f);
            PortRail(rail.GetComponent<RectTransform>(), 2.2f, 272);
            PortraitDone(c);

            Ref(g, "rail", rail);
            Ref(g, "coinsText", coinsText); Ref(g, "scrapText", scrapText); Ref(g, "carNameText", carName); Ref(g, "actionLabel", action.label);
            Ref(g, "actionImage", action.image); Ref(g, "actionButton", action.button);
            Ref(g, "backButton", back.button); Ref(g, "masteryButton", mastery.button); Ref(g, "profileText", profile);
            return root;
        }

        private static GameObject BuildCard()
        {
            var go = new GameObject("CollectionCard", typeof(RectTransform), typeof(Image), typeof(Button), typeof(PressFeedback), typeof(CollectionCard));
            SceneManager.MoveGameObjectToScene(go, _scene);
            ((RectTransform)go.transform).sizeDelta = new Vector2(300, 224);
            var hit = go.GetComponent<Image>();
            hit.color = new Color(0, 0, 0, 0);                         // invisible, but takes the tap
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = hit; btn.transition = Selectable.Transition.None;

            // Everything visible lives in 'Visual' so the selected card can lift without fighting the layout.
            var visual = Rect("Visual", go.transform);
            Place(visual, C, C, Vector2.zero, new Vector2(300, 224));
            var bg = Img(visual, "Background", SpriteSlot.SkyCard, ColorToken.Tint);
            Stretch(bg.rectTransform, -SkyPad, -SkyPad, -SkyPad, -SkyPad);
            // The picture sits in a clipped box; the window on top of it rounds the corners.
            var pic = Rect("Picture", visual);
            Place(pic, TL, TL, Vector2.zero, new Vector2(200, 100));
            pic.gameObject.AddComponent<RectMask2D>();
            var pvGo = new GameObject("Preview", typeof(RectTransform), typeof(Image));
            pvGo.transform.SetParent(pic, false);
            var pv = pvGo.GetComponent<Image>(); pv.raycastTarget = false;
            Place(pv.rectTransform, C, C, Vector2.zero, new Vector2(200, 100));
            var window = Img(pic, "Window", SpriteSlot.SkyCardWindow, ColorToken.Tint);
            Stretch(window.rectTransform, -2, -2, -2, -2);       // its straight edges fall outside the clip
            var name = SkyLabel(visual, "Name", "Name", TextStyle.Button, ColorToken.TextPrimary, 32, 18, TextAlignmentOptions.Center, TL, TL, Vector2.zero, new Vector2(200, 40));
            var badge = SkyLabel(visual, "Badge", "", TextStyle.Button, ColorToken.TextSecondary, 24, 16, TextAlignmentOptions.Center, TL, TL, Vector2.zero, new Vector2(200, 30));
            var frame = SkyShape(visual, "Frame", SpriteSlot.SkyCardFrame, C, C, Vector2.zero, Vector2.one);
            Stretch(frame.rectTransform, -5, -3, -5, -5);
            var lockTag = SkyIcon(visual, SpriteSlot.SkyIconLock, TR, new Vector2(-26, -26), 72, "LockTag");

            var c = go.GetComponent<CollectionCard>();
            Ref(c, "visual", visual); Ref(c, "preview", pv); Ref(c, "nameText", name); Ref(c, "picture", pic); Ref(c, "window", window);
            Ref(c, "badgeText", badge); Ref(c, "frame", frame); Ref(c, "lockTag", lockTag); Ref(c, "button", btn);
            return go;
        }
    }
}
