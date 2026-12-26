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
            var back = SkyRoundIcon(header, "BackButton", SpriteSlot.SkyIconBack, TL, new Vector2(106, -106), 124, 78);
            Port(back.rt, TL, C, new Vector2(170, -170), 1.6f);
            SkyCounter(header, "CoinCounter", "CoinsText", SpriteSlot.SkyIconCoin, 44, 280, new Vector2(-60, -170), out var coinsText);

            // Left: what the card rail below shows. The one in use has a coral plate.
            var worldTab = SkyRoundIcon(tabs, "WorldTab", SpriteSlot.SkyIconPlanet, TL, new Vector2(140, -330), 152, 116);
            var roadTab = SkyRoundIcon(tabs, "RoadTab", SpriteSlot.SkyIconRoad, TL, new Vector2(140, -506), 152, 112);

            // Right: RACE!, or the price of the locked card that was tapped.
            var race = SkyBtn(rightPanel, "RaceButton", SpriteSlot.SkyButtonCoral, null, 80, ColorToken.TextOnAccent, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-44, 262), new Vector2(400, 146));
            var raceFace = Rect("RaceFace", race.rt); Stretch(raceFace);
            SkyLabel(raceFace, "Label", "RACE!", TextStyle.Button, ColorToken.TextOnAccent, 80, 40, TextAlignmentOptions.Center, C, C, new Vector2(0, 5), new Vector2(330, 100));
            var priceFace = Rect("PriceFace", race.rt); Stretch(priceFace);
            SkyIcon(priceFace, SpriteSlot.SkyIconCoin, C, new Vector2(-96, 5), 96, "Coin");
            var price = SkyLabel(priceFace, "Price", "0", TextStyle.Number, ColorToken.TextOnAccent, 72, 34, TextAlignmentOptions.MidlineLeft, C, L, new Vector2(-34, 5), new Vector2(190, 92));
            priceFace.gameObject.SetActive(false);

            // Roads only: grip, speed and coins as pictures with dots.
            var traits = SkyShape(rightPanel, "Traits", SpriteSlot.SkyPill, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-44, 424), new Vector2(620, 64)).rectTransform;
            SpriteSlot[] traitIcons = { SpriteSlot.SkyIconSpring, SpriteSlot.SkyIconBoost, SpriteSlot.SkyIconCoin }; string[] traitFields = { "gripDots", "speedDots", "coinDots" };
            var s = root.GetComponent<WorldsScreen>();
            for (int i = 0; i < 3; i++)
            {
                float x = 36f + i * 200f;
                SkyIcon(traits, traitIcons[i], L, new Vector2(x + 26f, 2), 50, traitFields[i] + "Icon");
                var dots = new Object[5];
                for (int d = 0; d < 5; d++) dots[d] = SkyShape(traits, traitFields[i] + d, SpriteSlot.SkyPipOff, L, L, new Vector2(x + 58f + d * 24f, 2), new Vector2(20, 20));
                Refs(s, traitFields[i], dots);
            }

            var rail = BuildRail(full, "Rail", cardPrefab, BC, BC, new Vector2(0, 14), new Vector2(1920, 220));

            Port(worldTab.rt, TL, C, new Vector2(230, -520), 1.7f);
            Port(roadTab.rt, TL, C, new Vector2(230, -840), 1.7f);
            Port(traits, BC, BC, new Vector2(0, 960), 1.8f);
            Port(race.rt, BC, BC, new Vector2(0, 620), 1.9f);
            PortRail(rail.GetComponent<RectTransform>(), 2.3f, 220);
            PortraitDone(c);

            Ref(s, "rail", rail); Ref(s, "coinsText", coinsText);
            Ref(s, "worldTab", worldTab.button); Ref(s, "roadTab", roadTab.button);
            Ref(s, "worldTabImage", worldTab.rt.Find("Round").GetComponent<Image>()); Ref(s, "roadTabImage", roadTab.rt.Find("Round").GetComponent<Image>());
            Ref(s, "raceButton", race.button); Ref(s, "raceImage", race.image); Ref(s, "raceFace", raceFace.gameObject);
            Ref(s, "priceFace", priceFace.gameObject); Ref(s, "priceText", price); Ref(s, "traits", traits.gameObject); Ref(s, "backButton", back.button);
            return root;
        }

        private static GameObject BuildGarage(CollectionCard cardPrefab)
        {
            var root = ScreenRoot<GarageScreen>("GarageScreen", ShowStyle.Fade, out var full);
            var c = DesignFrameRect(full);
            var header = Group(c, "Header"); var rightPanel = Group(c, "RightPanel");
            var back = SkyRoundIcon(header, "BackButton", SpriteSlot.SkyIconBack, TL, new Vector2(106, -106), 124, 78);
            Port(back.rt, TL, C, new Vector2(170, -170), 1.6f);
            SkyCounter(header, "CoinCounter", "CoinsText", SpriteSlot.SkyIconCoin, 44, 280, new Vector2(-60, -170), out var coinsText);

            // Left: the five upgrades as pictures with dots and a price.
            const float rowW = 456f, rowH = 100f, pitch = 108f;
            var board = SkyShape(c, "UpgradeBoard", SpriteSlot.SkyPanel, TL, TL, new Vector2(40, -200), new Vector2(480, pitch * 5 + 20));
            string[] names = { "ENGINE", "SUSPENSION", "INK TANK", "BOOST", "SHIELD" };
            SpriteSlot[] icons = { SpriteSlot.SkyIconEngine, SpriteSlot.SkyIconSpring, SpriteSlot.SkyIconInk, SpriteSlot.SkyIconBoost, SpriteSlot.SkyIconShield };
            var g = root.GetComponent<GarageScreen>();
            for (int i = 0; i < 5; i++)
            {
                var r = SkyShape(board.transform, "Upgrade_" + names[i], SpriteSlot.SkyRow, TC, TC, new Vector2(0, -(SkyPad + 10 + i * pitch)), new Vector2(rowW, rowH)).transform;
                SkyIcon(r, icons[i], L, new Vector2(54, 0), 78);
                var t = SkyLabel(r, "Title", names[i], TextStyle.Button, ColorToken.TextSecondary, 24, 16, TextAlignmentOptions.MidlineLeft, L, L, new Vector2(104, 22), new Vector2(186, 32));
                var pips = new Object[5];
                for (int p = 0; p < 5; p++) pips[p] = SkyShape(r, "Pip" + p, SpriteSlot.SkyPipOff, L, L, new Vector2(104 + p * 37, -14), new Vector2(32, 22));
                var up = SkyBtn(r, "UpgradeButton", SpriteSlot.SkyButtonCoral, null, 28, ColorToken.TextOnAccent, R, R, new Vector2(-8, 0), new Vector2(150, 88));
                var costIcon = SkyIcon(up.rt, SpriteSlot.SkyIconCoin, C, new Vector2(-40, 3), 44, "CostIcon");
                var cost = SkyLabel(up.rt, "Cost", "", TextStyle.Number, ColorToken.TextOnAccent, 34, 18, TextAlignmentOptions.MidlineLeft, C, L, new Vector2(-14, 3), new Vector2(76, 42));
                var maxTick = SkyIcon(up.rt, SpriteSlot.SkyIconTick, C, new Vector2(0, 2), 60, "MaxTick"); maxTick.gameObject.SetActive(false);

                string row = "rows.Array.data[" + i + "]";
                Ref(g, row + ".title", t); Ref(g, row + ".cost", cost); Ref(g, row + ".costIcon", costIcon.gameObject);
                Ref(g, row + ".maxTick", maxTick.gameObject); Ref(g, row + ".button", up.button); Ref(g, row + ".buttonImage", up.image);
                Refs(g, row + ".pips", pips);
            }

            // Right: which vehicle this is, and one button: its price, or that it is in use.
            var info = SkyShape(rightPanel, "NamePlate", SpriteSlot.SkyPill, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-44, 424), new Vector2(400, 68));
            var carName = SkyText(info.transform, "CarName", "", TextStyle.Heading, 36, 20, new Vector4(40, 20, 40, 14));
            var action = SkyBtn(rightPanel, "ActionButton", SpriteSlot.SkyButtonCoral, "EQUIP", 56, ColorToken.TextOnAccent, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-44, 254), new Vector2(400, 146));
            var priceIcon = SkyIcon(action.rt, SpriteSlot.SkyIconCoin, L, new Vector2(92, 4), 84, "PriceIcon"); priceIcon.gameObject.SetActive(false);

            var rail = BuildRail(full, "VehicleRail", cardPrefab, BC, BC, new Vector2(0, 14), new Vector2(1920, 208));

            Port(board.rectTransform, TL, TL, new Vector2(40, -330), 1.7f);
            Port(info.rectTransform, BC, BC, new Vector2(0, 960), 1.8f);
            Port(action.rt, BC, BC, new Vector2(0, 620), 1.9f);
            PortRail(rail.GetComponent<RectTransform>(), 2.3f, 208);
            PortraitDone(c);

            Ref(g, "rail", rail); Ref(g, "coinsText", coinsText); Ref(g, "carNameText", carName); Ref(g, "actionLabel", action.label);
            Ref(g, "actionImage", action.image); Ref(g, "actionButton", action.button); Ref(g, "backButton", back.button); Ref(g, "priceIcon", priceIcon.gameObject);
            return root;
        }

        private static GameObject BuildCard()
        {
            var go = new GameObject("CollectionCard", typeof(RectTransform), typeof(Image), typeof(Button), typeof(PressFeedback), typeof(CollectionCard));
            SceneManager.MoveGameObjectToScene(go, _scene);
            var size = new Vector2(232, 156 + CollectionCard.PillRoom); var plate = size - new Vector2(0f, CollectionCard.PillRoom);     // CollectionCard sizes itself per kind when it is bound
            ((RectTransform)go.transform).sizeDelta = size;
            var hit = go.GetComponent<Image>();
            hit.color = new Color(0, 0, 0, 0);                         // invisible, but takes the tap
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = hit; btn.transition = Selectable.Transition.None;

            // Everything visible lives in 'Visual' so the selected card can lift without fighting the layout.
            var visual = Rect("Visual", go.transform);
            var lift = Rect("Rest", go.transform); Stretch(lift, 0, CollectionCard.PillRoom, 0, 0);     // the pill hangs into the room below
            visual.SetParent(lift, false);
            Place(visual, C, C, Vector2.zero, plate);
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
            var badge = SkyLabel(visual, "Badge", "", TextStyle.Button, ColorToken.Danger, 20, 12, TextAlignmentOptions.Center, TC, TC, new Vector2(0, -8), new Vector2(170, 26));
            var frame = SkyShape(visual, "Frame", SpriteSlot.SkyCardFrame, C, C, Vector2.zero, Vector2.one);
            Stretch(frame.rectTransform, -5, -3, -5, -5);
            var lockTag = SkyIcon(visual, SpriteSlot.SkyIconLock, BC, new Vector2(0, 48), 62, "LockTag");
            var price = SkyShape(visual, "Price", SpriteSlot.SkyPill, BC, C, new Vector2(0, 2), new Vector2(150, 48)).rectTransform;
            SkyIcon(price, SpriteSlot.SkyIconCoin, L, new Vector2(38, 2), 48, "Coin");
            var priceText = SkyLabel(price, "PriceText", "0", TextStyle.Number, ColorToken.TextPrimary, 30, 16, TextAlignmentOptions.Center, L, L, new Vector2(64, 1), new Vector2(90, 38));
            var tick = SkyIcon(visual, SpriteSlot.SkyIconTick, BC, new Vector2(0, 4), 62, "Tick");

            var c = go.GetComponent<CollectionCard>();
            Ref(c, "visual", visual); Ref(c, "preview", pv); Ref(c, "picture", pic); Ref(c, "window", window); Ref(c, "badgeText", badge);
            Ref(c, "frame", frame); Ref(c, "lockTag", lockTag); Ref(c, "button", btn); Ref(c, "price", price); Ref(c, "priceText", priceText); Ref(c, "tick", tick);
            return go;
        }
    }
}
