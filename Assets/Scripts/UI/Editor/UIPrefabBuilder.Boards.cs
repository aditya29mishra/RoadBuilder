using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RoadBuilderGame.UI.Editor
{
    /// <summary>Settings and Collection: cream boards over a softly veiled live world.</summary>
    public static partial class UIPrefabBuilder
    {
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

            var board = SkyShape(c, "Board", SpriteSlot.SkyPanel, C, C, Vector2.zero, new Vector2(960, 860));
            SkyLabel(board.transform, "Title", "SETTINGS", TextStyle.Title, ColorToken.TextPrimary, 76, 40, TextAlignmentOptions.Center, TC, TC, new Vector2(0, -44), new Vector2(700, 92));
            var sound = SkyToggleRow(board.transform, "Sound", "SOUND", SpriteSlot.SkyIconSound, new Vector2(0, 194), new Vector2(860, 128));
            // Adaptive Challenge opt-in (gap list A1): default OFF; ON eases a stage the player keeps failing.
            var adaptive = SkyToggleRow(board.transform, "Adaptive", "ADAPTIVE CHALLENGE", SpriteSlot.SkyIconGear, new Vector2(0, 50), new Vector2(860, 128));
            var privacy = SkyBtn(board.transform, "PrivacyButton", SpriteSlot.SkyButtonCalm, "PRIVACY", 42, ColorToken.TextPrimary, C, C, new Vector2(-219, -86), new Vector2(422, 108));
            var terms = SkyBtn(board.transform, "TermsButton", SpriteSlot.SkyButtonCalm, "TERMS", 42, ColorToken.TextPrimary, C, C, new Vector2(219, -86), new Vector2(422, 108));
            SkyLabel(board.transform, "Credits", "Fonts: Lilita One and Baloo 2 (SIL OFL 1.1)", TextStyle.Button, ColorToken.TextSecondary, 26, 18, TextAlignmentOptions.Center, C, C, new Vector2(0, -178), new Vector2(820, 40));
            var close = SkyBtn(board.transform, "CloseButton", SpriteSlot.SkyButtonCoral, "DONE", 64, ColorToken.TextOnAccent, BC, BC, new Vector2(0, 56), new Vector2(460, 142));

            Port(board.rectTransform, new Vector2(0.5f, 0.55f), C, Vector2.zero, 1.85f);
            PortraitDone(c);

            var s = root.GetComponent<SettingsScreen>();
            Ref(s, "soundButton", sound.button); Ref(s, "soundButtonImage", sound.image); Ref(s, "soundLabel", sound.label);
            Ref(s, "adaptiveButton", adaptive.button); Ref(s, "adaptiveButtonImage", adaptive.image); Ref(s, "adaptiveLabel", adaptive.label);
            Ref(s, "privacyButton", privacy.button); Ref(s, "termsButton", terms.button);
            Ref(s, "closeButton", close.button);
            return root;
        }

        [MenuItem("Road Builder/UI/Rebuild Legal Prefab Only")]
        public static void RebuildLegalOnly() => Rebuild("Legal", () => Save(BuildLegal(), "LegalScreen"));

        /// <summary>One board for the Privacy Policy and the Terms of Use; the text comes from Resources/Legal (written by Website/build.mjs).</summary>
        private static GameObject BuildLegal()
        {
            var root = ScreenRoot<LegalScreen>("LegalScreen", ShowStyle.Pop, out var c);
            Dim(root.transform, ColorToken.SkyInk, 0.55f, 0);
            c = DesignFrameRect(c);

            var board = SkyShape(c, "Board", SpriteSlot.SkyPanel, C, C, Vector2.zero, new Vector2(1500, 980));
            var title = SkyLabel(board.transform, "Title", "PRIVACY POLICY", TextStyle.Title, ColorToken.TextPrimary, 68, 36, TextAlignmentOptions.Center, TC, TC, new Vector2(0, -44), new Vector2(900, 84));

            var scrollRt = Rect("Scroll", board.transform);
            scrollRt.anchorMin = Vector2.zero; scrollRt.anchorMax = Vector2.one; scrollRt.offsetMin = new Vector2(84, 212); scrollRt.offsetMax = new Vector2(-76, -146);
            var hit = scrollRt.gameObject.AddComponent<Image>(); hit.color = new Color(0, 0, 0, 0);      // takes the drag
            var viewport = Rect("Viewport", scrollRt); Stretch(viewport); viewport.gameObject.AddComponent<RectMask2D>();
            var body = Label(viewport, "Body", "", TextStyle.Body, ColorToken.TextPrimary, 32, TextAlignmentOptions.TopLeft);
            body.enableAutoSizing = false; body.fontSize = 32; body.textWrappingMode = TextWrappingModes.Normal; body.overflowMode = TextOverflowModes.Overflow; body.richText = true; body.fontStyle = FontStyles.Bold; body.lineSpacing = -14;
            var brt = body.rectTransform; brt.anchorMin = new Vector2(0, 1); brt.anchorMax = Vector2.one; brt.pivot = new Vector2(0.5f, 1f); brt.offsetMin = new Vector2(0, -600); brt.offsetMax = new Vector2(-24, 0);
            body.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = scrollRt.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport; scroll.content = brt; scroll.horizontal = false; scroll.movementType = ScrollRect.MovementType.Elastic; scroll.scrollSensitivity = 40;

            var close = SkyBtn(board.transform, "CloseButton", SpriteSlot.SkyButtonCoral, "DONE", 60, ColorToken.TextOnAccent, BC, BC, new Vector2(0, 52), new Vector2(420, 130));
            Port(board.rectTransform, C, C, Vector2.zero, 1.6f, new Vector2(1100, 1640));
            PortraitDone(c);

            var s = root.GetComponent<LegalScreen>();
            Ref(s, "title", title); Ref(s, "body", body); Ref(s, "scroll", scroll); Ref(s, "closeButton", close.button);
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
