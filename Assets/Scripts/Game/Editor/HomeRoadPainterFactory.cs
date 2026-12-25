using UnityEditor;
using UnityEngine;

namespace RoadBuilderGame.Editor
{
    /// <summary>Builds the Home brush prefab (world art) from the Clear Sky sprites. Safe to re-run.</summary>
    public static class HomeRoadPainterFactory
    {
        private const string Art = "Assets/Art/UI/ClearSky/";
        private const string PrefabPath = "Assets/Resources/" + HomeRoadPainter.ResourcePath + ".prefab";
        private const string LineMat = "Assets/Art/UI/ClearSky/HomeLightLine.mat";
        private const int Order = 40;                       // above the road and the car, below nothing: UI is a separate canvas

        [MenuItem("Road Builder/UI/Build Home Brush")]
        public static void Build()
        {
            var brushSprite = World("UI_Sky_Brush", 320f, new Vector2(0.03f, 0.03f));
            var glowSprite = World("UI_Sky_Glow", 100f, new Vector2(0.5f, 0.5f));
            var sparkSprite = World("UI_Sky_Icon_Sparkle", 400f, new Vector2(0.5f, 0.5f));
            var lineSprite = World("UI_Sky_Light_Line", 100f, new Vector2(0.5f, 0.5f));

            var mat = AssetDatabase.LoadAssetAtPath<Material>(LineMat);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Sprites/Default"));
                AssetDatabase.CreateAsset(mat, LineMat);
            }
            mat.mainTexture = lineSprite.texture;
            EditorUtility.SetDirty(mat);

            var root = new GameObject("HomeRoadPainter");
            var painter = root.AddComponent<HomeRoadPainter>();
            var line = new GameObject("LightLine").AddComponent<LineRenderer>();
            line.transform.SetParent(root.transform, false);
            line.sharedMaterial = mat;
            line.useWorldSpace = true; line.textureMode = LineTextureMode.Stretch; line.numCapVertices = 4; line.alignment = LineAlignment.TransformZ;
            line.widthCurve = new AnimationCurve(new Keyframe(0f, 0.04f), new Keyframe(0.35f, 0.20f), new Keyframe(1f, 0.26f));
            var g = new Gradient();
            var gold = new Color(1f, 0.80f, 0.28f); var pale = new Color(1f, 0.95f, 0.70f);
            g.SetKeys(new[] { new GradientColorKey(gold, 0f), new GradientColorKey(pale, 0.7f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.3f), new GradientAlphaKey(1f, 1f) });
            line.colorGradient = g;
            line.sortingOrder = Order;

            var glow = Sr(root.transform, "Glow", glowSprite, Order + 1); glow.color = new Color(1f, 0.90f, 0.50f, 0.9f);
            var brush = Sr(root.transform, "Brush", brushSprite, Order + 2);
            var sparks = new Object[5];
            for (int i = 0; i < sparks.Length; i++) sparks[i] = Sr(root.transform, "Sparkle" + i, sparkSprite, Order + 3);

            var so = new SerializedObject(painter);
            so.FindProperty("brush").objectReferenceValue = brush.transform;
            so.FindProperty("glow").objectReferenceValue = glow.transform;
            so.FindProperty("line").objectReferenceValue = line;
            var arr = so.FindProperty("sparkles"); arr.arraySize = sparks.Length;
            for (int i = 0; i < sparks.Length; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = sparks[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            Debug.Log("[HomeRoadPainterFactory] " + PrefabPath);
        }

        private static SpriteRenderer Sr(Transform parent, string name, Sprite s, int order)
        {
            var r = new GameObject(name).AddComponent<SpriteRenderer>();
            r.transform.SetParent(parent, false);
            r.sprite = s; r.sortingOrder = order;
            return r;
        }

        private static Sprite World(string name, float ppu, Vector2 pivot)
        {
            string path = Art + name + ".png";
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single; imp.spritePixelsPerUnit = ppu;
            imp.mipmapEnabled = false; imp.isReadable = false; imp.alphaIsTransparency = true; imp.filterMode = FilterMode.Bilinear;
            imp.wrapMode = TextureWrapMode.Clamp;
            var ts = new TextureImporterSettings(); imp.ReadTextureSettings(ts);
            ts.spriteAlignment = (int)SpriteAlignment.Custom; ts.spritePivot = pivot;
            imp.SetTextureSettings(ts);
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
