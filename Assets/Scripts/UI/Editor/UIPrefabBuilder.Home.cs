using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI.Editor
{
    /// <summary>
    /// Home in the Clear Sky look (concept: Docs/incoming-art/ui-gpt/r2_home.png). There is no backdrop: the live world, the
    /// showcase car, the road and the magic brush fill the screen behind it (RoadGameManager.FrameHome).
    /// </summary>
    public static partial class UIPrefabBuilder
    {
        private const float SkyPad = 16f;                    // shadow margin baked into every Clear Sky plate
        private static readonly Vector2 L = new Vector2(0f, 0.5f), R = new Vector2(1f, 0.5f);

        [MenuItem("Road Builder/UI/Build Home Only")]
        public static void BuildHomeOnly()
        {
            _scene = EditorSceneManager.NewPreviewScene();
            try { Save(BuildHome(), "HomeScreen"); }
            finally { EditorSceneManager.ClosePreviewScene(_scene); }
            AssetDatabase.SaveAssets();
            MotionPrefabBuilder.Reapply();
            Debug.Log("[UIPrefabBuilder] HomeScreen prefab rebuilt");
        }

        private static GameObject BuildHome()
        {
            var root = ScreenRoot<HomeScreen>("HomeScreen", ShowStyle.Fade, out var c);
            c = DesignFrameRect(c);

            var hdrL = Group(c, "HeaderLeft");
            var hdrC = Group(c, "HeaderCenter");
            var hdrR = Group(c, "HeaderRight");
            var controls = Group(c, "Controls");

            var logo = ArtImg(hdrC, "Logo", SpriteSlot.SkyLogo, TC, TC, new Vector2(0, -30), new Vector2(760, 164));

            // Coins: cream pill with the coin standing over its left end.
            var coins = SkyPlate(hdrL, "CoinCounter", SpriteSlot.SkyPill, TL, TL, new Vector2(62, -50), new Vector2(300, 68));
            ArtImg(coins, "Coin", SpriteSlot.SkyIconCoin, L, C, new Vector2(38, 3), new Vector2(104, 104));
            var coinsText = SkyText(coins, "CoinsText", "0", TextStyle.Number, 50, 26, new Vector4(108, 20, 46, 14));

            // Level bar: this level's star, the way to the next star, and the gift that waits there. A tap opens the bubble with the numbers.
            var level = SkyHit(hdrL, "LevelButton", TL, L, new Vector2(40, -204), new Vector2(470, 104));
            var track = SkyShape(level.rt, "Track", SpriteSlot.SkyTrack, L, L, new Vector2(56, -2), new Vector2(300, 36)).rectTransform;
            var fillRoom = Rect("FillRoom", track); Stretch(fillRoom, 5, 5, 5, 5);
            var levelFill = Img(fillRoom, "Fill", SpriteSlot.SkyBarYellow, ColorToken.Tint).rectTransform; Stretch(levelFill); levelFill.anchorMax = new Vector2(0.4f, 1f);
            SkyIcon(level.rt, SpriteSlot.SkyIconGift, L, new Vector2(424, 2), 78, "Gift");
            var star = SkyIcon(level.rt, SpriteSlot.SkyIconStar, L, new Vector2(48, 0), 92, "Star");
            var levelText = SkyLabel(star.transform, "Level", "1", TextStyle.Number, ColorToken.SkyInk, 36, 18, TextAlignmentOptions.Center, C, C, new Vector2(0, -3), new Vector2(54, 44));
            var next = SkyIcon(level.rt, SpriteSlot.SkyIconStar, L, new Vector2(362, 0), 80, "NextStar");
            var nextText = SkyLabel(next.transform, "Level", "2", TextStyle.Number, ColorToken.SkyInk, 32, 16, TextAlignmentOptions.Center, C, C, new Vector2(0, -3), new Vector2(48, 40));
            var bubble = SkyShape(level.rt, "Bubble", SpriteSlot.SkyPill, L, L, new Vector2(500, 0), new Vector2(440, 76)).rectTransform;
            var levelMetres = SkyLabel(bubble, "Metres", "0 / 250 m", TextStyle.Number, ColorToken.TextPrimary, 34, 18, TextAlignmentOptions.Center, L, L, new Vector2(40, 2), new Vector2(230, 48));
            SkyIcon(bubble, SpriteSlot.SkyIconCoin, R, new Vector2(-150, 3), 54, "Coin");
            var levelGift = SkyLabel(bubble, "Gift", "+0", TextStyle.Number, ColorToken.TextPrimary, 34, 18, TextAlignmentOptions.MidlineLeft, R, L, new Vector2(-118, 2), new Vector2(90, 48));
            bubble.gameObject.SetActive(false);

            // Everything beside the race is a round button with one picture.
            var settings = SkyRoundIcon(hdrR, "SettingsButton", SpriteSlot.SkyIconGear, TR, new Vector2(-114, -106), 124, 78);
            var calendar = SkyRoundIcon(hdrL, "CalendarButton", SpriteSlot.SkyIconStreak, TL, new Vector2(140, -364), 152, 112);
            var calendarDot = ArtImg(calendar.rt, "Dot", SpriteSlot.SkyDot, C, C, new Vector2(56, 58), new Vector2(68, 68));
            var shop = SkyRoundIcon(hdrL, "ShopButton", SpriteSlot.SkyIconShop, TL, new Vector2(140, -548), 152, 122);
            var challenge = SkyRoundIcon(hdrR, "ChallengeButton", SpriteSlot.SkyIconFlag, TR, new Vector2(-140, -364), 152, 104);
            var reward = SkyShape(challenge.rt, "Reward", SpriteSlot.SkyPillYellow, C, C, new Vector2(0, -78), new Vector2(148, 48)).rectTransform;
            SkyIcon(reward, SpriteSlot.SkyIconCoin, L, new Vector2(36, 1), 46, "Coin");
            var challengeCoins = SkyLabel(reward, "Coins", "100", TextStyle.Number, ColorToken.SkyInk, 30, 16, TextAlignmentOptions.Center, L, L, new Vector2(62, 1), new Vector2(84, 40));
            var challengeTick = SkyIcon(challenge.rt, SpriteSlot.SkyIconTick, C, new Vector2(52, -54), 66, "Tick");
            challengeTick.gameObject.SetActive(false);

            var play = SkyWideButton(controls, "PlayButton", SpriteSlot.SkyButtonCoral, new Vector2(0, 30), new Vector2(560, 186));
            var shadow = SkyText(play.rt, "LabelShadow", "RACE!", TextStyle.Button, 112, 56, new Vector4(56, 26, 56, 22), ColorToken.SkyShade);
            shadow.rectTransform.anchoredPosition += new Vector2(0, -6);
            play.label = SkyText(play.rt, "Label", "RACE!", TextStyle.Button, 112, 56, new Vector4(56, 26, 56, 22), ColorToken.Tint);
            var garage = SkyRoundIcon(controls, "GarageButton", SpriteSlot.SkyIconWrench, BC, new Vector2(-396, 138), 164, 104);
            var worlds = SkyRoundIcon(controls, "WorldsButton", SpriteSlot.SkyIconPlanet, BC, new Vector2(396, 138), 164, 124);

            // "Press back again to exit": shown for two seconds after the first Android Back on Home.
            var exitPlate = SkyPlate(c, "ExitHint", SpriteSlot.SkyPill, TC, TC, new Vector2(0, -250), new Vector2(560, 68));
            var exitLabel = SkyText(exitPlate, "Label", "PRESS BACK AGAIN TO EXIT", TextStyle.Button, 32, 18, new Vector4(40, 20, 40, 14));
            exitPlate.gameObject.SetActive(false);

            // Portrait: header on top, logo across the width below it, the columns beside the sky, the controls at thumb height.
            Port(coins, TL, TL, new Vector2(70, -80), 1.7f);
            Port(level.rt, TL, L, new Vector2(40, -330), 1.6f);
            Port(settings.rt, TR, C, new Vector2(-170, -170), 1.7f);
            Port(logo.rectTransform, TC, TC, new Vector2(0, -470), 2.2f);
            Port(calendar.rt, TL, C, new Vector2(230, -1080), 1.7f);
            Port(shop.rt, TL, C, new Vector2(230, -1420), 1.7f);
            Port(challenge.rt, TR, C, new Vector2(-230, -1080), 1.7f);
            Port(exitPlate, TC, TC, new Vector2(0, -900), 1.7f);
            Port(play.rt, BC, BC, new Vector2(0, 130), 1.9f);
            Port(garage.rt, BC, C, new Vector2(-760, 330), 1.7f);
            Port(worlds.rt, BC, C, new Vector2(760, 330), 1.7f);
            PortraitDone(c);

            var s = root.GetComponent<HomeScreen>();
            Ref(s, "coinsText", coinsText); Ref(s, "titlePlate", logo.rectTransform); Ref(s, "exitHint", exitLabel);
            Ref(s, "playButton", play.button); Ref(s, "garageButton", garage.button); Ref(s, "worldsButton", worlds.button); Ref(s, "settingsButton", settings.button);
            Ref(s, "calendarButton", calendar.button); Ref(s, "calendarDot", calendarDot.gameObject); Ref(s, "shopButton", shop.button);
            Ref(s, "challengeButton", challenge.button); Ref(s, "challengeCoins", challengeCoins); Ref(s, "challengeReward", reward.gameObject); Ref(s, "challengeTick", challengeTick.gameObject);
            Ref(s, "levelButton", level.button); Ref(s, "levelFill", levelFill); Ref(s, "levelText", levelText); Ref(s, "nextLevelText", nextText);
            Ref(s, "levelBubble", bubble.gameObject); Ref(s, "levelMetres", levelMetres); Ref(s, "levelGift", levelGift);
            Refs(s, "popIns", new Object[] { play.rt, garage.rt, worlds.rt, coins, level.rt, settings.rt, calendar.rt, shop.rt, challenge.rt });
            return root;
        }

        // ---- Clear Sky building blocks (sizes are the visible plate; the shadow margin is added here) ----

        /// <summary>A sliced plate in its own colours, not tappable.</summary>
        private static RectTransform SkyPlate(Transform parent, string name, SpriteSlot slot, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var img = Img(parent, name, slot, ColorToken.Tint);
            Place(img.rectTransform, anchor, pivot, pos, size + Vector2.one * (SkyPad * 2f));
            return img.rectTransform;
        }

        private static Btn SkyWideButton(Transform parent, string name, SpriteSlot slot, Vector2 pos, Vector2 size)
        {
            var img = Img(parent, name, slot, ColorToken.Tint, 1f, raycast: true);
            Place(img.rectTransform, BC, BC, pos, size + Vector2.one * (SkyPad * 2f));
            return SkyClickable(img);
        }

        /// <summary>A round cream button with one picture. <paramref name="plate"/> is the visible diameter; the tap area is a little bigger.</summary>
        private static Btn SkyRoundIcon(Transform parent, string name, SpriteSlot icon, Vector2 anchor, Vector2 centre, float plate, float iconSize)
        {
            var hit = SkyHit(parent, name, anchor, C, centre, Vector2.one * (plate + 14f));
            float d = plate * (196f / 164f);                 // the shadow margin of the round plate
            ArtImg(hit.rt, "Round", SpriteSlot.SkyRound, C, C, Vector2.zero, new Vector2(d, d));
            ArtImg(hit.rt, "Icon", icon, C, C, new Vector2(0, 3), new Vector2(iconSize, iconSize));
            return hit;
        }

        /// <summary>An invisible button; what it shows is put inside it.</summary>
        private static Btn SkyHit(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var hit = Img(parent, name, SpriteSlot.None, ColorToken.Tint, 0f, raycast: true);
            Place(hit.rectTransform, anchor, pivot, pos, size);
            return SkyClickable(hit);
        }

        /// <summary>Round plate with an icon and, when given, a label pill under it. The tap area is the whole group.</summary>
        private static Btn SkyRoundButton(Transform parent, string name, SpriteSlot icon, string label, Vector2 anchor, Vector2 centre, float iconSize, out TextMeshProUGUI text)
        {
            bool named = label != null;
            var hit = Img(parent, name, SpriteSlot.None, ColorToken.Tint, 0f, raycast: true);
            Place(hit.rectTransform, anchor, C, centre, named ? new Vector2(230, 236) : new Vector2(140, 140));
            float d = named ? 164f + SkyPad * 2f : 124f * (196f / 164f);
            ArtImg(hit.transform, "Round", SpriteSlot.SkyRound, C, C, new Vector2(0, named ? 34 : 0), new Vector2(d, d));
            ArtImg(hit.transform, "Icon", icon, C, C, new Vector2(0, named ? 44 : 3), new Vector2(iconSize, iconSize));
            text = null;
            if (named)
            {
                var pill = SkyPlate(hit.transform, "Pill", SpriteSlot.SkyPill, C, C, new Vector2(0, -68), new Vector2(224, 68));
                text = SkyText(pill, "Label", label, TextStyle.Button, 40, 22, new Vector4(40, 21, 40, 15));
            }
            return SkyClickable(hit);
        }

        private static Btn SkyClickable(Image img)
        {
            var btn = img.gameObject.AddComponent<Button>();
            img.gameObject.AddComponent<PressFeedback>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.None;     // PressFeedback owns the press animation
            return new Btn { button = btn, image = img, rt = img.rectTransform };
        }

        private static TextMeshProUGUI SkyText(Transform parent, string name, string value, TextStyle style, float max, float min, Vector4 pad, ColorToken token = ColorToken.SkyInk)
        {
            var t = Label(parent, name, value, style, token, max);
            AutoFit(t, min, max);
            Stretch(t.rectTransform, pad.x, pad.y, pad.z, pad.w);
            return t;
        }
    }
}
