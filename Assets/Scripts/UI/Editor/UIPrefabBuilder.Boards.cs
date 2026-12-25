using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RoadBuilderGame.UI.Editor
{
    /// <summary>Rewards, Settings and Collection: cream boards over a softly veiled live world.</summary>
    public static partial class UIPrefabBuilder
    {
        private static GameObject BuildRewards()
        {
            var root = ScreenRoot<RewardsScreen>("RewardsScreen", ShowStyle.Fade, out var c);
            SkyVeil(c, 0.45f);
            c = DesignFrameRect(c);
            var header = Group(c, "Header"); var daily = Group(c, "Daily"); var missionsGroup = Group(c, "Missions");
            var back = SkyHeader(header, "REWARDS", out _);
            SkyCounter(header, "CoinCounter", "CoinsText", SpriteSlot.SkyIconCoin, 44, 280, new Vector2(-60, -170), out var coinsText);
            SkyCounter(header, "GemsPill", "GemsText", SpriteSlot.SkyIconGem, 366, 210, new Vector2(-540, -170), out var gems);

            // Left: today's gift.
            var board = SkyShape(daily, "DailyBoard", SpriteSlot.SkyPanel, C, C, new Vector2(-580, -62), new Vector2(640, 780));
            SkyLabel(board.transform, "Caption", "DAILY REWARD", TextStyle.Heading, ColorToken.TextPrimary, 58, 32, TextAlignmentOptions.Center, TC, TC, new Vector2(0, -46), new Vector2(560, 72));
            SkyIcon(board.transform, SpriteSlot.SkyIconGift, C, new Vector2(0, 118), 230);
            var dayPill = SkyShape(board.transform, "DayPill", SpriteSlot.SkyPillYellow, C, C, new Vector2(0, -52), new Vector2(330, 74));
            var dayText = SkyText(dayPill.transform, "Day", "DAY 1 OF 7", TextStyle.Number, 42, 24, new Vector4(48, 30, 48, 24));
            RewardLine(board.transform, "Reward", TextAnchor.MiddleCenter, new Vector2(0, -140), new Vector2(560, 70), 52, out var dReward, out var dRewardGems, out var dGemsGroup);
            var dBtn = SkyBtn(board.transform, "ClaimButton", SpriteSlot.SkyButtonCoral, "CLAIM", 60, ColorToken.TextOnAccent, BC, BC, new Vector2(0, 58), new Vector2(520, 146));

            // Right: three missions for the day.
            var mBoard = SkyShape(missionsGroup, "MissionBoard", SpriteSlot.SkyPanel, C, C, new Vector2(330, -62), new Vector2(1100, 780));
            SkyLabel(mBoard.transform, "Caption", "TODAY'S MISSIONS", TextStyle.Heading, ColorToken.TextPrimary, 58, 32, TextAlignmentOptions.Center, TC, TC, new Vector2(0, -46), new Vector2(900, 72));

            var s = root.GetComponent<RewardsScreen>();
            for (int i = 0; i < 3; i++)
            {
                var rowRoot = SkyShape(mBoard.transform, "Mission" + i, SpriteSlot.SkyRow, C, C, new Vector2(0, 142 - i * 200), new Vector2(1010, 184)).transform;
                var t = SkyLabel(rowRoot, "Text", "", TextStyle.Button, ColorToken.TextPrimary, 42, 24, TextAlignmentOptions.MidlineLeft, L, L, new Vector2(40, 38), new Vector2(670, 70));
                var line = RewardLine(rowRoot, "Reward", TextAnchor.MiddleLeft, Vector2.zero, new Vector2(670, 56), 40, out var rw, out var rwGems, out var rwGemsGroup);
                Place(line, L, L, new Vector2(40, -36), new Vector2(670, 56));
                // Progress lives on the claim button while a mission is under way ("3/8"), so it needs no column of its own.
                var cl = SkyBtn(rowRoot, "ClaimButton", SpriteSlot.SkyButtonCoral, "CLAIM", 44, ColorToken.TextOnAccent, R, R, new Vector2(-28, 0), new Vector2(244, 118));
                string row = "missions.Array.data[" + i + "]";
                Ref(s, row + ".root", rowRoot.gameObject); Ref(s, row + ".text", t); Ref(s, row + ".reward", rw);
                Ref(s, row + ".rewardGems", rwGems); Ref(s, row + ".rewardGemsGroup", rwGemsGroup);
                Ref(s, row + ".claim", cl.button); Ref(s, row + ".claimLabel", cl.label); Ref(s, row + ".claimImage", cl.image);
            }

            Port(board.rectTransform, new Vector2(0.5f, 0.70f), C, Vector2.zero, 1.6f);
            Port(mBoard.rectTransform, new Vector2(0.5f, 0.27f), C, Vector2.zero, 1.68f);
            PortraitDone(c);

            Ref(s, "coinsText", coinsText); Ref(s, "gemsText", gems);
            Ref(s, "dailyTitle", dayText); Ref(s, "dailyReward", dReward);
            Ref(s, "dailyRewardGems", dRewardGems); Ref(s, "dailyRewardGemsGroup", dGemsGroup);
            Ref(s, "dailyButton", dBtn.button); Ref(s, "dailyButtonLabel", dBtn.label); Ref(s, "dailyButtonImage", dBtn.image);
            Ref(s, "backButton", back.button);
            return root;
        }

        /// <summary>"[coin] +50  [gem] +2": a row of icon + amount pairs laid out by a layout group, so a missing gem part leaves no gap.</summary>
        private static RectTransform RewardLine(Transform parent, string name, TextAnchor align, Vector2 pos, Vector2 size, float fontSize,
            out TextMeshProUGUI coins, out TextMeshProUGUI gems, out GameObject gemsGroup)
        {
            var line = Rect(name, parent);
            Place(line, C, C, pos, size);
            Row(line, 24, align);
            Pair(line, "CoinGroup", SpriteSlot.SkyIconCoin, "Coins", fontSize, out coins);
            gemsGroup = Pair(line, "GemGroup", SpriteSlot.SkyIconGem, "Gems", fontSize, out gems);
            return line;
        }

        private static void Row(RectTransform rt, float spacing, TextAnchor align)
        {
            var hl = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = spacing; hl.childAlignment = align;
            hl.childControlWidth = true; hl.childControlHeight = true; hl.childForceExpandWidth = false; hl.childForceExpandHeight = false;
        }

        private static GameObject Pair(Transform line, string name, SpriteSlot icon, string textName, float fontSize, out TextMeshProUGUI text)
        {
            var group = Rect(name, line);
            Row(group, 10, TextAnchor.MiddleLeft);
            float size = fontSize * 1.35f;
            var le = SkyIcon(group, icon, C, Vector2.zero, size).gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = size; le.preferredHeight = size;
            text = Label(group, textName, "+0", TextStyle.Number, ColorToken.TextPrimary, fontSize, TextAlignmentOptions.MidlineLeft);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            return group.gameObject;
        }

        [MenuItem("Road Builder/UI/Rebuild Settings Prefab Only")]
        public static void RebuildSettingsOnly() => Rebuild("Settings", () => Save(BuildSettings(), "SettingsScreen"));

        private static GameObject BuildSettings()
        {
            var root = ScreenRoot<SettingsScreen>("SettingsScreen", ShowStyle.Pop, out var c);
            Dim(root.transform, ColorToken.SkyInk, 0.55f, 0);
            c = DesignFrameRect(c);

            var board = SkyShape(c, "Board", SpriteSlot.SkyPanel, C, C, Vector2.zero, new Vector2(960, 720));
            SkyLabel(board.transform, "Title", "SETTINGS", TextStyle.Title, ColorToken.TextPrimary, 76, 40, TextAlignmentOptions.Center, TC, TC, new Vector2(0, -44), new Vector2(700, 92));
            var sound = SkyToggleRow(board.transform, "Sound", "SOUND", SpriteSlot.SkyIconSound, new Vector2(0, 124), new Vector2(860, 128));
            // Adaptive Challenge opt-in (gap list A1): default OFF; ON eases a stage the player keeps failing.
            var adaptive = SkyToggleRow(board.transform, "Adaptive", "ADAPTIVE CHALLENGE", SpriteSlot.SkyIconGear, new Vector2(0, -20), new Vector2(860, 128));
            SkyLabel(board.transform, "Credits", "Fonts: Lilita One and Baloo 2 (SIL OFL 1.1)", TextStyle.Button, ColorToken.TextSecondary, 26, 18, TextAlignmentOptions.Center, C, C, new Vector2(0, -124), new Vector2(820, 40));
            var close = SkyBtn(board.transform, "CloseButton", SpriteSlot.SkyButtonCoral, "DONE", 64, ColorToken.TextOnAccent, BC, BC, new Vector2(0, 56), new Vector2(460, 142));

            Port(board.rectTransform, new Vector2(0.5f, 0.55f), C, Vector2.zero, 1.85f);
            PortraitDone(c);

            var s = root.GetComponent<SettingsScreen>();
            Ref(s, "soundButton", sound.button); Ref(s, "soundButtonImage", sound.image); Ref(s, "soundLabel", sound.label);
            Ref(s, "adaptiveButton", adaptive.button); Ref(s, "adaptiveButtonImage", adaptive.image); Ref(s, "adaptiveLabel", adaptive.label);
            Ref(s, "closeButton", close.button);
            return root;
        }

        private static GameObject BuildTab()
        {
            var bg = SkyShape(null, "CollectionTab", SpriteSlot.SkyButtonCalm, C, C, Vector2.zero, new Vector2(214, 96), true);
            var go = bg.gameObject;
            SceneManager.MoveGameObjectToScene(go, _scene);
            var b = SkyClickable(bg);
            var label = SkyText(go.transform, "Label", "ALL", TextStyle.Button, 32, 16, new Vector4(30, 22, 30, 16));
            var t = go.AddComponent<CollectionTab>();
            Ref(t, "background", bg); Ref(t, "label", label); Ref(t, "button", b.button);
            return go;
        }

        private static GameObject BuildCollection(CollectionCard cardPrefab, CollectionTab tabPrefab)
        {
            var root = ScreenRoot<CollectionScreen>("CollectionScreen", ShowStyle.Fade, out var c);
            SkyVeil(c, 0.45f);
            c = DesignFrameRect(c);
            var header = Group(c, "Header");
            var back = SkyHeader(header, "VEHICLES", out var title);
            var countPill = SkyShape(header, "CountPill", SpriteSlot.SkyPill, TR, R, new Vector2(-44, -106), new Vector2(300, 68));
            var count = SkyText(countPill.transform, "Count", "0 items", TextStyle.Button, 34, 20, new Vector4(40, 20, 40, 14));
            Port(countPill.rectTransform, TR, R, new Vector2(-60, -170), 1.5f);

            var tabs = Rect("Tabs", c);
            Place(tabs, TC, TC, new Vector2(0, -172), new Vector2(1840, 110));
            var tabLayout = tabs.gameObject.AddComponent<HorizontalLayoutGroup>();
            tabLayout.spacing = 2; tabLayout.childAlignment = TextAnchor.MiddleCenter;
            tabLayout.childControlWidth = false; tabLayout.childControlHeight = false;
            tabLayout.childForceExpandWidth = false; tabLayout.childForceExpandHeight = false;

            var scrollGo = new GameObject("Scroll", typeof(RectTransform), typeof(ScrollRect));
            scrollGo.transform.SetParent(c, false);
            var scrollRt = (RectTransform)scrollGo.transform;
            scrollRt.anchorMin = Vector2.zero; scrollRt.anchorMax = Vector2.one;
            scrollRt.offsetMin = new Vector2(30, 24); scrollRt.offsetMax = new Vector2(-650, -290);
            var viewport = Rect("Viewport", scrollRt);
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();
            viewport.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0);
            var content = Rect("Content", viewport);
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1); content.pivot = new Vector2(0.5f, 1);
            content.offsetMin = Vector2.zero; content.offsetMax = Vector2.zero;
            var grid = content.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(230, 280); grid.spacing = new Vector2(16, 16);
            grid.padding = new RectOffset(16, 16, 20, 20); grid.childAlignment = TextAnchor.UpperCenter;
            grid.constraint = GridLayoutGroup.Constraint.Flexible;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.viewport = viewport; scroll.content = content; scroll.horizontal = false; scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Elastic; scroll.scrollSensitivity = 30f;

            var detail = Img(c, "Detail", SpriteSlot.SkyPanel, ColorToken.Tint);
            detail.rectTransform.anchorMin = new Vector2(1, 0); detail.rectTransform.anchorMax = new Vector2(1, 1); detail.rectTransform.pivot = new Vector2(1, 0.5f);
            detail.rectTransform.offsetMin = new Vector2(-640, 14); detail.rectTransform.offsetMax = new Vector2(-24, -280);
            var dBack = SkyShape(detail.transform, "PreviewBack", SpriteSlot.SkyRow, TC, TC, new Vector2(0, -42), new Vector2(530, 260));
            var dpv = new GameObject("Preview", typeof(RectTransform), typeof(Image));
            dpv.transform.SetParent(dBack.transform, false);
            Stretch((RectTransform)dpv.transform, 14, 14, 14, 14);
            var detailPreview = dpv.GetComponent<Image>(); detailPreview.preserveAspect = true; detailPreview.raycastTarget = false;
            TextMeshProUGUI Line(string n, TextStyle st, ColorToken tok, float max, float y, float h)
                => SkyLabel(detail.transform, n, "", st, tok, max, 18, TextAlignmentOptions.Center, TC, TC, new Vector2(0, y), new Vector2(530, h));
            var dName = Line("Name", TextStyle.Heading, ColorToken.TextPrimary, 44, -312, 54);
            var dGroup = Line("Group", TextStyle.Button, ColorToken.TextSecondary, 28, -366, 34);
            var dStatus = Line("Status", TextStyle.Button, ColorToken.Success, 26, -402, 34);
            var dNote = Line("Note", TextStyle.Button, ColorToken.TextSecondary, 26, -440, 84);
            dNote.textWrappingMode = TextWrappingModes.Normal; dNote.alignment = TextAlignmentOptions.Top;
            var dFoot = SkyLabel(detail.transform, "Footnote", "", TextStyle.Button, ColorToken.TextSecondary, 24, 16, TextAlignmentOptions.Center, BC, BC, new Vector2(0, 190), new Vector2(530, 56));
            dFoot.textWrappingMode = TextWrappingModes.Normal;
            var select = SkyBtn(detail.transform, "SelectButton", SpriteSlot.SkyButtonCoral, "SELECT", 48, ColorToken.TextOnAccent, BC, BC, new Vector2(0, 50), new Vector2(500, 132));

            // Portrait: the detail panel moves under the grid (full width), the grid takes the rest and flows into more columns.
            Port(tabs, TC, TC, new Vector2(0, -290), 1f);
            PortS(scrollRt, Vector2.zero, Vector2.one, C, new Vector2(0, 390), new Vector2(-60, -1640));
            PortS(detail.rectTransform, new Vector2(0, 0), new Vector2(1, 0), BC, new Vector2(0, 30), new Vector2(1860f / 1.5f - 1920f, 780), 1.5f);
            PortraitDone(c);

            var s = root.GetComponent<CollectionScreen>();
            Ref(s, "titleText", title); Ref(s, "countText", count); Ref(s, "backButton", back.button);
            Ref(s, "tabsRoot", tabs); Ref(s, "gridRoot", content); Ref(s, "scroll", scroll);
            Ref(s, "tabPrefab", tabPrefab); Ref(s, "cardPrefab", cardPrefab);
            Ref(s, "detailPreview", detailPreview); Ref(s, "detailName", dName); Ref(s, "detailGroup", dGroup);
            Ref(s, "detailStatus", dStatus); Ref(s, "detailNote", dNote); Ref(s, "footnote", dFoot);
            Ref(s, "selectButton", select.button); Ref(s, "selectButtonImage", select.image); Ref(s, "selectLabel", select.label);
            return root;
        }
    }
}
