using UnityEditor;
using UnityEngine;

namespace RoadBuilderGame.Editor
{
    /// <summary>
    /// Gives every painted world (PaintedWorldFactory) its painted card picture in the catalogue: card_{id}.png, written by
    /// tools/art/backgrounds_gpt/make_cards.py, and every painted road its card (tools/art/roads_painted/make_road_cards.py). One without a card keeps its old preview. Touches only smoothPreview.
    /// Runs as part of Build Catalog. Safe to re-run.
    /// </summary>
    public static class PaintedWorldCards
    {
        [MenuItem("Road Builder/Catalog/Link Painted World Cards")]
        public static void LinkMenu()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<AssetCatalog>("Assets/Resources/Catalog/AssetCatalog.asset");
            if (catalog == null) { Debug.LogError("[PaintedWorldCards] AssetCatalog missing. Build the catalog first."); return; }
            int n = Link(catalog);
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            Debug.Log("[PaintedWorldCards] " + n + " world and road cards linked");
        }

        public static string CardPath(string worldId)
        {
            if (worldId.StartsWith("surface-")) return "Assets/Art/Smooth/Roads/Cards/card_" + worldId.Substring("surface-".Length) + ".png";
            string id = worldId.Substring("world-".Length);
            return SmoothArt.BackgroundFolder + "Painted/" + id + "/card_" + id + ".png";
        }

        public static int Link(AssetCatalog catalog)
        {
            int n = 0;
            foreach (var e in catalog.entries)
            {
                if (e.kind != CatalogKind.World && e.kind != CatalogKind.Surface) continue;
                e.smoothPreview = AssetDatabase.LoadAssetAtPath<Sprite>(CardPath(e.id));
                if (e.smoothPreview != null) n++;
            }
            return n;
        }
    }
}
