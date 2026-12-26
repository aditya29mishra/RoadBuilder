using System;
using System.Collections.Generic;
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
    /// Adds the motion parts of Docs/ANIMATION_SPEC.md to the existing UI: the UIMotion asset, the screen wipe, the splash card and the extra pictures of
    /// Home, HUD and Result. It opens the prefabs and only adds what is missing, so hand edits survive and running it twice changes nothing.
    /// Position, size and text of a part are written when the part is created, never again.
    /// </summary>
    public static class MotionPrefabBuilder
    {
        private const string Art = "Assets/Art/UI/ClearSky/UI_Sky_";
        private const string MotionPath = "Assets/Resources/UI/UIMotion.asset";
        private const string WipePath = UIPrefabBuilder.ComponentsDir + "/ScreenWipe.prefab";
        private const string CardPath = UIPrefabBuilder.ComponentsDir + "/BootCard.prefab";
        private const string BootScene = "Assets/Scenes/Boot.unity";
        private const int ConfettiPieces = 12;

        private static readonly Vector2 Centre = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 BrushTip = new Vector2(0.03f, 0.03f);      // the bristles in UI_Sky_Brush.png

        [MenuItem("Road Builder/UI/Build Motion Prefabs")]
        public static void BuildAll()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogError("[MotionPrefabBuilder] stop Play mode first"); return; }
            Reapply();
            PlaceBootCard();
            Debug.Log("[MotionPrefabBuilder] motion parts are in the UI prefabs and the Boot scene");
        }

        /// <summary>The prefab half. UIPrefabBuilder calls it after a rebuild, which would otherwise drop the motion parts.</summary>
        public static void Reapply()
        {
            Directory.CreateDirectory(UIPrefabBuilder.ComponentsDir);
            if (AssetDatabase.LoadAssetAtPath<UIMotionSO>(MotionPath) == null)
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<UIMotionSO>(), MotionPath);

            BuildPrefab(WipePath, "ScreenWipe", AddWipe);
            BuildPrefab(CardPath, "BootCard", AddCard);
            Edit(UIPrefabBuilder.RootPath, PlaceWipe);
            Edit(UIPrefabBuilder.ScreensDir + "/HomeScreen.prefab", AddToHome);
            Edit(UIPrefabBuilder.ScreensDir + "/HudScreen.prefab", AddToHud);
            Edit(UIPrefabBuilder.ScreensDir + "/ResultScreen.prefab", AddToResult);
            AssetDatabase.SaveAssets();
        }

        // ======================================================================== WIPE
        private static void AddWipe(GameObject root)
        {
            var group = Need<CanvasGroup>(root); var wipe = Need<ScreenWipe>(root);
            group.blocksRaycasts = false; group.interactable = false;
            if (root.transform.childCount == 0) Stretch((RectTransform)root.transform);

            // Invisible, over the whole screen; it only takes taps while the group blocks.
            var blocker = Picture(root.transform, "Blocker", out bool fresh);
            if (fresh) { Stretch(blocker.rectTransform); blocker.color = Color.clear; }
            blocker.raycastTarget = true;

            var mover = Child(root.transform, "Mover", out _);
            mover.gameObject.SetActive(false);
            string strokePath = StrokePath();
            var stroke = Picture(mover, "Stroke", out _); stroke.sprite = Spr(strokePath); stroke.type = Image.Type.Simple;
            var brush = Picture(mover, "Brush", out fresh);
            if (fresh) { brush.sprite = Spr(Art + "Brush.png"); brush.rectTransform.pivot = BrushTip; brush.rectTransform.sizeDelta = new Vector2(358f, 420f); }

            Set(wipe, "group", group); Set(wipe, "mover", mover); Set(wipe, "stroke", stroke); Set(wipe, "brush", brush.rectTransform);
            var so = new SerializedObject(wipe); so.FindProperty("solid").rectValue = SolidPart(strokePath); so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void PlaceWipe(GameObject root)
        {
            var wipe = root.GetComponentInChildren<ScreenWipe>(true);
            if (wipe == null)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(WipePath), root.transform);
                Stretch((RectTransform)go.transform); go.transform.localScale = Vector3.one;
                wipe = go.GetComponent<ScreenWipe>();
            }
            wipe.transform.SetAsLastSibling();      // above every screen, outside the safe area so notches are covered too
        }

        // ======================================================================== SPLASH
        private static void AddCard(GameObject root)
        {
            var canvas = Need<Canvas>(root); var scaler = Need<CanvasScaler>(root); var group = Need<CanvasGroup>(root); var card = Need<BootCard>(root);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 1000;
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920f, 1080f); scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            group.blocksRaycasts = false; group.interactable = false;

            // The colours are written here and not read from the theme at run time: the theme would pull all UI art into the first frame.
            var sky = Picture(root.transform, "Sky", out bool fresh);
            if (fresh) Stretch(sky.rectTransform);
            sky.color = SkyColour();

            // Parts of an older card go; the scene below replaces them.
            for (int i = root.transform.childCount - 1; i >= 0; i--)
            {
                var old = root.transform.GetChild(i);
                if (old.name != "Sky" && old.name != "Stage") Object.DestroyImmediate(old.gameObject);
            }
            // A 16:9 stage that always covers the screen (concept: Docs/incoming-art/ui-gpt/r2_splash_A.png). Positions follow that picture.
            var frame = Child(root.transform, "Stage", out _);
            frame.anchorMin = frame.anchorMax = frame.pivot = Centre; frame.sizeDelta = new Vector2(1920f, 1080f);
            var back = Layer(frame, "Background", "Splash_Bg", new Vector2(0f, 120f), 1920f);
            back.sizeDelta = new Vector2(2420f, 1361f);      // wide phones (up to 20:9) see more of the hills
            var puffs = new Transform[6];
            for (int i = 0; i < 3; i++) puffs[i] = Layer(frame, "Puff" + i, "Splash_Smoke" + i, Vector2.zero, 330f);
            var dragon = Layer(frame, "Dragon", "Splash_Dragon", new Vector2(-770f, 130f), 1040f);
            var chunks = new Transform[6];
            for (int i = 0; i < 6; i++) chunks[i] = Layer(frame, "Chunk" + i, "Splash_Chunk" + i, Vector2.zero, 210f);
            for (int i = 3; i < 6; i++) puffs[i] = Layer(frame, "Puff" + i, "Splash_Smoke" + (i % 4), Vector2.zero, 300f);
            var car = Layer(frame, "Car", "Splash_Car", new Vector2(130f, -150f), 880f);
            var brush = Layer(frame, "Brush", null, new Vector2(650f, 180f), 0f);
            brush.GetComponent<Image>().sprite = Spr(Art + "Brush.png"); brush.pivot = BrushTip; brush.sizeDelta = new Vector2(358f, 420f);
            var logo = Layer(frame, "Logo", null, new Vector2(-10f, 414f), 0f);
            var name = logo.GetComponent<Image>(); name.sprite = Spr(Art + "Logo.png"); name.preserveAspect = true; logo.sizeDelta = new Vector2(1060f, 230f);
            foreach (var p in puffs) { var g = Need<CanvasGroup>(p.gameObject); g.alpha = 0f; g.blocksRaycasts = false; g.interactable = false; }

            Set(card, "group", group); Set(card, "stage", frame); Set(card, "background", back); Set(card, "dragon", dragon); Set(card, "car", car); Set(card, "brush", brush); Set(card, "logo", logo);
            SetAll(card, "chunks", chunks);
            var so = new SerializedObject(card); var list = Field(so, "puffs"); list.arraySize = puffs.Length;
            for (int i = 0; i < puffs.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = puffs[i].GetComponent<CanvasGroup>();
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // One picture of the splash scene, given by its centre and width on the 1920 x 1080 stage.
        private static RectTransform Layer(Transform stage, string name, string art, Vector2 centre, float width)
        {
            var img = Picture(stage, name, out _); var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = Centre; rt.anchoredPosition = centre;
            if (art == null) return rt;
            img.sprite = ImportSpr("Assets/Art/UI/Splash/" + art + ".png");
            if (img.sprite != null) rt.sizeDelta = new Vector2(width, width * img.sprite.rect.height / img.sprite.rect.width);
            return rt;
        }

        private static void PlaceBootCard()
        {
            var scene = SceneManager.GetSceneByPath(BootScene); bool wasOpen = scene.IsValid() && scene.isLoaded;
            if (!wasOpen) scene = EditorSceneManager.OpenScene(BootScene, OpenSceneMode.Additive);
            try
            {
                bool placed = false, changed = false;
                foreach (var go in scene.GetRootGameObjects())
                {
                    if (go.GetComponent<BootCard>() != null) placed = true;
                    if (go.TryGetComponent<Camera>(out var cam) && cam.backgroundColor != SkyColour())
                    {
                        cam.backgroundColor = SkyColour(); EditorUtility.SetDirty(cam); changed = true;      // the same sky even before the first canvas draws
                    }
                }
                if (!placed) { PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(CardPath), scene); changed = true; }
                if (changed) { EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); }
            }
            finally { if (!wasOpen) EditorSceneManager.CloseScene(scene, true); }
        }

        // ======================================================================== HOME
        private static void AddToHome(GameObject root)
        {
            var home = root.GetComponent<HomeScreen>();
            var play = Face(Button(home, "playButton")); var garage = Face(Button(home, "garageButton")); var worlds = Face(Button(home, "worldsButton"));
            var settings = Face(Button(home, "settingsButton")); var challenge = Face(Button(home, "challengeButton"));
            var calendar = Face(Button(home, "calendarButton")); var shop = Face(Button(home, "shopButton")); var level = Face(Button(home, "levelButton"));
            var coins = Get<TMP_Text>(home, "coinsText").transform.parent;
            var logo = Get<RectTransform>(home, "titlePlate");

            var sparkle = Picture(logo, "Sparkle", out bool fresh);
            if (fresh) { sparkle.sprite = Spr(Art + "Icon_Sparkle.png"); sparkle.preserveAspect = true; sparkle.rectTransform.sizeDelta = new Vector2(104f, 120f); }
            sparkle.gameObject.SetActive(false);

            Set(home, "playFace", play); Set(home, "logoSparkle", sparkle.rectTransform);
            Set(home, "coinIcon", coins.Find("Coin")); Set(home, "gearIcon", settings.Find("Icon"));
            SetAll(home, "popIns", coins, level, settings, calendar, shop, challenge, garage, worlds, play);      // Play lands last
        }

        // ======================================================================== HUD
        private static void AddToHud(GameObject root)
        {
            var hud = root.GetComponent<HudScreen>();
            var toast = Get<TMP_Text>(hud, "toastText");
            var word = Child(toast.transform.parent, "StartWord", out bool fresh);
            if (fresh)
            {
                // Same look as the banner and the toast, in the free middle of the screen; HudScreen gives it their navy outline.
                var text = word.gameObject.AddComponent<TextMeshProUGUI>(); var style = word.gameObject.AddComponent<ThemedText>();
                style.style = TextStyle.Title; style.overrideColor = true; style.colorToken = ColorToken.SkySun; style.keepSize = true; style.Apply();
                text.fontSize = 210f; text.alignment = TextAlignmentOptions.Center; text.textWrappingMode = TextWrappingModes.NoWrap; text.overflowMode = TextOverflowModes.Overflow;
                text.raycastTarget = false; text.text = "GO!";
                word.anchoredPosition = new Vector2(0f, 60f); word.sizeDelta = new Vector2(1200f, 260f);
            }
            word.GetComponent<TMP_Text>().alpha = 0f;

            var pause = Face(Button(hud, "pauseButton")); var boost = Face(Button(hud, "boostButton"));
            Set(hud, "startWord", word.GetComponent<TMP_Text>()); Set(hud, "boostFace", boost.GetComponent<Image>());
            SetAll(hud, "slideIns",
                FirstOf(hud, "hearts").transform.parent, pause, Get<TMP_Text>(hud, "distanceText").transform.parent, Get<TMP_Text>(hud, "coinsText").transform.parent, Get<TMP_Text>(hud, "gemsText").transform.parent,
                Get<RectTransform>(hud, "needle").parent, Get<RectTransform>(hud, "inkBar").parent, Get<RectTransform>(hud, "boostMeter").parent.parent, boost);
        }

        // ======================================================================== RESULT
        private static void AddToResult(GameObject root)
        {
            var result = root.GetComponent<ResultScreen>();
            var panel = Get<TMP_Text>(result, "distanceText").transform.parent;
            Button(result, "retryButton").parent.SetAsLastSibling();        // the panels slide in behind the buttons

            var burst = Child(panel, "Confetti", out bool fresh);
            if (fresh) burst.anchoredPosition = new Vector2(560f, 170f);
            var burstGroup = Need<CanvasGroup>(burst.gameObject); burstGroup.blocksRaycasts = false; burstGroup.interactable = false;
            var confetti = Need<ConfettiBurst>(burst.gameObject);
            ColorToken[] paper = { ColorToken.SkySun, ColorToken.Primary, ColorToken.Ink, ColorToken.ZoneEconomy, ColorToken.ZoneBody, ColorToken.ZoneIce };
            var pieces = new Transform[ConfettiPieces];
            for (int i = 0; i < pieces.Length; i++)
            {
                bool star = i % 2 == 0;
                var piece = Picture(burst, (star ? "Star" : "Paper") + i, out fresh);
                if (fresh && star) { piece.sprite = Spr(Art + "Icon_Sparkle.png"); piece.rectTransform.sizeDelta = new Vector2(62f, 72f); }
                else if (fresh)
                {
                    var tint = piece.gameObject.AddComponent<ThemedImage>(); tint.slot = SpriteSlot.None; tint.colorToken = paper[i / 2]; tint.Apply();
                    piece.rectTransform.sizeDelta = new Vector2(22f, 40f);
                }
                pieces[i] = piece.transform;
            }
            Set(confetti, "group", burstGroup); SetAll(confetti, "pieces", pieces);
            burst.gameObject.SetActive(false);

            bool painted = File.Exists(Art + "Stamp.png");
            var stamp = Picture(panel, "RecordStamp", out fresh);
            if (fresh)
            {
                stamp.preserveAspect = true;
                var rt = stamp.rectTransform; rt.anchoredPosition = new Vector2(560f, 170f); rt.sizeDelta = new Vector2(250f, 250f); rt.localEulerAngles = new Vector3(0f, 0f, -11f);
                var label = Child(rt, "Label", out _);
                var text = label.gameObject.AddComponent<TextMeshProUGUI>(); var style = label.gameObject.AddComponent<ThemedText>();
                style.style = TextStyle.Heading; style.overrideColor = true; style.colorToken = ColorToken.SkyInk; style.keepSize = true; style.Apply();
                text.alignment = TextAlignmentOptions.Center; text.textWrappingMode = TextWrappingModes.NoWrap; text.overflowMode = TextOverflowModes.Overflow;
                text.enableAutoSizing = true; text.fontSizeMin = 20f; text.fontSizeMax = 46f; text.raycastTarget = false; text.text = "NEW\nBEST!";
                label.anchoredPosition = new Vector2(0f, 4f); label.sizeDelta = new Vector2(140f, 110f);      // the cream middle of the wreath
            }
            stamp.sprite = ImportSpr(painted ? Art + "Stamp.png" : Art + "Round_Cream.png");
            stamp.transform.SetAsLastSibling();
            var stampGroup = Need<CanvasGroup>(stamp.gameObject); stampGroup.blocksRaycasts = false; stampGroup.interactable = false;
            stamp.gameObject.SetActive(false);

            var veil = root.transform.Find("Veil");
            if (veil != null) Set(result, "veil", Need<CanvasGroup>(veil.gameObject));
            Set(result, "panel", Need<CanvasGroup>(panel.gameObject));
            Set(result, "recordStamp", stampGroup); Set(result, "confetti", confetti);
        }

        // ======================================================================== BUTTON FACE
        /// <summary>
        /// Splits a button into the button (hit area, never animated by the motion code) and a "Face" child with everything visible, which may be scaled and moved freely.
        /// </summary>
        private static RectTransform Face(RectTransform button)
        {
            var face = Child(button, "Face", out bool fresh);
            if (!fresh) return face;
            Stretch(face);
            var parts = new List<Transform>();
            foreach (Transform t in button) if (t != face) parts.Add(t);
            foreach (var t in parts) t.SetParent(face, false);

            var plate = button.GetComponent<Image>();
            if (plate == null || plate.sprite == null || plate.color.a <= 0f) return face;      // already only a hit area
            var copy = AddPicture(face.gameObject);
            copy.sprite = plate.sprite; copy.type = plate.type; copy.pixelsPerUnitMultiplier = plate.pixelsPerUnitMultiplier; copy.preserveAspect = plate.preserveAspect; copy.color = plate.color;
            if (button.TryGetComponent<ThemedImage>(out var theme))
            {
                var themed = face.gameObject.AddComponent<ThemedImage>();
                themed.slot = theme.slot; themed.colorToken = theme.colorToken; themed.tint = theme.tint; themed.alpha = theme.alpha; themed.Apply();
                theme.slot = SpriteSlot.None; theme.alpha = 0f; theme.Apply();
            }
            var clear = plate.color; clear.a = 0f; plate.color = clear;
            plate.sprite = null; plate.type = Image.Type.Simple;
            return face;
        }

        // ======================================================================== ART
        private static string StrokePath() { return File.Exists(Art + "Stroke.png") ? Art + "Stroke.png" : Art + "Light_Line.png"; }

        private static Sprite Spr(string path) { return path.EndsWith("Stroke.png") ? ImportSpr(path) : AssetDatabase.LoadAssetAtPath<Sprite>(path); }

        /// <summary>Loads a picture as a sprite; one that has just arrived gets the settings of the other Clear Sky art first.</summary>
        private static Sprite ImportSpr(string path)
        {
            if (!(AssetImporter.GetAtPath(path) is TextureImporter)) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            if (AssetImporter.GetAtPath(path) is TextureImporter imp && (imp.textureType != TextureImporterType.Sprite || imp.spriteImportMode != SpriteImportMode.Single || imp.mipmapEnabled || !imp.alphaIsTransparency))
            {
                imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single; imp.mipmapEnabled = false; imp.alphaIsTransparency = true;
                imp.filterMode = FilterMode.Bilinear; imp.wrapMode = TextureWrapMode.Clamp; imp.textureCompression = TextureImporterCompression.CompressedHQ;
                imp.SaveAndReimport();
            }
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) Debug.LogError("[MotionPrefabBuilder] missing art " + path);
            return sprite;
        }

        private static Color SkyColour() { return UIThemeManager.Current.GetColor(ColorToken.SkyVeil); }
        private static Color Faint() { var c = UIThemeManager.Current.GetColor(ColorToken.Tint); c.a = 0.22f; return c; }

        /// <summary>The biggest gap-free rectangle around the middle of a picture, in shares of its size (y up): what is sure to hide the screen.</summary>
        private static Rect SolidPart(string path)
        {
            const byte Opaque = 235;
            var fallback = new Rect(0.1f, 0.2f, 0.8f, 0.6f);
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                if (!tex.LoadImage(File.ReadAllBytes(path))) return fallback;
                int w = tex.width, h = tex.height, mid = w / 2; var px = tex.GetPixels32();
                int[] left = new int[h], right = new int[h];
                for (int y = 0; y < h; y++)
                {
                    int row = y * w, l = mid, r = mid;
                    if (px[row + mid].a < Opaque) { left[y] = w; right[y] = -1; continue; }
                    while (l > 0 && px[row + l - 1].a >= Opaque) l--;
                    while (r < w - 1 && px[row + r + 1].a >= Opaque) r++;
                    left[y] = l; right[y] = r;
                }
                long best = 0; var solid = fallback; int cy = h / 2, lowL = 0, lowR = w - 1;
                for (int y0 = cy; y0 >= 0; y0--)
                {
                    lowL = Mathf.Max(lowL, left[y0]); lowR = Mathf.Min(lowR, right[y0]);
                    if (lowR <= lowL) break;
                    int l = lowL, r = lowR;
                    for (int y1 = cy; y1 < h; y1++)
                    {
                        l = Mathf.Max(l, left[y1]); r = Mathf.Min(r, right[y1]);
                        if (r <= l) break;
                        long area = (long)(r - l + 1) * (y1 - y0 + 1);
                        if (area <= best) continue;
                        best = area; solid = Rect.MinMaxRect((float)l / w, (float)y0 / h, (r + 1f) / w, (y1 + 1f) / h);
                    }
                }
                if (best < (long)w * h / 5) { Debug.LogWarning("[MotionPrefabBuilder] " + path + " has hardly any solid middle: check that the wipe covers the screen"); return fallback; }
                return solid;
            }
            finally { Object.DestroyImmediate(tex); }
        }

        // ======================================================================== BUILDING BLOCKS
        /// <summary>Opens a prefab, or creates it first, and lets the action add what is missing.</summary>
        private static void BuildPrefab(string path, string name, Action<GameObject> add)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
            {
                var go = new GameObject(name, typeof(RectTransform));
                try { PrefabUtility.SaveAsPrefabAsset(go, path); }
                finally { Object.DestroyImmediate(go); }
            }
            Edit(path, add);
        }

        private static void Edit(string path, Action<GameObject> change)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try { change(root); PrefabUtility.SaveAsPrefabAsset(root, path); }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        private static T Need<T>(GameObject go) where T : Component { return go.TryGetComponent<T>(out var c) ? c : go.AddComponent<T>(); }

        private static RectTransform Child(Transform parent, string name, out bool created)
        {
            var found = parent.Find(name); created = found == null;
            if (!created) return (RectTransform)found;
            var rt = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = Centre; rt.anchoredPosition = Vector2.zero; rt.sizeDelta = Vector2.zero;
            return rt;
        }

        private static Image Picture(Transform parent, string name, out bool created)
        {
            var rt = Child(parent, name, out created);
            return created ? AddPicture(rt.gameObject) : rt.GetComponent<Image>();
        }

        private static Image AddPicture(GameObject go)
        {
            var img = go.AddComponent<Image>(); img.raycastTarget = false;
            go.GetComponent<CanvasRenderer>().cullTransparentMesh = true;
            return img;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.pivot = Centre; rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        /// <summary>A strip between two shares of the screen width, at a height measured from the middle.</summary>
        private static void Band(RectTransform rt, float from, float to, float y, float height)
        {
            rt.anchorMin = new Vector2(from, 0.5f); rt.anchorMax = new Vector2(to, 0.5f); rt.pivot = Centre;
            rt.anchoredPosition = new Vector2(0f, y); rt.sizeDelta = new Vector2(0f, height);
        }

        // ======================================================================== SERIALIZED FIELDS
        private static SerializedProperty Field(SerializedObject so, string field)
        {
            return so.FindProperty(field) ?? throw new InvalidOperationException(so.targetObject.GetType().Name + " has no field '" + field + "'");
        }

        private static T Get<T>(Component owner, string field) where T : Object
        {
            var value = Field(new SerializedObject(owner), field).objectReferenceValue as T;
            if (value == null) throw new InvalidOperationException(owner.name + "." + field + " is not wired: build the screen prefabs first");
            return value;
        }

        private static RectTransform Button(Component owner, string field) { return (RectTransform)Get<Button>(owner, field).transform; }

        private static Component FirstOf(Component owner, string field) { return (Component)Field(new SerializedObject(owner), field).GetArrayElementAtIndex(0).objectReferenceValue; }

        private static void Set(Component owner, string field, Object value)
        {
            if (value == null) Debug.LogWarning("[MotionPrefabBuilder] nothing to wire to " + owner.name + "." + field);
            var so = new SerializedObject(owner);
            Field(so, field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetAll(Component owner, string field, params Transform[] values)
        {
            var so = new SerializedObject(owner); var list = Field(so, field);
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
