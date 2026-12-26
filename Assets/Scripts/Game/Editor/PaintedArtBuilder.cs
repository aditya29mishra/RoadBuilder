using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace RoadBuilderGame.Editor
{
    /// <summary>
    /// Imports Assets/Art/Smooth/Painted (sizes, pivots, compression) and points the data assets at it: pickups, bosses, Road-Eater, projectiles.
    /// The pictures are cut by tools/art/hazards_gpt/cut_sheets.py; the pivots and anchors below were measured on them. Safe to run again.
    /// </summary>
    public static class PaintedArtBuilder
    {
        public const string Root = "Assets/Art/Smooth/Painted/";
        private const string Hazards = "Assets/Resources/Stage/Hazards/";

        [MenuItem("Road Builder/Art/Build Painted Art")]
        public static void Build()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Root.TrimEnd('/') }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid), n = Path.GetFileNameWithoutExtension(path);
                if (path.Contains("/RoB0/")) Import(path, 100f, Px(235, 225, 404, 394));
                else if (path.Contains("/Alien/")) Import(path, 110f, Px(235, 215, 456, 386));
                else if (n == "eater_upper_head") Import(path, 104f, Px(452, 268, 512, 343));       // on the jaw hinge
                else if (n == "eater_lower_jaw") Import(path, 104f, Px(437, 33, 470, 201));         // on the jaw hinge
                else if (n == "eater_body_segment") Import(path, 90f, new Vector2(0.5f, 0.5f));
                else if (n == "eater_tail") Import(path, 104f, new Vector2(0.36f, 0.5f));
                else Import(path, Mathf.Max(1f, AssetDatabase.LoadAssetAtPath<Texture2D>(path).width), new Vector2(0.5f, 0.5f));   // one unit across
            }

            var slice = AssetDatabase.LoadAssetAtPath<SmoothSliceArt>("Assets/Resources/Smooth/SmoothSliceArt.asset");
            slice.coin = Spr("Pickups/Coin"); slice.heart = Spr("Pickups/Heart"); slice.ink = Spr("Pickups/InkCanister"); slice.ring = Spr("Pickups/Pickup_Ring"); slice.ringOverload = Spr("Pickups/Pickup_Ring_Overload");
            slice.gem = Spr("Pickups/Pickup_Gem"); slice.magnet = Spr("Pickups/Pickup_Magnet"); slice.shield = Spr("Pickups/Pickup_Shield"); slice.doublePoints = Spr("Pickups/Pickup_Double");
            slice.slowMo = Spr("Pickups/Pickup_SlowMo"); slice.ghost = Spr("Pickups/Pickup_Ghost"); slice.star = Spr("Pickups/Star"); slice.starWhite = Spr("Pickups/Star_White");
            EditorUtility.SetDirty(slice);

            var art = AssetDatabase.LoadAssetAtPath<HazardArtSet>(Hazards + "HazardArt.asset");
            art.robot = Look("RoB0/rob0_", new Vector2(235, 225), 100f, new Vector2(12, 270), new Vector2(52, 260), new Vector2(180, 390), new Vector2(262, 392), new Vector2(235, 215), new Vector2(300, 285), 2.2f);
            art.alien = Look("Alien/alien_", new Vector2(235, 215), 110f, new Vector2(24, 243), new Vector2(50, 250), new Vector2(157, 376), new Vector2(333, 376), new Vector2(240, 200), new Vector2(420, 250), 1.95f);
            art.rob0Rock = Spr("Projectiles/rob0_rock"); art.rob0Bolt = Spr("Projectiles/rob0_bolt"); art.rob0Bubble = Spr("Projectiles/rob0_bubble");
            art.eaterUpperHead = Spr("RoadEater/eater_upper_head"); art.eaterLowerJaw = Spr("RoadEater/eater_lower_jaw"); art.eaterBodySegment = Spr("RoadEater/eater_body_segment"); art.eaterTail = Spr("RoadEater/eater_tail");
            EditorUtility.SetDirty(art);

            int shots = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:ProjectileDefinitionSO", new[] { Hazards + "World" }))
            {
                var p = AssetDatabase.LoadAssetAtPath<ProjectileDefinitionSO>(AssetDatabase.GUIDToAssetPath(guid));
                if (p == null || !WorldSprite.TryGetValue(p.worldId, out var file)) continue;
                p.sprite = Spr("Projectiles/" + file); EditorUtility.SetDirty(p); shots++;
            }
            Skin("Skin-country-PRJ-BOMB", "prj_bomb"); Skin("Skin-country-PRJ-SAW", "prj_saw"); Skin("Skin-country-PRJ-BOLT", "rob0_bolt");
            AssetDatabase.SaveAssets();
            Debug.Log("[PaintedArt] wired: 13 pickups, 2 bosses, the Road-Eater, " + shots + " world projectiles");
        }

        private static readonly Dictionary<string, string> WorldSprite = new Dictionary<string, string> {
            { "hills", "prj_boulder" }, { "desert", "prj_sandspike" }, { "snow", "prj_iceshard" }, { "moon", "prj_gravityorb" }, { "mars", "prj_meteorcore" }, { "volcano", "prj_lavabomb" }, { "underwater", "prj_bubble" }, { "candy", "prj_gumdrop" },
            { "cave", "prj_crystal" }, { "synthwave", "prj_neonbolt" }, { "haunted", "prj_shadoworb" }, { "forest", "prj_thornball" }, { "city", "prj_drone" }, { "cloud", "prj_stormpearl" }, { "toxic", "prj_acidglob" } };

        private static void Skin(string asset, string file)
        {
            var s = AssetDatabase.LoadAssetAtPath<ProjectileSkinSO>(Hazards + asset + ".asset"); if (s == null) { Debug.LogError("[PaintedArt] missing " + asset); return; }
            s.sprite = Spr("Projectiles/" + file); EditorUtility.SetDirty(s);
        }

        private static BossLook Look(string prefix, Vector2 pivot, float ppu, Vector2 muzzle, Vector2 firing, Vector2 jetL, Vector2 jetR, Vector2 centre, Vector2 spark, float top)
        {
            Vector2 M(Vector2 p) => new Vector2((p.x - pivot.x) / ppu, (pivot.y - p.y) / ppu);
            return new BossLook { idle = Spr(prefix + "idle"), eyeOpen = Spr(prefix + "eye_open"), eyeAngry = Spr(prefix + "eye_angry"), hurt = Spr(prefix + "hurt"), firing = Spr(prefix + "firing"), damaged = Spr(prefix + "damaged"),
                muzzle = M(muzzle), firingMuzzle = M(firing), jetL = M(jetL), jetR = M(jetR), shieldCentre = M(centre), spark = M(spark), top = top };
        }

        public static Sprite Spr(string name)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(Root + name + ".png");
            if (s == null) Debug.LogError("[PaintedArt] missing sprite " + name);
            return s;
        }

        /// <summary>Picture pixel (from the top left) to a normalised pivot.</summary>
        private static Vector2 Px(float x, float y, float w, float h) => new Vector2(x / w, 1f - y / h);

        private static void Import(string path, float ppu, Vector2 pivot)
        {
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            var ts = new TextureImporterSettings(); imp.ReadTextureSettings(ts);
            ts.textureType = TextureImporterType.Sprite; ts.spriteMode = (int)SpriteImportMode.Single; ts.spritePixelsPerUnit = ppu; ts.spriteAlignment = (int)SpriteAlignment.Custom; ts.spritePivot = pivot;
            ts.filterMode = FilterMode.Bilinear; ts.mipmapEnabled = false; ts.alphaIsTransparency = true; ts.wrapMode = TextureWrapMode.Clamp;
            imp.SetTextureSettings(ts); imp.maxTextureSize = 512;
            int phone = path.Contains("/Projectiles/") || (path.Contains("/Pickups/") && !path.Contains("Ring")) ? 128 : 512;      // about the size on a phone screen, so no mipmaps are needed (a picture with mipmaps that is not a power of two is never compressed)
            var a = imp.GetPlatformTextureSettings("Android"); a.overridden = true; a.maxTextureSize = phone; a.format = TextureImporterFormat.ASTC_5x5; imp.SetPlatformTextureSettings(a);
            imp.SaveAndReimport();
        }
    }
}
