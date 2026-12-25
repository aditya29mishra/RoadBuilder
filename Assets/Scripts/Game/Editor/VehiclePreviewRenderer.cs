using System.IO;
using UnityEditor;
using UnityEngine;

namespace RoadBuilderGame.Editor
{
    /// <summary>
    /// Renders the shop pictures of the arcade vehicles (Vehicles5/previews) from the real rig: body, wheels and the seated driver, on the body's own canvas.
    /// Run after cutting new sheets or moving a seat, then nothing else is needed: the pictures are already linked.
    /// </summary>
    public static class VehiclePreviewRenderer
    {
        private const int Layer = 31;

        [MenuItem("Road Builder/Catalog/Render Arcade Vehicle Previews")]
        public static void RenderAll()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<AssetCatalog>("Assets/Resources/Catalog/AssetCatalog.asset");
            int n = 0;
            foreach (var kv in SmoothVehicleLinker.ReadV4(SmoothVehicleLinker.V7Json))
            {
                if (kv.Key == "vehicle-car") continue;                         // the approved style master itself
                var tex = Render(catalog.Find(kv.Key).MakeRig(ArtStyle.Smooth), default, 1f);
                File.WriteAllBytes(SmoothArt.Vehicles5Folder + "previews/" + kv.Key + ".png", tex.EncodeToPNG());
                Object.DestroyImmediate(tex); n++;
            }
            AssetDatabase.Refresh();
            Debug.Log("[VehiclePreviewRenderer] " + n + " previews");
        }

        /// <summary>Picture of a vehicle in the given driver motion, transparent background, body canvas times scale.</summary>
        public static Texture2D Render(VehicleRig rig, DriverMotion motion, float scale)
        {
            var at = new Vector2(5000f, 5000f);
            var car = RoadCar.Create(at, rig);
            var camGo = new GameObject("PreviewCamera") { hideFlags = HideFlags.HideAndDontSave };
            int w = Mathf.RoundToInt(rig.body.rect.width * scale), h = Mathf.RoundToInt(rig.body.rect.height * scale);
            const int SS = 2;                                                  // drawn twice as large, then averaged down
            var rt = RenderTexture.GetTemporary(w * SS, h * SS, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var prev = RenderTexture.active;
            try
            {
                foreach (var t in car.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Layer;
                var driver = car.GetComponentInChildren<DriverRig>(); if (driver != null) driver.Preview(motion);
                UnityEngine.Rendering.SortingGroup.UpdateAllSortingGroups();      // otherwise the driver's parts sort one by one in the Editor
                var cam = camGo.AddComponent<Camera>();
                cam.enabled = false; cam.orthographic = true; cam.cullingMask = 1 << Layer; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.clear;
                cam.orthographicSize = rig.width * rig.body.rect.height / rig.body.rect.width * 0.5f; cam.aspect = w / (float)h;
                cam.transform.position = new Vector3(at.x, at.y, -10f); cam.targetTexture = rt; cam.Render();
                RenderTexture.active = rt;
                var big = new Texture2D(w * SS, h * SS, TextureFormat.RGBA32, false); big.ReadPixels(new Rect(0, 0, w * SS, h * SS), 0, 0);
                var src = big.GetPixels32(); var dst = new Color32[w * h]; Object.DestroyImmediate(big);
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        int r = 0, g = 0, b = 0, a = 0;
                        for (int k = 0; k < SS * SS; k++) { var c = src[(y * SS + k / SS) * w * SS + x * SS + k % SS]; r += c.r; g += c.g; b += c.b; a += c.a; }
                        if (a > 0) dst[y * w + x] = new Color32((byte)Mathf.Min(255, r * 255 / a), (byte)Mathf.Min(255, g * 255 / a), (byte)Mathf.Min(255, b * 255 / a), (byte)(a / (SS * SS)));      // the camera stores colour times alpha
                    }
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false); tex.SetPixels32(dst); tex.Apply();
                return tex;
            }
            finally
            {
                RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(camGo); Object.DestroyImmediate(car.gameObject);
            }
        }
    }
}
