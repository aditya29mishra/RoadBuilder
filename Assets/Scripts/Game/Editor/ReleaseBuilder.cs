using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RoadBuilderGame.Editor
{
    /// <summary>
    /// One place for every Android build, so a build never depends on what somebody last clicked in the Player settings.
    /// Test APK: install on a phone, release code, debug key. Store AAB: what Google Play takes; needs the owner's own upload key set in Player Settings > Publishing.
    /// The package id is not touched here: it can never change after the first upload, so it is the owner's decision.
    /// </summary>
    public static class ReleaseBuilder
    {
        private const string OutDir = "Builds/Android";
        private const int TargetApi = 36;                 // Google Play's minimum for new apps since 31 August 2026

        [MenuItem("Road Builder/Build/Test APK (install on a phone)")] public static void TestApk() => Build(false, false);
        [MenuItem("Road Builder/Build/Test APK with cheat panel")] public static void CheatApk() => Build(false, true);
        [MenuItem("Road Builder/Build/Store AAB (Google Play)")]
        public static void StoreAab()
        {
            if (!PlayerSettings.Android.useCustomKeystore || string.IsNullOrEmpty(PlayerSettings.Android.keyaliasName))
                Debug.LogWarning("[Build] No upload key is set (Player Settings > Publishing). The AAB is good for measuring size, but Google Play will refuse it.");
            Build(true, false);
        }

        [MenuItem("Road Builder/Build/Apply Release Settings")]
        public static void ApplySettings()
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)TargetApi;
            PlayerSettings.stripEngineCode = true;
            PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.Android, Il2CppCodeGeneration.OptimizeSize);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Low);
            ApplyIcon();
            ApplyStartPicture();
            AssetDatabase.SaveAssets();
        }

        /// <summary>What the phone shows while the engine loads: the landscape of the splash scene, so the scene starts in a picture that is already there and not after a dark screen.</summary>
        private static void ApplyStartPicture()
        {
            const string path = "Assets/Art/UI/Splash/Splash_Bg.png";
            var picture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (picture == null) { Debug.LogWarning("[Build] no start picture at " + path); return; }
            PlayerSettings.SplashScreen.backgroundColor = new Color(0.36f, 0.67f, 0.93f);
            PlayerSettings.Android.splashScreenScale = AndroidSplashScreenScale.ScaleToFill;
            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            settings.FindProperty("androidSplashScreen").objectReferenceValue = picture;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>The launcher icon of tools/ui/app_icon.py: adaptive layers for new phones, square and round pictures for old ones.</summary>
        private static void ApplyIcon()
        {
            const string dir = "Assets/Art/Icon/icon_";
            Texture2D Tex(string n)
            {
                string path = dir + n + ".png";
                if (AssetImporter.GetAtPath(path) is TextureImporter imp && (imp.mipmapEnabled || imp.npotScale != TextureImporterNPOTScale.None || imp.textureCompression != TextureImporterCompression.Uncompressed))
                { imp.textureType = TextureImporterType.Default; imp.mipmapEnabled = false; imp.npotScale = TextureImporterNPOTScale.None; imp.alphaIsTransparency = true; imp.textureCompression = TextureImporterCompression.Uncompressed; imp.SaveAndReimport(); }
                return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            }
            Texture2D back = Tex("background"), front = Tex("foreground"), full = Tex("full"), round = Tex("round");
            if (back == null || front == null || full == null || round == null) { Debug.LogError("[ReleaseBuilder] app icon pictures are missing: run tools/ui/app_icon.py"); return; }
            foreach (var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android))
            {
                var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind); string name = kind.ToString();
                foreach (var icon in icons) if (icon.maxLayerCount >= 2) icon.SetTextures(back, front); else icon.SetTexture(name.Contains("Round") ? round : full);
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
            }
        }

        /// <summary>
        /// Every picture in Assets gets a compressed Android format. Unity silently ships a picture uncompressed (8 times the size) when it has mipmaps and its size is not
        /// a power of two, or when no Android format is set; both happen easily when art is added, so each build checks. Pictures read by code are left alone.
        /// </summary>
        [MenuItem("Road Builder/Build/Compress Art For Android")]
        public static void CompressArt()
        {
            int changed = 0;
            try
            {
                AssetDatabase.StartAssetEditing();
                foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art", "Assets/Resources" }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid); if (path.StartsWith("Assets/Art/Icon/")) continue;      // the build makes its own small copies
                    if (!(AssetImporter.GetAtPath(path) is TextureImporter imp) || imp.isReadable) continue;
                    imp.GetSourceTextureWidthAndHeight(out int w, out int h);
                    var android = imp.GetPlatformTextureSettings("Android"); bool dirty = false;
                    if (!android.overridden || !android.format.ToString().StartsWith("ASTC"))
                    {
                        bool crisp = imp.filterMode == FilterMode.Point || path.StartsWith("Assets/Art/UI/");
                        android.overridden = true; android.maxTextureSize = Mathf.Min(imp.maxTextureSize, 2048);
                        android.format = crisp ? TextureImporterFormat.ASTC_4x4 : TextureImporterFormat.ASTC_5x5; dirty = true;
                    }
                    if (path.StartsWith(SmoothArt.Vehicles5Folder) && android.maxTextureSize < 2048) { android.maxTextureSize = 2048; dirty = true; }      // never scale vehicle parts: wheels are placed from the picture's own size
                    bool soft = path.Contains("/Backgrounds/Painted/") && (path.EndsWith("_sky.png") || path.EndsWith("_far.png") || path.EndsWith("_mid.png"));      // distant, painted soft: 8x8 is enough and saves a third of the app
                    if (soft && android.format != TextureImporterFormat.ASTC_8x8) { android.format = TextureImporterFormat.ASTC_8x8; dirty = true; }
                    if (imp.mipmapEnabled && !(Mathf.IsPowerOfTwo(w) && Mathf.IsPowerOfTwo(h))) { imp.mipmapEnabled = false; dirty = true; }
                    if (!dirty) continue;
                    imp.SetPlatformTextureSettings(android); imp.SaveAndReimport(); changed++;
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            if (changed > 0) Debug.Log("[Build] compressed " + changed + " pictures for Android");
        }

        private static void Build(bool aab, bool cheats)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogError("[Build] stop Play mode first"); return; }
            ApplySettings(); CompressArt();
            Directory.CreateDirectory(OutDir);
            EditorUserBuildSettings.buildAppBundle = aab;
            var scenes = System.Array.ConvertAll(System.Array.FindAll(EditorBuildSettings.scenes, s => s.enabled), s => s.path);
            string file = OutDir + "/RoadBuilderRacer-" + PlayerSettings.bundleVersion + "-" + PlayerSettings.Android.bundleVersionCode + (cheats ? "-cheats" : "") + (aab ? ".aab" : ".apk");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes, locationPathName = file, target = BuildTarget.Android, targetGroup = BuildTargetGroup.Android,
                extraScriptingDefines = aab ? new string[0] : new[] { "TEST_BUILD" },      // test builds ask for the published settings at every start (LiveConfig)
                options = BuildOptions.CompressWithLz4HC | (cheats ? BuildOptions.Development : BuildOptions.None)
            });
            var s = report.summary;
            string line = "[Build] " + s.result + ": " + file + (File.Exists(file) ? ", " + (new FileInfo(file).Length / 1048576f).ToString("0.0") + " MB" : "") + ", " + s.totalErrors + " errors, " + s.totalTime.TotalMinutes.ToString("0.0") + " min";
            File.WriteAllText(OutDir + "/last-build.txt", line + "\n");
            if (s.result == BuildResult.Succeeded) Debug.Log(line); else Debug.LogError(line);
        }
    }
}
