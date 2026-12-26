using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace RoadBuilderGame.Editor
{
    /// <summary>Writes the built-in rewards and the list of items for the admin page. Run it after changing ProgressionTuning, a price table or the catalogue; a test checks that the file is up to date.</summary>
    public static class LiveConfigExport
    {
        public const string FilePath = "Website/public/admin/defaults.json";
        [Serializable] private class Export { public LiveConfig.Settings settings; public Item[] items; public Entry[] entries; }
        [Serializable] private class Item { public string id, label, kind, color; }

        [Serializable] private class Entry { public string id, label, kind; public bool starter; }

        /// <summary>The cars and worlds of a release build, in the order of their price tables.</summary>
        private static void Catalog(List<LiveConfig.Item> values, List<Entry> names)
        {
            var cat = AssetDatabase.LoadAssetAtPath<AssetCatalog>("Assets/Resources/" + AssetCatalog.ResourcePath + ".asset");
            void Add(string id, int coins, bool hidden)
            {
                var e = cat.Find(id); if (e == null || !e.playable || !e.Reviewed) return;
                values.Add(new LiveConfig.Item { id = id, coins = coins, state = hidden ? LiveCatalog.Hidden : LiveCatalog.On });
                names.Add(new Entry { id = id, label = e.displayName, kind = e.kind == CatalogKind.Vehicle ? "car" : "world", starter = LiveCatalog.IsStarter(id) });
            }
            foreach (var g in AssetDatabase.LoadAssetAtPath<VehicleGateSO>("Assets/Resources/Progression/VehicleGates.asset").gates) Add(g.vehicleId, g.coins, g.hidden);
            foreach (var g in AssetDatabase.LoadAssetAtPath<WorldGateSO>("Assets/Resources/Progression/WorldGates.asset").gates) Add(g.worldId, g.coins, g.hidden);
        }

        public static string Json()
        {
            var t = AssetDatabase.LoadAssetAtPath<ProgressionTuningSO>("Assets/Resources/Progression/ProgressionTuning.asset");
            var values = new List<LiveConfig.Item>(); var names = new List<Entry>(); Catalog(values, names);
            var settings = LiveConfig.From(t); settings.catalog = values.ToArray();
            return JsonUtility.ToJson(new Export
            {
                settings = settings, entries = names.ToArray(),
                items = Array.ConvertAll(t.cosmetics, c => new Item { id = c.id, label = char.ToUpperInvariant(c.label[0]) + c.label.Substring(1).ToLowerInvariant(), kind = c.kind.ToString().ToLowerInvariant(), color = "#" + ColorUtility.ToHtmlStringRGB(c.color) }),
            }, true) + "\n";
        }

        [MenuItem("Road Builder/Website/Update Admin Page Defaults")]
        public static void Write() { File.WriteAllText(FilePath, Json()); Debug.Log("[LiveConfigExport] Wrote " + FilePath); }
    }
}
