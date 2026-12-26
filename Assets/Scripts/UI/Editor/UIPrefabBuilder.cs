using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace RoadBuilderGame.UI.Editor
{
    /// <summary>
    /// Lays out every screen as a prefab from themed components (nothing is built at runtime). Re-run any time:
    /// it rewrites the prefabs in place. Menu: Road Builder > UI > Build Screen Prefabs.
    /// </summary>
    public static partial class UIPrefabBuilder
    {
        public const string Dir = "Assets/Prefabs/UI";
        public const string ScreensDir = Dir + "/Screens";
        public const string RootPath = Dir + "/UIRoot.prefab";
        public const string ComponentsDir = Dir + "/Components";

        private static Scene _scene;

        private static readonly Vector2 TL = new Vector2(0, 1), TR = new Vector2(1, 1), TC = new Vector2(0.5f, 1);
        private static readonly Vector2 BC = new Vector2(0.5f, 0), BR = new Vector2(1, 0), C = new Vector2(0.5f, 0.5f);

        /// <summary>Rebuilds only the HUD prefab (used when the HUD gains an element; the other screens are left byte for byte alone).</summary>
        [MenuItem("Road Builder/UI/Build HUD Prefab Only")]
        public static void BuildHudOnly()
        {
            Directory.CreateDirectory(ScreensDir);
            _scene = EditorSceneManager.NewPreviewScene();
            try { Save(BuildHud(), "HudScreen"); }
            finally { EditorSceneManager.ClosePreviewScene(_scene); }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            MotionPrefabBuilder.Reapply();
            Debug.Log("[UIPrefabBuilder] HudScreen prefab rebuilt");
        }

        /// <summary>Rebuilds only the screens that carry a portrait layout (Home, Worlds, Garage, Result); everything else is left byte for byte alone.</summary>
        [MenuItem("Road Builder/UI/Build Portrait Screens Only")]
        public static void BuildPortraitScreens()
        {
            var cardPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ComponentsDir + "/CollectionCard.prefab").GetComponent<CollectionCard>();
            _scene = EditorSceneManager.NewPreviewScene();
            try
            {
                Save(BuildHome(), "HomeScreen");
                Save(BuildWorlds(cardPrefab), "WorldsScreen");
                Save(BuildGarage(cardPrefab), "GarageScreen");
                Save(BuildResult(), "ResultScreen");
            }
            finally { EditorSceneManager.ClosePreviewScene(_scene); }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            MotionPrefabBuilder.Reapply();
            Debug.Log("[UIPrefabBuilder] Portrait screens rebuilt");
        }

        [MenuItem("Road Builder/UI/Build Screen Prefabs")]
        public static void BuildAll()
        {
            Directory.CreateDirectory(ScreensDir);
            Directory.CreateDirectory(ComponentsDir);


            _scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var cardPrefab = SaveComponent<CollectionCard>(BuildCard(), "CollectionCard");
                var tabPrefab = SaveComponent<CollectionTab>(BuildTab(), "CollectionTab");
                Save(BuildHome(), "HomeScreen");
                Save(BuildWorlds(cardPrefab), "WorldsScreen");
                Save(BuildGarage(cardPrefab), "GarageScreen");
                Save(BuildHud(), "HudScreen");
                Save(BuildResult(), "ResultScreen");
                Save(BuildSettings(), "SettingsScreen"); Save(BuildLegal(), "LegalScreen");
                Save(BuildCalendar(), "CalendarScreen");
                Save(BuildShop(), "ShopScreen");
                Save(BuildRewardPopup(), "RewardPopup");
                Save(BuildPause(), "PauseScreen");
                Save(BuildCollection(cardPrefab, tabPrefab), "CollectionScreen");
                SaveRoot(BuildRoot());
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(_scene);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            MotionPrefabBuilder.Reapply();
            Debug.Log("[UIPrefabBuilder] Prefabs written to " + Dir);
        }

        private static void Save(GameObject root, string name)
        {
            PrefabUtility.SaveAsPrefabAsset(root, ScreensDir + "/" + name + ".prefab");
            Object.DestroyImmediate(root);
        }

        private static T SaveComponent<T>(GameObject root, string name) where T : Component
        {
            var asset = PrefabUtility.SaveAsPrefabAsset(root, ComponentsDir + "/" + name + ".prefab");
            Object.DestroyImmediate(root);
            return asset.GetComponent<T>();
        }

        private static void SaveRoot(GameObject root)
        {
            PrefabUtility.SaveAsPrefabAsset(root, RootPath);
            Object.DestroyImmediate(root);
        }

        // ======================================================================== SCREENS
        /// <summary>
        /// The 1920x1080 design frame: all controls of a screen are anchored inside it (see DesignFrame). Full-bleed art
        /// (background, dim) stays outside it, on the screen content itself.
        /// </summary>
        private static RectTransform DesignFrameRect(Transform content)
        {
            var rt = Rect("Frame", content);
            Place(rt, C, C, Vector2.zero, DesignFrame.DesignSize);
            rt.gameObject.AddComponent<DesignFrame>();
            return rt;
        }

        /// <summary>A stretch container that only groups its children; they keep their own edge anchors.</summary>
        private static RectTransform Group(Transform parent, string name)
        {
            var rt = Rect(name, parent);
            Stretch(rt);
            return rt;
        }


        /// <summary>Illustrated, non-tinted image from a theme slot at its designed aspect. Never takes taps.</summary>
        private static Image ArtImg(Transform parent, string name, SpriteSlot slot, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, float rotZ = 0f)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(ThemedImage));
            go.transform.SetParent(parent, false);
            var ti = go.GetComponent<ThemedImage>();
            ti.slot = slot; ti.colorToken = ColorToken.Tint; ti.tint = false;
            ti.Apply();
            var img = go.GetComponent<Image>();
            img.raycastTarget = false; img.preserveAspect = true; img.type = Image.Type.Simple;
            Place((RectTransform)go.transform, anchor, pivot, pos, size);
            go.transform.localEulerAngles = new Vector3(0, 0, rotZ);
            return img;
        }

        /// <summary>A horizontal scroll strip for CollectionCards. Returns the CardRail on it.</summary>
        private static CardRail BuildRail(Transform parent, string name, CollectionCard cardPrefab, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(ScrollRect), typeof(CardRail));
            go.transform.SetParent(parent, false);
            Place((RectTransform)go.transform, anchor, pivot, pos, size);
            // Rails run the full screen width (edge to edge), whatever the screen shape; only their height is fixed.
            var rr = (RectTransform)go.transform;
            rr.anchorMin = new Vector2(0, anchor.y); rr.anchorMax = new Vector2(1, anchor.y);
            rr.sizeDelta = new Vector2(0, size.y); rr.anchoredPosition = new Vector2(0, pos.y);

            var viewport = Rect("Viewport", (RectTransform)go.transform);
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();
            var vpImg = viewport.gameObject.AddComponent<Image>();
            vpImg.color = new Color(0, 0, 0, 0);

            var content = Rect("Content", viewport);
            content.anchorMin = new Vector2(0, 0); content.anchorMax = new Vector2(0, 1); content.pivot = new Vector2(0, 0.5f);
            content.offsetMin = Vector2.zero; content.offsetMax = Vector2.zero;
            var row = content.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 22; row.padding = new RectOffset(40, 40, 10, 10); row.childAlignment = TextAnchor.MiddleLeft;
            row.childControlWidth = false; row.childControlHeight = false;
            row.childForceExpandWidth = false; row.childForceExpandHeight = false;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = go.GetComponent<ScrollRect>();
            scroll.viewport = viewport; scroll.content = content;
            scroll.horizontal = true; scroll.vertical = false;
            scroll.movementType = ScrollRect.MovementType.Elastic; scroll.scrollSensitivity = 30f;
            scroll.decelerationRate = 0.12f;

            var rail = go.GetComponent<CardRail>();
            Ref(rail, "scroll", scroll); Ref(rail, "content", content); Ref(rail, "cardPrefab", cardPrefab);
            return rail;
        }


        /// <summary>Full-width top slot inside the safe-area frame: <paramref name="top"/> below the top edge, side margins so text never reaches a screen edge or the boss meter.</summary>
        // ---- Portrait variants (see PortraitLayout / DesignFrame). Canvas units: 1920 wide, 3413 high minimum. ----
        private static readonly System.Collections.Generic.List<PortraitLayout.Entry> _port = new System.Collections.Generic.List<PortraitLayout.Entry>();

        private static void Port(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, float scale, Vector2? size = null)
            => _port.Add(new PortraitLayout.Entry { target = rt, anchorMin = anchor, anchorMax = anchor, pivot = pivot, position = pos, size = size ?? rt.sizeDelta, scale = scale });

        /// <summary>Portrait entry with separate min/max anchors (a rect that stretches with the screen height). With a stretched axis the size is an offset pair, as in a RectTransform's sizeDelta.</summary>
        private static void PortS(RectTransform rt, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size, float scale = 1f)
            => _port.Add(new PortraitLayout.Entry { target = rt, anchorMin = aMin, anchorMax = aMax, pivot = pivot, position = pos, size = size, scale = scale });

        /// <summary>A rail runs edge to edge: in portrait it is scaled up, so its stretched width shrinks by the same factor.</summary>
        private static void PortRail(RectTransform rt, float scale, float height)
            => _port.Add(new PortraitLayout.Entry { target = rt, anchorMin = new Vector2(0f, 0f), anchorMax = new Vector2(1f, 0f), pivot = BC, position = new Vector2(0f, 6f), size = new Vector2(-1920f * (1f - 1f / scale), height), scale = scale });

        private static void PortraitDone(RectTransform frame)
        {
            var pl = frame.gameObject.AddComponent<PortraitLayout>();
            pl.Entries = _port.ToArray(); _port.Clear();
        }

        private static void StackSlot(RectTransform r, float top, float height)
        {
            r.anchorMin = new Vector2(0f, 1f); r.anchorMax = new Vector2(1f, 1f); r.pivot = new Vector2(0.5f, 1f);
            r.offsetMin = new Vector2(300f, top - height); r.offsetMax = new Vector2(-300f, top);
        }

        private static void AutoFit(TMP_Text t, float min, float max)
        {
            t.enableAutoSizing = true; t.fontSizeMin = min; t.fontSizeMax = max; t.textWrappingMode = TextWrappingModes.NoWrap; t.overflowMode = TextOverflowModes.Truncate;
        }

        private static GameObject BuildRoot()
        {
            var go = new GameObject("UIRoot", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            SceneManager.MoveGameObjectToScene(go, _scene);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            var safe = Rect("SafeArea", go.transform);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            var stack = safe.gameObject.AddComponent<ScreenStack>();
            var flow = safe.gameObject.AddComponent<UIFlow>();

            string[] names = { "HomeScreen", "WorldsScreen", "GarageScreen", "HudScreen", "ResultScreen", "SettingsScreen", "LegalScreen", "CollectionScreen", "CalendarScreen", "ShopScreen", "RewardPopup", "PauseScreen" };
            var screens = new Object[names.Length];
            for (int i = 0; i < names.Length; i++)
                screens[i] = AssetDatabase.LoadAssetAtPath<GameObject>(ScreensDir + "/" + names[i] + ".prefab").GetComponent<UIScreen>();

            Ref(stack, "root", safe);
            Refs(stack, "screenPrefabs", screens);
            Ref(flow, "stack", stack);
            return go;
        }

        // ======================================================================== BUILDING BLOCKS
        private struct Btn { public Button button; public Image image; public TextMeshProUGUI label; public RectTransform rt; }

        private static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void Stretch(RectTransform rt, float l = 0, float b = 0, float r = 0, float t = 0)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
        }

        private static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        private static GameObject ScreenRoot<T>(string name, ShowStyle style, out RectTransform content) where T : UIScreen
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup));
            SceneManager.MoveGameObjectToScene(go, _scene);
            Stretch((RectTransform)go.transform);
            var screen = go.AddComponent<T>();
            content = Rect("Content", go.transform);
            Stretch(content);

            var so = new SerializedObject(screen);
            so.FindProperty("showStyle").enumValueIndex = (int)style;
            so.FindProperty("content").objectReferenceValue = content;
            so.ApplyModifiedPropertiesWithoutUndo();
            return go;
        }

        /// <summary>Full-screen tinted layer. It overflows the safe area so notch margins are covered too.</summary>
        private static void Dim(Transform root, ColorToken token, float alpha, int siblingIndex)
        {
            var img = Img(root, "Dim", SpriteSlot.None, token, alpha, raycast: true);
            Stretch(img.rectTransform, -400, -400, -400, -400);
            img.transform.SetSiblingIndex(siblingIndex);
        }

        private static Image Img(Transform parent, string name, SpriteSlot slot, ColorToken token, float alpha = 1f, bool raycast = false)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(ThemedImage));
            go.transform.SetParent(parent, false);
            var ti = go.GetComponent<ThemedImage>();
            ti.slot = slot; ti.colorToken = token; ti.alpha = alpha;
            ti.Apply();
            var img = go.GetComponent<Image>();
            img.raycastTarget = raycast;
            if (slot == SpriteSlot.None)
            {
                // ThemedImage's first Apply (defaults) assigned a panel sprite; a "no sprite" layer must be flat.
                img.sprite = null;
                img.type = Image.Type.Simple;
            }
            return img;
        }

        private static TextMeshProUGUI Label(Transform parent, string name, string text, TextStyle style,
            ColorToken? color = null, float? size = null, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI), typeof(ThemedText));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<TextMeshProUGUI>();
            t.text = text;
            t.alignment = align;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.Normal;
            var th = go.GetComponent<ThemedText>();
            th.style = style;
            if (color.HasValue) { th.overrideColor = true; th.colorToken = color.Value; }
            if (size.HasValue) { th.keepSize = true; t.fontSize = size.Value; }
            th.Apply();
            return t;
        }

        // ======================================================================== SERIALIZED FIELDS
        private static void Ref(Object target, string path, Object value)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(path);
            if (p == null) { Debug.LogError("[UIPrefabBuilder] Missing field '" + path + "' on " + target.GetType().Name); return; }
            p.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Refs(Object target, string path, Object[] values)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(path);
            if (p == null) { Debug.LogError("[UIPrefabBuilder] Missing array '" + path + "' on " + target.GetType().Name); return; }
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
