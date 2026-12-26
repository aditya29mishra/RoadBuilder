using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI.Editor
{
    /// <summary>The screens of a run: race display, pause and result.</summary>
    public static partial class UIPrefabBuilder
    {
        private static GameObject BuildHud()
        {
            var root = ScreenRoot<HudScreen>("HudScreen", ShowStyle.Fade, out var c);
            c = DesignFrameRect(c);

            // Grouped by corner so each cluster moves as one thing; every element keeps its own edge anchor.
            var topLeft = Group(c, "TopLeft"); var topCenter = Group(c, "TopCenter"); var topRight = Group(c, "TopRight");
            var bottomLeft = Group(c, "BottomLeft"); var bottomCenter = Group(c, "BottomCenter"); var bottomRight = Group(c, "BottomRight");

            // Top left: hearts, with pause beside them. Top centre: distance. Top right: coins and gems.
            var heartPill = SkyShape(topLeft, "HeartPill", SpriteSlot.SkyPill, TL, TL, new Vector2(36, -30), new Vector2(282, 88));
            var hearts = new Object[3];
            for (int i = 0; i < 3; i++) hearts[i] = SkyIcon(heartPill.transform, SpriteSlot.SkyHeartOn, C, new Vector2((i - 1) * 80, 4), 70, "Heart" + i);
            var pause = SkyRoundButton(topLeft, "PauseButton", SpriteSlot.SkyIconPause, null, TL, new Vector2(400, -74), 62, out _);

            var odo = SkyShape(topCenter, "Odometer", SpriteSlot.SkyPill, TC, TC, new Vector2(0, -28), new Vector2(360, 104));
            var distance = SkyText(odo.transform, "Distance", "0 m", TextStyle.Number, 66, 32, new Vector4(56, 32, 56, 22));

            var coins = SkyShape(topRight, "CoinCounter", SpriteSlot.SkyPill, TR, TR, new Vector2(-36, -36), new Vector2(290, 72));
            SkyIcon(coins.transform, SpriteSlot.SkyIconCoin, L, new Vector2(42, 3), 96);
            var coinsText = SkyText(coins.transform, "CoinsText", "0", TextStyle.Number, 46, 24, new Vector4(98, 21, 42, 15));
            var gemPill = SkyShape(topRight, "GemsPill", SpriteSlot.SkyPill, TR, TR, new Vector2(-36, -142), new Vector2(210, 62));
            SkyIcon(gemPill.transform, SpriteSlot.SkyIconGem, L, new Vector2(40, 3), 80);
            var gemsHud = SkyText(gemPill.transform, "GemsText", "0", TextStyle.Number, 40, 22, new Vector4(84, 19, 38, 14));

            // Bottom left: speed dial. Bottom centre: ink. Bottom right: boost.
            var speedo = ArtImg(bottomLeft, "Speedometer", SpriteSlot.SkySpeedo, Vector2.zero, Vector2.zero, new Vector2(20, 14), new Vector2(256, 256));
            var needle = ArtImg(speedo.transform, "Needle", SpriteSlot.SkyNeedle, C, new Vector2(0.5f, 0.06f), new Vector2(0, 4), new Vector2(18, 84));
            ArtImg(speedo.transform, "Hub", SpriteSlot.SkyHub, C, C, new Vector2(0, 4), new Vector2(34, 34));
            var speed = SkyLabel(speedo.transform, "Speed", "0", TextStyle.Number, ColorToken.TextPrimary, 46, 24, TextAlignmentOptions.Center, C, C, new Vector2(0, -44), new Vector2(120, 48));
            SkyLabel(speedo.transform, "Unit", "KM/H", TextStyle.Button, ColorToken.TextSecondary, 22, 16, TextAlignmentOptions.Center, C, C, new Vector2(0, -75), new Vector2(100, 26));

            var inkFrame = SkyShape(bottomCenter, "InkFrame", SpriteSlot.SkyPill, BC, BC, new Vector2(0, 34), new Vector2(680, 74));
            var inkBar = SkyShape(inkFrame.transform, "InkBar", SpriteSlot.SkyTrack, C, C, new Vector2(24, 3), new Vector2(592, 44)).rectTransform;
            var fill = SkyShape(inkBar, "Fill", SpriteSlot.SkyBarBlue, C, C, Vector2.zero, Vector2.one);
            Stretch(fill.rectTransform);
            var inkLabel = SkyText(inkBar, "InkLabel", "INK 100%", TextStyle.Button, 30, 18, new Vector4(20, 3, 20, 3));
            SkyIcon(inkFrame.transform, SpriteSlot.SkyIconInk, L, new Vector2(46, 12), 104);

            var boost = SkyBtn(bottomRight, "BoostButton", SpriteSlot.SkyButtonCoral, "BOOST", 58, ColorToken.TextOnAccent, BR, BR, new Vector2(-36, 34), new Vector2(360, 146), 74f);
            boost.label.rectTransform.offsetMin = new Vector2(boost.label.rectTransform.offsetMin.x, 68);
            SkyIcon(boost.rt, SpriteSlot.SkyIconBoost, L, new Vector2(80, 5), 100);
            var boostCost = SkyLabel(boost.rt, "Cost", "5 COINS", TextStyle.Button, ColorToken.TextOnAccent, 30, 18, TextAlignmentOptions.Center, C, C, new Vector2(38, -28), new Vector2(210, 36));
            // The free boost meter: fills from air time, flips and coin combos; full means the next boost costs nothing.
            var meterFrame = SkyShape(bottomRight, "BoostMeterFrame", SpriteSlot.SkyPill, BR, BR, new Vector2(-46, 194), new Vector2(340, 40));
            var meter = SkyShape(meterFrame.transform, "BoostMeter", SpriteSlot.SkyTrack, C, C, new Vector2(0, 2), new Vector2(316, 22)).rectTransform;
            meter.GetComponent<Image>().pixelsPerUnitMultiplier = 40f / 22f;
            var meterFill = SkyShape(meter, "Fill", SpriteSlot.SkyBarYellow, C, C, Vector2.zero, Vector2.one);
            meterFill.pixelsPerUnitMultiplier = 40f / 22f; Stretch(meterFill.rectTransform);

            // One top-centre message stack under the distance (banner, toast, combo), each in its own fixed slot so no two ever overlap.
            // These words sit straight on the world: sunny yellow or white, HudScreen gives them a navy outline.
            var combo = Label(topCenter, "Combo", "", TextStyle.Heading, ColorToken.SkySun, 54);
            StackSlot(combo.rectTransform, -358f, 56f); AutoFit(combo, 28f, 48f);
            var power = Label(bottomCenter, "PowerUps", "", TextStyle.Button, ColorToken.Tint, 32);
            Place(power.rectTransform, BC, BC, new Vector2(0, 122), new Vector2(900, 44)); AutoFit(power, 20f, 32f);
            var toast = Label(c, "Toast", "", TextStyle.Title, ColorToken.SkySun, 48);
            StackSlot(toast.rectTransform, -306f, 50f); AutoFit(toast, 26f, 44f);

            // Stage event warning (S1 banner, S2 sign, S3 edge flash). Tints come from the zone colour tokens at run time; the words are the non-colour channel.
            var stageBanner = Label(c, "StageBanner", "", TextStyle.Heading, ColorToken.SkySun, 64);
            StackSlot(stageBanner.rectTransform, -228f, 76f); AutoFit(stageBanner, 30f, 56f);
            stageBanner.alpha = 0f;
            // The surface tutorial icon hangs under the banner text (a child, so it scales with it); the HUD sets sprite and visibility.
            var bannerIconGo = new GameObject("StageBannerIcon", typeof(RectTransform), typeof(Image));
            bannerIconGo.transform.SetParent(stageBanner.transform, false);
            var bannerIcon = bannerIconGo.GetComponent<Image>(); bannerIcon.raycastTarget = false; bannerIcon.preserveAspect = true;
            Place((RectTransform)bannerIconGo.transform, BC, new Vector2(0.5f, 1f), new Vector2(0, -8), new Vector2(96, 96));
            bannerIconGo.SetActive(false);
            var sign = Img(c, "StageSign", SpriteSlot.Pill, ColorToken.SurfaceAlt, 0.92f);
            Place(sign.rectTransform, TC, TC, new Vector2(0, -150), new Vector2(420, 70));   // persistent: right under the distance, above the boss hover band
            var signName = Label(sign.transform, "SignName", "", TextStyle.Number, ColorToken.SkyInk, 40, TextAlignmentOptions.MidlineLeft);
            Stretch(signName.rectTransform, 34, 0, 150, 0);
            var signMetres = Label(sign.transform, "SignMetres", "", TextStyle.Number, ColorToken.SkyInk, 40, TextAlignmentOptions.MidlineRight);
            Stretch(signMetres.rectTransform, 0, 0, 34, 0);
            sign.gameObject.SetActive(false);
            var flashL = Img(c, "EdgeFlashLeft", SpriteSlot.None, ColorToken.Danger, 0f);
            Place(flashL.rectTransform, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(110, 0));
            flashL.rectTransform.anchorMax = new Vector2(0, 1); flashL.rectTransform.sizeDelta = new Vector2(110, 0);
            var flashR = Img(c, "EdgeFlashRight", SpriteSlot.None, ColorToken.Danger, 0f);
            Place(flashR.rectTransform, new Vector2(1, 0), new Vector2(1, 0), Vector2.zero, new Vector2(110, 0));
            flashR.rectTransform.anchorMax = new Vector2(1, 1); flashR.rectTransform.sizeDelta = new Vector2(110, 0);

            // Portrait: same corners, bigger; the message stack moves down with the taller distance plate. The right column ends above the boss meter.
            Port(heartPill.rectTransform, TL, TL, new Vector2(24, -20), 1.4f);
            Port(pause.rt, TL, C, new Vector2(590, -108), 1.4f);
            Port(odo.rectTransform, TC, TC, new Vector2(70, -20), 1.4f);
            Port(coins.rectTransform, TR, TR, new Vector2(-24, -20), 1.25f);
            Port(gemPill.rectTransform, TR, TR, new Vector2(-24, -140), 1.2f);
            Port(speedo.rectTransform, Vector2.zero, Vector2.zero, new Vector2(20, 14), 1.6f);
            Port(inkFrame.rectTransform, BC, BC, new Vector2(0, 30), 1.25f);
            Port(boost.rt, BR, BR, new Vector2(-24, 24), 1.35f);
            Port(meterFrame.rectTransform, BR, BR, new Vector2(-34, 250), 1.35f);
            Port(power.rectTransform, BC, BC, new Vector2(0, 280), 1.4f);
            Port(sign.rectTransform, TC, TC, new Vector2(0, -236), 1.2f);
            PortS(stageBanner.rectTransform, new Vector2(0, 1), Vector2.one, TC, new Vector2(0, -336), new Vector2(-600, 76));
            PortS(toast.rectTransform, new Vector2(0, 1), Vector2.one, TC, new Vector2(0, -420), new Vector2(-600, 50));
            PortS(combo.rectTransform, new Vector2(0, 1), Vector2.one, TC, new Vector2(0, -476), new Vector2(-600, 56));
            PortraitDone(c);

            var s = root.GetComponent<HudScreen>();
            Ref(s, "worldTextMaterial", WorldTextMaterial(stageBanner));
            Ref(s, "stageBanner", stageBanner); Ref(s, "stageBannerIcon", bannerIcon); Ref(s, "stageSign", sign.rectTransform); Ref(s, "stageSignName", signName); Ref(s, "stageSignMetres", signMetres);
            Ref(s, "edgeFlashLeft", flashL); Ref(s, "edgeFlashRight", flashR);
            Ref(s, "distanceText", distance); Ref(s, "speedText", speed); Ref(s, "coinsText", coinsText);
            Refs(s, "hearts", hearts); Ref(s, "inkBar", inkBar); Ref(s, "inkFill", fill.rectTransform);
            Ref(s, "inkLabel", inkLabel); Ref(s, "boostButton", boost.button); Ref(s, "needle", needle.rectTransform);
            Ref(s, "boostMeter", meterFill.rectTransform); Ref(s, "boostCostText", boostCost); Ref(s, "comboText", combo);
            Ref(s, "powerText", power); Ref(s, "toastText", toast); Ref(s, "gemsText", gemsHud); Ref(s, "pauseButton", pause.button);
            return root;
        }

        /// <summary>The display font with a navy outline, for words that lie straight on the world.</summary>
        private static Material WorldTextMaterial(TMP_Text sample)
        {
            var font = sample.font; string path = Path.GetDirectoryName(AssetDatabase.GetAssetPath(font)) + "/" + font.name + " Outline.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(font.material); AssetDatabase.CreateAsset(mat, path); }
            else mat.CopyPropertiesFromMaterial(font.material);
            mat.EnableKeyword("OUTLINE_ON");
            mat.SetFloat(ShaderUtilities.ID_FaceDilate, 0.2f);
            mat.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.28f);
            mat.SetColor(ShaderUtilities.ID_OutlineColor, UIThemeManager.Current.GetColor(ColorToken.SkyInk));
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject BuildPause()
        {
            var root = ScreenRoot<PauseScreen>("PauseScreen", ShowStyle.Pop, out var c);
            Dim(root.transform, ColorToken.SkyInk, 0.55f, 0);
            c = DesignFrameRect(c);

            var board = SkyShape(c, "Board", SpriteSlot.SkyPanel, C, C, Vector2.zero, new Vector2(820, 680));
            SkyLabel(board.transform, "Title", "PAUSED", TextStyle.Title, ColorToken.TextPrimary, 76, 40, TextAlignmentOptions.Center, TC, TC, new Vector2(0, -44), new Vector2(600, 92));
            var sound = SkyToggleRow(board.transform, "Sound", "SOUND", SpriteSlot.SkyIconSound, new Vector2(0, 104), new Vector2(720, 128));
            var resume = SkyBtn(board.transform, "ResumeButton", SpriteSlot.SkyButtonCoral, "RESUME", 74, ColorToken.TextOnAccent, C, C, new Vector2(0, -60), new Vector2(600, 164), 0f, 80f);
            SkyIcon(resume.rt, SpriteSlot.SkyIconPlay, R, new Vector2(-124, 6), 94, "Arrow");
            var quit = SkyBtn(board.transform, "QuitButton", SpriteSlot.SkyButtonCream, "QUIT TO MENU", 40, ColorToken.TextPrimary, C, C, new Vector2(0, -232), new Vector2(480, 118), 56f);
            SkyIcon(quit.rt, SpriteSlot.SkyIconHouse, L, new Vector2(80, 5), 76);

            Port(board.rectTransform, new Vector2(0.5f, 0.55f), C, Vector2.zero, 2f);
            PortraitDone(c);

            var s = root.GetComponent<PauseScreen>();
            Ref(s, "resumeButton", resume.button); Ref(s, "quitButton", quit.button);
            Ref(s, "soundButton", sound.button); Ref(s, "soundButtonImage", sound.image); Ref(s, "soundLabel", sound.label);
            return root;
        }

        /// <summary>A setting: icon, name and an ON/OFF switch. The word on the switch says the state too, not only the colour.</summary>
        private static Btn SkyToggleRow(Transform parent, string name, string caption, SpriteSlot icon, Vector2 pos, Vector2 size)
        {
            var row = SkyShape(parent, name + "Row", SpriteSlot.SkyRow, C, C, pos, size).transform;
            SkyIcon(row, icon, L, new Vector2(70, 0), 82);
            SkyLabel(row, name + "Caption", caption, TextStyle.Heading, ColorToken.TextPrimary, 44, 24, TextAlignmentOptions.MidlineLeft, L, L, new Vector2(130, 0), new Vector2(size.x - 390, 70));
            var img = ArtImg(row, name + "Button", SpriteSlot.SkyToggleOn, R, R, new Vector2(-24, 0), new Vector2(210, 104));
            img.raycastTarget = true;
            var b = SkyClickable(img);
            b.label = SkyLabel(img.transform, "Label", "ON", TextStyle.Button, ColorToken.TextOnAccent, 38, 22, TextAlignmentOptions.Center, C, C, new Vector2(-38, 0), new Vector2(110, 56));
            return b;
        }

        private static GameObject BuildResult()
        {
            var root = ScreenRoot<ResultScreen>("ResultScreen", ShowStyle.Pop, out var full);
            SkyVeil(root.transform, 0.08f); root.transform.Find("Veil").SetSiblingIndex(0);
            var c = DesignFrameRect(full);
            var actions = Group(c, "Actions");
            var s = root.GetComponent<ResultScreen>();

            // No boards: stars, number, way and coins stand straight on the world (concept: Docs/incoming-art/ui-gpt/r2_result.png).
            var show = Rect("Show", c); Place(show, C, C, Vector2.zero, new Vector2(1500, 700));
            var stars = new Object[3];
            for (int i = 0; i < 3; i++) stars[i] = SkyIcon(show, SpriteSlot.SkyIconStarOff, C, new Vector2((i - 1) * 176, i == 1 ? 350 : 326), i == 1 ? 184 : 152, "Star" + i);
            var dist = SkyLabel(show, "Distance", "0 m", TextStyle.Title, ColorToken.SkySun, 200, 80, TextAlignmentOptions.Center, C, C, new Vector2(0, 156), new Vector2(1000, 220));
            var world = WorldTextMaterial(dist); dist.fontSharedMaterial = world;

            var way = SkyShape(show, "Way", SpriteSlot.SkyTrack, C, C, new Vector2(0, -56), new Vector2(1120, 44)).rectTransform;
            var room = Rect("FillRoom", way); Stretch(room, 6, 6, 6, 6);
            var fill = Img(room, "Fill", SpriteSlot.SkyBarYellow, ColorToken.Tint).rectTransform; Stretch(fill); fill.anchorMax = new Vector2(0.5f, 1f);
            var flag = SkyIcon(way, SpriteSlot.SkyIconFlag, new Vector2(0.9f, 0.5f), new Vector2(0, 52), 112, "Flag").rectTransform;
            var car = SkyIcon(way, SpriteSlot.None, new Vector2(0.5f, 0.5f), new Vector2(0, 50), 150, "Car");

            var carGroup = car.gameObject.AddComponent<CanvasGroup>(); carGroup.ignoreParentGroups = true; carGroup.blocksRaycasts = false; carGroup.interactable = false;      // it comes out of the world, so it never fades in

            var haul = Rect("Haul", show); Place(haul, C, C, new Vector2(330, -186), new Vector2(900, 110)); Row(haul, 56, TextAnchor.MiddleCenter);
            Pair(haul, "CoinGroup", SpriteSlot.SkyIconCoin, "Coins", 84, out var won); won.color = Color.white;
            var gemsGroup = Pair(haul, "GemGroup", SpriteSlot.SkyIconGem, "Gems", 84, out var gemsWon);
            foreach (var t in new[] { won, gemsWon })
            {
                var themed = t.GetComponent<ThemedText>(); themed.overrideColor = true; themed.colorToken = ColorToken.TextOnAccent; themed.Apply();
                t.fontSharedMaterial = world;
            }

            var retry = SkyBtn(actions, "RetryButton", SpriteSlot.SkyButtonCoral, "PLAY AGAIN", 72, ColorToken.TextOnAccent, BC, BC, new Vector2(0, 40), new Vector2(600, 172));
            var menu = SkyRoundIcon(actions, "MenuButton", SpriteSlot.SkyIconHouse, BC, new Vector2(-416, 126), 152, 100);

            // Optional rewarded offers (each hidden unless allowed): a film picture and what it gives.
            Btn Offer(string name, Vector2 at)
            {
                var b = SkyRoundIcon(actions, name, SpriteSlot.SkyIconFilm, BC, at, 152, 96);
                var ad = SkyShape(b.rt, "AdTag", SpriteSlot.SkyPill, C, C, new Vector2(-48, 62), new Vector2(82, 42)).rectTransform;
                SkyLabel(ad, "Label", "AD", TextStyle.Button, ColorToken.SkyInk, 24, 14, TextAlignmentOptions.Center, C, C, Vector2.zero, new Vector2(60, 32));
                b.button.gameObject.SetActive(false);
                return b;
            }
            var offerDouble = Offer("DoubleCoinsButton", new Vector2(416, 126));
            var twice = SkyShape(offerDouble.rt, "Tag", SpriteSlot.SkyPillYellow, C, C, new Vector2(0, -72), new Vector2(130, 48)).rectTransform;
            SkyIcon(twice, SpriteSlot.SkyIconCoin, L, new Vector2(36, 1), 44, "Coin");
            SkyLabel(twice, "Label", "x2", TextStyle.Number, ColorToken.SkyInk, 32, 18, TextAlignmentOptions.Center, L, L, new Vector2(60, 1), new Vector2(66, 40));
            var offerRevive = Offer("ReviveButton", new Vector2(596, 126));
            SkyIcon(offerRevive.rt, SpriteSlot.SkyHeartOn, C, new Vector2(52, -54), 72, "Heart");

            Port(show, new Vector2(0.5f, 0.66f), C, Vector2.zero, 1.5f);
            Port(retry.rt, BC, BC, new Vector2(0, 420), 2f);
            Port(menu.rt, BC, C, new Vector2(-420, 230), 1.7f);
            Port(offerDouble.rt, BC, C, new Vector2(0, 230), 1.7f);
            Port(offerRevive.rt, BC, C, new Vector2(420, 230), 1.7f);
            PortraitDone(c);

            Ref(s, "distanceText", dist); Ref(s, "coinsWonText", won); Ref(s, "gemsText", gemsWon); Ref(s, "gemsGroup", gemsGroup); Refs(s, "stars", stars);
            Ref(s, "wayFill", fill); Ref(s, "wayCar", car.rectTransform); Ref(s, "wayCarImage", car); Ref(s, "wayFlag", flag);
            Ref(s, "retryButton", retry.button); Ref(s, "menuButton", menu.button); Ref(s, "doubleButton", offerDouble.button); Ref(s, "reviveButton", offerRevive.button);
            return root;
        }
    }
}
