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
            SkyVeil(root.transform, 0.45f); root.transform.Find("Veil").SetSiblingIndex(0);
            var c = DesignFrameRect(full);
            var actions = Group(c, "Actions");

            var cert = SkyShape(c, "ResultBoard", SpriteSlot.SkyPanel, C, C, new Vector2(-300, 104), new Vector2(980, 700));
            var reason = SkyLabel(cert.transform, "Reason", "FELL INTO THE CHASM!", TextStyle.Heading, ColorToken.TextPrimary, 54, 28, TextAlignmentOptions.Center, TC, TC, new Vector2(0, -52), new Vector2(860, 70));
            var row = SkyShape(cert.transform, "DistanceRow", SpriteSlot.SkyRow, C, C, new Vector2(0, 34), new Vector2(880, 330)).transform;
            SkyLabel(row, "DistanceCaption", "DISTANCE", TextStyle.Button, ColorToken.TextSecondary, 38, 24, TextAlignmentOptions.Center, TC, TC, new Vector2(0, -26), new Vector2(500, 48));
            var dist = SkyLabel(row, "Distance", "0 m", TextStyle.Title, ColorToken.Accent, 190, 80, TextAlignmentOptions.Center, C, C, new Vector2(0, -26), new Vector2(820, 220));

            var badge = Rect("NewBestBadge", cert.transform);
            Place(badge, TC, C, new Vector2(0, 6), new Vector2(360, 150));       // on the top edge of the board, clear of every text
            badge.localEulerAngles = new Vector3(0, 0, -4f);
            var badgePill = SkyShape(badge, "Pill", SpriteSlot.SkyPillYellow, C, C, new Vector2(20, 0), new Vector2(320, 84));
            SkyText(badgePill.transform, "BadgeText", "NEW BEST!", TextStyle.Heading, 44, 24, new Vector4(92, 34, 50, 28));
            SkyIcon(badge, SpriteSlot.SkyIconMedal, L, new Vector2(56, 0), 140, "Medal");

            var counter = SkyShape(cert.transform, "CoinCounter", SpriteSlot.SkyPill, C, C, new Vector2(-190, -238), new Vector2(360, 92));
            SkyIcon(counter.transform, SpriteSlot.SkyIconCoin, L, new Vector2(54, 4), 124);
            var won = SkyText(counter.transform, "CoinsText", "+0", TextStyle.Number, 62, 30, new Vector4(126, 28, 54, 20));
            var total = SkyLabel(cert.transform, "Total", "TOTAL 0", TextStyle.Button, ColorToken.TextSecondary, 40, 24, TextAlignmentOptions.MidlineLeft, C, L, new Vector2(40, -236), new Vector2(380, 56));

            // What the run earned on top: flips, air time, chests and gems.
            var board = SkyShape(c, "BonusBoard", SpriteSlot.SkyPanel, C, TC, new Vector2(550, 454), new Vector2(620, 360));
            SkyLabel(board.transform, "Title", "BONUSES", TextStyle.Heading, ColorToken.TextPrimary, 46, 28, TextAlignmentOptions.Center, TC, TC, new Vector2(0, -40), new Vector2(500, 60));
            var bonus = SkyLabel(board.transform, "Lines", "", TextStyle.Button, ColorToken.TextSecondary, 32, 18, TextAlignmentOptions.Center, C, C, new Vector2(0, 0), new Vector2(540, 160));
            bonus.textWrappingMode = TextWrappingModes.Normal;
            var gemsWon = SkyLabel(board.transform, "Gems", "", TextStyle.Number, ColorToken.Ink, 42, 24, TextAlignmentOptions.Center, BC, BC, new Vector2(0, 40), new Vector2(540, 52));

            var retry = SkyBtn(actions, "RetryButton", SpriteSlot.SkyButtonCoral, "PLAY AGAIN", 74, ColorToken.TextOnAccent, BC, BC, new Vector2(-118, 40), new Vector2(616, 176), 0f, 116f);
            SkyIcon(retry.rt, SpriteSlot.SkyIconPlay, R, new Vector2(-104, 6), 92, "Arrow");
            var menu = SkyBtn(actions, "MenuButton", SpriteSlot.SkyButtonCream, "MENU", 50, ColorToken.TextPrimary, BC, BC, new Vector2(-620, 52), new Vector2(340, 150), 92f);
            SkyIcon(menu.rt, SpriteSlot.SkyIconHouse, L, new Vector2(88, 5), 90);

            // Optional rewarded offers under the bonus board (each hidden unless allowed; clearly labelled optional, never shown mid-run).
            Btn Offer(string name, string label, float y)
            {
                var b = SkyBtn(c, name, SpriteSlot.SkyButtonCream, label, 38, ColorToken.TextPrimary, C, C, new Vector2(550, y), new Vector2(560, 116), 70f);
                b.label.textWrappingMode = TextWrappingModes.Normal; b.label.fontSizeMin = 16; b.label.lineSpacing = -10f;
                SkyIcon(b.rt, SpriteSlot.SkyIconFilm, L, new Vector2(84, 5), 80);
                b.button.gameObject.SetActive(false);
                return b;
            }
            var offerDouble = Offer("DoubleCoinsButton", "2X COINS (2 LEFT)\n<size=62%>OPTIONAL AD</size>", -124f);
            var offerRevive = Offer("ReviveButton", "REVIVE\n<size=62%>OPTIONAL AD</size>", 12f);
            var offerExtra = Offer("ExtraDailyButton", "EXTRA DAILY\n<size=62%>OPTIONAL AD</size>", -260f);

            // Portrait: one centred column; anchors are shares of the screen height, buttons last at thumb height.
            Port(cert.rectTransform, new Vector2(0.5f, 0.80f), C, Vector2.zero, 1.75f);
            Port(board.rectTransform, new Vector2(0.5f, 0.595f), TC, Vector2.zero, 1.7f);
            Port(offerDouble.rt, new Vector2(0.5f, 0.375f), C, Vector2.zero, 1.6f);
            Port(offerRevive.rt, new Vector2(0.5f, 0.315f), C, Vector2.zero, 1.6f);
            Port(offerExtra.rt, new Vector2(0.5f, 0.255f), C, Vector2.zero, 1.6f);
            Port(retry.rt, new Vector2(0.5f, 0.165f), C, Vector2.zero, 1.8f);
            Port(menu.rt, new Vector2(0.5f, 0.065f), C, Vector2.zero, 1.6f);
            PortraitDone(c);

            var s = root.GetComponent<ResultScreen>();
            Ref(s, "doubleButton", offerDouble.button); Ref(s, "reviveButton", offerRevive.button); Ref(s, "extraDailyButton", offerExtra.button);
            Ref(s, "doubleLabel", offerDouble.label); Ref(s, "extraDailyLabel", offerExtra.label);
            Ref(s, "reasonText", reason); Ref(s, "distanceText", dist); Ref(s, "newBestBadge", badge.gameObject);
            Ref(s, "coinsWonText", won); Ref(s, "totalText", total); Ref(s, "bonusText", bonus); Ref(s, "gemsText", gemsWon);
            Ref(s, "retryButton", retry.button); Ref(s, "menuButton", menu.button);
            return root;
        }
    }
}
