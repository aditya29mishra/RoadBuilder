using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace RoadBuilderGame.UI.Editor
{
    /// <summary>
    /// Lets tools/bot/play.sh start the TouchBot without any Editor clicks: watches Temp/bot/request.json, plays, stops, and writes Temp/bot/result.txt.
    /// The player's save file is copied before the run and put back afterwards. Never interrupts a game that is already playing.
    /// </summary>
    [InitializeOnLoad]
    public static class TouchBotRunner
    {
        private const string Dir = "Temp/bot/", Request = Dir + "request.json", Result = Dir + "result.txt", PlanKey = "TouchBot.Plan", SceneKey = "TouchBot.OldStart";
        private const string BootScene = "Assets/Scenes/Boot.unity";
        private static double _next; private static bool _started; private static double _deadline;

        private static string Save => Path.Combine(Application.persistentDataPath, "save.json");
        private static string Kept(string f) => Dir + Path.GetFileName(f) + ".before";

        static TouchBotRunner()
        {
            EditorApplication.update += Update;
            EditorApplication.playModeStateChanged += OnMode;
        }

        private static void Update()
        {
            if (EditorApplication.timeSinceStartup < _next) return;
            _next = EditorApplication.timeSinceStartup + 0.25;
            string plan = SessionState.GetString(PlanKey, "");
            if (plan.Length > 0)
            {
                if (!EditorApplication.isPlaying) return;
                if (!_started)
                {
                    _started = true; var p = JsonUtility.FromJson<TouchBot.Plan>(plan);
                    _deadline = EditorApplication.timeSinceStartup + 45 + p.vehicle.Split(',').Length * p.runs * (p.seconds + 20);
                    TouchBot.Play(p);
                }
                else if (TouchBot.Done || EditorApplication.timeSinceStartup > _deadline)
                {
                    File.WriteAllText(Dir + "summary.txt", TouchBot.Done ? TouchBot.Summary : "FAILED: the bot did not finish in time\n");
                    _next = EditorApplication.timeSinceStartup + 5; EditorApplication.isPlaying = false;
                }
                return;
            }
            if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            string json = File.ReadAllText(Request); File.Delete(Request);
            if (EditorApplication.isPlayingOrWillChangePlaymode) { File.WriteAllText(Result, "BUSY: the game is already playing in the Editor\n"); return; }
            if (EditorUtility.scriptCompilationFailed) { File.WriteAllText(Result, "FAILED: the scripts do not compile\n"); return; }
            foreach (var f in new[] { Save, Save + ".bak" }) if (File.Exists(f)) File.Copy(f, Kept(f), true); else if (File.Exists(Kept(f))) File.Delete(Kept(f));
            File.WriteAllText(Dir + "summary.txt", "FAILED: play mode ended before the bot finished\n");
            SessionState.SetString(PlanKey, json); _started = false;
            SessionState.SetString(SceneKey, AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootScene);
            EditorApplication.isPlaying = true;
        }

        private static void OnMode(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.EnteredPlayMode) _next = 0;      // the bot starts with the first frames, so it can film the splash
            if (change != PlayModeStateChange.EnteredEditMode || SessionState.GetString(PlanKey, "").Length == 0) return;
            SessionState.EraseString(PlanKey);
            string old = SessionState.GetString(SceneKey, "");
            EditorSceneManager.playModeStartScene = old.Length > 0 ? AssetDatabase.LoadAssetAtPath<SceneAsset>(old) : null;
            foreach (var f in new[] { Save, Save + ".bak" }) if (File.Exists(Kept(f))) File.Copy(Kept(f), f, true);
            File.WriteAllText(Result, File.ReadAllText(Dir + "summary.txt"));
        }
    }
}
