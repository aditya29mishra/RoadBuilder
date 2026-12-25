using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI.Editor
{
    /// <summary>
    /// Home in the Clear Sky look (approved concept: Docs/incoming-art/ui-gpt/home_concept_C.png). There is no backdrop: the live world, the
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

            var logo = ArtImg(hdrC, "Logo", SpriteSlot.SkyLogo, TC, TC, new Vector2(0, -34), new Vector2(880, 190));

            // Coins: cream pill with the coin standing over its left end.
            var coins = SkyPlate(hdrL, "CoinCounter", SpriteSlot.SkyPill, TL, TL, new Vector2(62, -62), new Vector2(320, 68));
            ArtImg(coins, "Coin", SpriteSlot.SkyIconCoin, L, C, new Vector2(38, 3), new Vector2(108, 108));
            var coinsText = SkyText(coins, "CoinsText", "0", TextStyle.Number, 50, 26, new Vector4(108, 20, 46, 14));

            var settings = SkyRoundButton(hdrR, "SettingsButton", SpriteSlot.SkyIconGear, null, TR, new Vector2(-114, -106), 78, out _);

            // Left column: things to collect today. Right column: progress.
            var daily = SkyRoundButton(hdrL, "DailyButton", SpriteSlot.SkyIconCalendar, "DAILY", TL, new Vector2(182, -322), 112, out _);
            var dailyPill = SkyPlate(daily.rt, "InfoPill", SpriteSlot.SkyPillYellow, C, C, new Vector2(0, -121), new Vector2(196, 52));
            var dailyInfo = SkyText(dailyPill, "DailyInfo", "+100 COINS", TextStyle.Button, 30, 18, new Vector4(32, 18, 32, 14));
            var rewards = SkyRoundButton(hdrL, "RewardsButton", SpriteSlot.SkyIconGift, "REWARDS", TL, new Vector2(182, -612), 112, out _);
            var rewardsDot = ArtImg(rewards.rt, "Dot", SpriteSlot.SkyDot, C, C, new Vector2(64, 86), new Vector2(76, 76));
            var progress = SkyRoundButton(hdrR, "ProgressButton", SpriteSlot.SkyIconMedal, "PROGRESS", TR, new Vector2(-182, -322), 112, out _);
            var progressDot = ArtImg(progress.rt, "Dot", SpriteSlot.SkyDot, C, C, new Vector2(64, 86), new Vector2(76, 76));

            // Best distance is information, not a button: a pill with the pin, no round plate, so it does not look tappable.
            var bestPlate = SkyPlate(hdrR, "BestPlate", SpriteSlot.SkyPill, TR, C, new Vector2(-182, -560), new Vector2(278, 68));
            ArtImg(bestPlate, "Pin", SpriteSlot.SkyIconPin, L, C, new Vector2(50, 12), new Vector2(76, 76));
            var best = SkyText(bestPlate, "BestText", "BEST 0 m", TextStyle.Number, 34, 20, new Vector4(88, 20, 36, 14));

            var play = SkyWideButton(controls, "PlayButton", SpriteSlot.SkyButtonCoral, new Vector2(0, 36), new Vector2(640, 212));
            var shadow = SkyText(play.rt, "LabelShadow", "RACE!", TextStyle.Button, 122, 60, new Vector4(60, 28, 190, 24), ColorToken.SkyShade);
            shadow.rectTransform.anchoredPosition += new Vector2(0, -6);
            var playLabel = SkyText(play.rt, "Label", "RACE!", TextStyle.Button, 122, 60, new Vector4(60, 28, 190, 24), ColorToken.Tint);
            play.label = playLabel;
            ArtImg(play.rt, "Arrow", SpriteSlot.SkyIconPlay, R, C, new Vector2(-150, 6), new Vector2(122, 122));

            var garage = SkyWideButton(controls, "GarageButton", SpriteSlot.SkyButtonCream, new Vector2(-590, 48), new Vector2(440, 152));
            ArtImg(garage.rt, "Icon", SpriteSlot.SkyIconWrench, L, C, new Vector2(112, 5), new Vector2(104, 104));
            SkyText(garage.rt, "Label", "GARAGE", TextStyle.Button, 58, 30, new Vector4(176, 26, 46, 18));
            var worlds = SkyWideButton(controls, "WorldsButton", SpriteSlot.SkyButtonCream, new Vector2(590, 48), new Vector2(440, 152));
            ArtImg(worlds.rt, "Icon", SpriteSlot.SkyIconGlobe, L, C, new Vector2(112, 5), new Vector2(104, 104));
            SkyText(worlds.rt, "Label", "WORLDS", TextStyle.Button, 58, 30, new Vector4(176, 26, 46, 18));

            // "Press back again to exit": shown for two seconds after the first Android Back on Home.
            var exitPlate = SkyPlate(c, "ExitHint", SpriteSlot.SkyPill, TC, TC, new Vector2(0, -250), new Vector2(560, 68));
            var exitLabel = SkyText(exitPlate, "Label", "PRESS BACK AGAIN TO EXIT", TextStyle.Button, 32, 18, new Vector4(40, 20, 40, 14));
            exitPlate.gameObject.SetActive(false);

            // Portrait: header on top, logo across the width below it, the columns beside the sky, the three controls stacked at thumb height.
            Port(coins, TL, TL, new Vector2(70, -90), 1.7f);
            Port(settings.rt, TR, C, new Vector2(-170, -170), 1.7f);
            Port(logo.rectTransform, TC, TC, new Vector2(0, -330), 1.95f);
            Port(daily.rt, TL, C, new Vector2(270, -1020), 1.6f);
            Port(rewards.rt, TL, C, new Vector2(270, -1500), 1.6f);
            Port(progress.rt, TR, C, new Vector2(-270, -1020), 1.6f);
            Port(bestPlate, TR, C, new Vector2(-270, -1300), 1.6f);
            Port(exitPlate, TC, TC, new Vector2(0, -760), 1.7f);
            Port(play.rt, BC, BC, new Vector2(0, 480), 1.95f);
            Port(garage.rt, BC, BC, new Vector2(-470, 110), 1.9f);
            Port(worlds.rt, BC, BC, new Vector2(470, 110), 1.9f);
            PortraitDone(c);

            var s = root.GetComponent<HomeScreen>();
            Ref(s, "coinsText", coinsText); Ref(s, "bestText", best);
            Ref(s, "playButton", play.button); Ref(s, "garageButton", garage.button);
            Ref(s, "worldsButton", worlds.button); Ref(s, "settingsButton", settings.button);
            Ref(s, "titlePlate", logo.rectTransform);
            Ref(s, "rewardsButton", rewards.button); Ref(s, "rewardsDot", rewardsDot.gameObject);
            Ref(s, "progressButton", progress.button); Ref(s, "progressDot", progressDot.gameObject);
            Ref(s, "dailyButton", daily.button); Ref(s, "dailyText", dailyInfo); Ref(s, "exitHint", exitLabel);
            Refs(s, "popIns", new Object[] { play.rt, garage.rt, worlds.rt, coins, settings.rt, daily.rt, progress.rt, rewards.rt, bestPlate });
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
