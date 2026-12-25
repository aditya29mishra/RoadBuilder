using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace RoadBuilderGame.Editor
{
    /// <summary>
    /// Links the painted worlds (Assets/Art/Smooth/Backgrounds/Painted/{id}/, exported by tools/art/backgrounds_gpt/export_unity.py)
    /// to the BackgroundSkin the game already loads for that world, and sets their import values. A world without a painted
    /// folder keeps its earlier art. Runs again at the end of the other smooth skin factories, so they never undo it.
    /// Menu: Road Builder > Smooth > Link Painted World Skins. Safe to re-run.
    /// </summary>
    public static class PaintedWorldFactory
    {
        public const string Root = "Assets/Art/Smooth/Backgrounds/Painted/";
        private const string BgDir = "Assets/Resources/Backgrounds/";

        // Pixels per view height in the export, and how much of the view a 256 px disc canvas covers.
        private const float ViewPx = 720f, SunShare = 0.39f, MoonShare = 0.195f;

        /// <summary>The three theme worlds have their own skin files; every other world uses world_{id}_smooth.</summary>
        public static string SkinPath(string id)
        {
            switch (id)
            {
                case "desert": return BgDir + "desert_smooth.asset";
                case "night-city": return BgDir + "nightcity_smooth.asset";
                case "rolling-hills": return BgDir + "countryside_smooth.asset";
                default: return BgDir + "world_" + id + "_smooth.asset";
            }
        }

        [MenuItem("Road Builder/Smooth/Link Painted World Skins")]
        public static void Link()
        {
            if (!AssetDatabase.IsValidFolder(Root.TrimEnd('/'))) return;
            int n = 0;
            foreach (var dir in Directory.GetDirectories(Root))
            {
                string id = Path.GetFileName(dir), p = Root + id + "/bg_" + id + "_";
                var skin = AssetDatabase.LoadAssetAtPath<BackgroundSkin>(SkinPath(id));
                if (skin == null) { Debug.LogError("[PaintedWorldFactory] no skin for " + id + " at " + SkinPath(id)); continue; }
                foreach (var file in Directory.GetFiles(dir, "bg_*.png")) Import(Root + id + "/" + Path.GetFileName(file));

                Sprite S(string part) { return AssetDatabase.LoadAssetAtPath<Sprite>(p + part + ".png"); }
                Sprite sky = S("sky"), far = S("far"), mid = S("mid"), near = S("near");
                if (sky == null || far == null || mid == null || near == null) { Debug.LogError("[PaintedWorldFactory] missing layer for " + id); continue; }
                skin.sky = sky; skin.far = far; skin.mid = mid; skin.near = near;
                skin.sun = S("sun_256") ?? S("moon_256");
                var clouds = new List<Sprite>();
                foreach (var c in new[] { "cloud_a", "cloud_b", "cloud_c", "cloud_d" }) { var s = S(c); if (s != null) clouds.Add(s); }
                skin.clouds = clouds.ToArray();
                skin.overlay = null;                        // stars are part of a painted sky
                skin.nearAlternates = new Sprite[0];
                skin.groundFill = BottomColour(p + "near.png");
                string gp = GroundDir + "ground_" + id + "_" + near.texture.width + "x256.png", vp = GroundDir + "verge_" + id + "_1024x64.png";
                if (File.Exists(gp) && File.Exists(vp))
                {
                    Import(gp); skin.ground = AssetDatabase.LoadAssetAtPath<Sprite>(gp); skin.verge = ImportVerge(vp);
                    skin.light = Light(gp); skin.scroll[3] = 1f; skin.groundFill = BottomColour(gp);
                    LinkPillars(skin, id);
                }
                EditorUtility.SetDirty(skin); n++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[PaintedWorldFactory] linked " + n + " painted worlds");
        }

        private const string GroundDir = "Assets/Art/Smooth/Backgrounds/Ground/";      // tools/art/roads_painted/make_ground.py

        private const string PillarDir = "Assets/Art/Smooth/Backgrounds/Pillars/";    // tools/art/roads_painted/world_pillars.py
        [System.Serializable] private class PillarFile { public PillarSet[] worlds; }
        [System.Serializable] private class PillarSet { public string id; public PillarArt slim, tower; }

        // The pillars belong to the world: every road that leaves the ground here stands on them.
        private static void LinkPillars(BackgroundSkin skin, string id)
        {
            var set = System.Array.Find(JsonUtility.FromJson<PillarFile>(File.ReadAllText(PillarDir + "pillars.json")).worlds, x => x.id == id);
            skin.pillars = set != null ? ImportVerge(PillarDir + "pillars_" + id + ".png") : null;
            if (skin.pillars == null) { Debug.LogError("[PaintedWorldFactory] no pillars for " + id); return; }
            skin.slim = set.slim; skin.tower = set.tower;
        }

        private static Texture2D ImportVerge(string path)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter; if (imp == null) return null;
            if (imp.wrapModeU != TextureWrapMode.Repeat || imp.wrapModeV != TextureWrapMode.Clamp) { imp.wrapModeU = TextureWrapMode.Repeat; imp.wrapModeV = TextureWrapMode.Clamp; imp.SaveAndReimport(); }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        // A quarter of the ground's colour cast at full brightness: enough for a pillar to belong to the world, too little to change its material.
        private static Color Light(string path)
        {
            var tmp = new Texture2D(2, 2, TextureFormat.RGBA32, false); tmp.LoadImage(File.ReadAllBytes(path));
            Color sum = Color.black; int n = 0; for (int x = 0; x < tmp.width; x += 16) for (int y = tmp.height / 3; y < tmp.height - 30; y += 8) { sum += tmp.GetPixel(x, y); n++; }
            Object.DestroyImmediate(tmp); sum /= Mathf.Max(1, n); float m = Mathf.Max(sum.r, sum.g, sum.b, 0.01f);
            var c = Color.Lerp(Color.white, new Color(sum.r / m, sum.g / m, sum.b / m), 0.22f); c *= Mathf.Lerp(0.82f, 1f, Mathf.Clamp01(m * 1.6f)); c.a = 1f; return c;
        }

        private static void Import(string path)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
            imp.GetSourceTextureWidthAndHeight(out int w, out int h);
            float ppu = ViewPx / SmoothArt.BackgroundHeightUnits;
            if (path.EndsWith("_sun_256.png")) ppu = w / (SunShare * SmoothArt.BackgroundHeightUnits);
            else if (path.EndsWith("_moon_256.png")) ppu = w / (MoonShare * SmoothArt.BackgroundHeightUnits);
            var ts = new TextureImporterSettings(); imp.ReadTextureSettings(ts);
            bool gradient = w <= 4;                         // a 4 px wide sky strip: block compression would band it
            var compression = gradient || SmoothArtImporter.IsSoftHalo(path) ? TextureImporterCompression.Uncompressed : TextureImporterCompression.Compressed;
            var android = imp.GetPlatformTextureSettings("Android");
            var format = gradient ? TextureImporterFormat.RGBA32 : android.format;
            if (Mathf.Approximately(imp.spritePixelsPerUnit, ppu) && ts.spriteMeshType == SpriteMeshType.FullRect && imp.textureCompression == compression && android.format == format) return;
            ts.spriteMeshType = SpriteMeshType.FullRect;    // layers are drawn tiled
            ts.spritePixelsPerUnit = ppu;
            imp.SetTextureSettings(ts);
            imp.textureCompression = compression;
            android.format = format;
            imp.SetPlatformTextureSettings(android);
            imp.SaveAndReimport();
        }

        // The export ends every near layer in one flat colour; the game continues it below the art.
        private static Color BottomColour(string path)
        {
            var tmp = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tmp.LoadImage(File.ReadAllBytes(path));
            var c = tmp.GetPixel(0, 0); c.a = 1f;
            Object.DestroyImmediate(tmp);
            return c;
        }
    }
}
