using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace RoadBuilderGame.Editor
{
    /// <summary>Writes the built-in rewards and the list of items for the admin page. Run it after changing ProgressionTuning; a test checks that the file is up to date.</summary>
    public static class LiveConfigExport
    {
        public const string FilePath = "Website/public/admin/defaults.json";
        [Serializable] private class Export { public LiveConfig.Settings settings; public Item[] items; }
        [Serializable] private class Item { public string id, label, kind, color; }

        public static string Json()
        {
            var t = AssetDatabase.LoadAssetAtPath<ProgressionTuningSO>("Assets/Resources/Progression/ProgressionTuning.asset");
            return JsonUtility.ToJson(new Export
            {
                settings = LiveConfig.From(t),
                items = Array.ConvertAll(t.cosmetics, c => new Item { id = c.id, label = char.ToUpperInvariant(c.label[0]) + c.label.Substring(1).ToLowerInvariant(), kind = c.kind.ToString().ToLowerInvariant(), color = "#" + ColorUtility.ToHtmlStringRGB(c.color) }),
            }, true) + "\n";
        }

        [MenuItem("Road Builder/Website/Update Admin Page Defaults")]
        public static void Write() { File.WriteAllText(FilePath, Json()); Debug.Log("[LiveConfigExport] Wrote " + FilePath); }
    }
}
