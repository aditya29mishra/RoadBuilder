using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoadBuilderGame
{
    public enum CatalogKind { Vehicle, Surface, World }

    /// <summary>Review state copied from the asset manifest. Only Have and Ready are approved for release builds.</summary>
    public enum CatalogStatus { Have = 0, Ready = 1, Forged = 2 }

    /// <summary>One vehicle, surface or world that exists as art in the project. Data only: nothing here drives physics.</summary>
    [Serializable]
    public class CatalogEntry
    {
        public string id;
        public CatalogKind kind;
        public string displayName;
        public string group;
        public CatalogStatus status;
        [Tooltip("1 to 5 from the forge or inspector; 0 = not rated.")]
        public int quality;
        public string note;
        public string licence;
        public Sprite preview;

        [Header("Play data (filled by CatalogBuilder)")]
        [Tooltip("False = art exists but nothing can use it on the track yet; playNote says why.")]
        public bool playable;
        public string playNote;
        [Tooltip("Coins to unlock a vehicle. 0 = free.")]
        public int cost;
        [Tooltip("Vehicle: world width of the body picture, mass, torque per wheel, speed multiplier.")]
        public float widthUnits = 2.4f;
        public float mass = 1.45f;
        public float torque = 34f;
        public float speed = 1f;
        [Tooltip("Surface: road atlas strip (2 curb + 4 body + 20 skirt rows), or a legacy RoadStyle (-1 = use the strip).")]
        public Texture2D strip;
        public int roadStyle = -1;
        [Tooltip("World: four layers back to front (sky, far, mid, near), or a legacy EnvironmentTheme with remix (-1 = use the layers).")]
        public Sprite[] layers;
        public int themeIndex = -1;
        public float friction = 1.25f;
        public float bounce = 0f;
        [Header("Surface traits (gameplay): see Docs/GAMEPLAY_RULES.md, Track properties")]
        [Tooltip("Multiplies the car's target speed (rolling resistance: below 1 drags, above 1 is fast).")] public float speedFactor = 1f;
        [Tooltip("Multiplies the ink one metre of road costs (above 1 = expensive to build).")] public float inkFactor = 1f;
        [Tooltip("Multiplies the value of every coin. Risky tracks pay more.")] public float coinFactor = 1f;
        [Tooltip("Vehicle: wheels cut out of the picture (round sprites with centre and radius in picture pixels). Empty = no spinning wheels.")]
        public WheelArt[] wheels;

        [Header("Smooth restyle (vehicles with smooth_status ready only; filled by SmoothVehicleLinker)")]
        [Tooltip("Smooth card/preview picture (wheels baked in). Canvas = old preview x smoothScale.")] public Sprite smoothPreview;
        [Tooltip("Smooth rig body (wheel arches empty). Same canvas as smoothPreview.")] public Sprite smoothBody;
        [Tooltip("Smooth wheel cut-outs; cx, cy, r in smooth body pixels (= old x smoothScale).")] public WheelArt[] smoothWheels;
        public int smoothScale = 1;
        [Tooltip("Vehicle: world width of the smooth body when its art was redrawn on its own canvas (wheels_v6.json). 0 = same as widthUnits.")] public float smoothWidthUnits;
        [Tooltip("Smooth wheels come from wheels_v4.json (re-proportioned layout: own radius per wheel, third wheel allowed). Set by SmoothVehicleLinker; false = old wheels x smoothScale.")] public bool smoothV4;

        [Tooltip("Vehicle: seat of the shared animated driver, for smooth bodies drawn with an empty seat. No art = none.")] public DriverSeat driver;

        /// <summary>True when smooth art may be used for this vehicle (ready in the manifest and fully linked).</summary>
        [Tooltip("Vehicle: centre of mass x midway between the wheels (long wheelbase offset: bus, semi, camper, fire truck, tractor). Set by SmoothVehicleLinker.")] public bool centerMassOnWheels;
        public bool HasSmooth => smoothBody != null && smoothPreview != null;
        /// <summary>The card picture for an art style. Pixel, a vehicle without ready smooth art, or a world or road without a painted card keeps the old preview.</summary>
        public Sprite PreviewFor(ArtStyle style) => style == ArtStyle.Smooth && (HasSmooth || kind != CatalogKind.Vehicle && smoothPreview != null) ? smoothPreview : preview;

        /// <summary>
        /// Rig data for a vehicle in a world of the given art style. Smooth uses the smooth body and wheels only when ready and fully linked;
        /// mass, torque and speed are the same either way. Redrawn art (wheels_v6.json) brings its own width and wheel layout (may be empty).
        /// </summary>
        public VehicleRig MakeRig(ArtStyle style)
        {
            bool smooth = style == ArtStyle.Smooth && HasSmooth && smoothWheels != null && (smoothV4 || wheels == null || smoothWheels.Length == wheels.Length);
            return new VehicleRig
            {
                id = id, body = smooth ? smoothBody : preview, width = smooth && smoothWidthUnits > 0f ? smoothWidthUnits : widthUnits, mass = mass, torque = torque, speedMultiplier = speed,
                wheels = smooth ? smoothWheels : wheels, centerMassOnWheels = centerMassOnWheels, perWheelPhysics = smooth && smoothV4, driver = smooth ? driver : null
            };
        }

        /// <summary>Approved by the inspector (or present before the asset agents existed).</summary>
        public bool Reviewed => status != CatalogStatus.Forged;
        /// <summary>How strong a road is, 1 to 5 dots each: grip, speed, coins.</summary>
        public int GripDots => Dots(friction, 0.4f, 1.5f);
        public int SpeedDots => Dots(speedFactor, 0.8f, 1.2f);
        public int CoinDots => Dots(coinFactor, 0.6f, 1.6f);
        private static int Dots(float value, float low, float high) { return Mathf.Clamp(Mathf.RoundToInt(Mathf.InverseLerp(low, high, value) * 4f) + 1, 1, 5); }

        public bool Placeholder => quality > 0 && quality <= 2;
    }

    /// <summary>
    /// Everything in the asset manifest that has art, grouped for browsing. Built by Road Builder > Catalog > Build Catalog
    /// from Assets/Art/Catalog/catalog.json (written by tools/assets/make_previews.py). Per the asset rules, release builds
    /// show only reviewed entries; the Editor and development builds also show unreviewed ones so they can be judged.
    /// </summary>
    public class AssetCatalog : ScriptableObject
    {
        public const string ResourcePath = "Catalog/AssetCatalog";

        public List<CatalogEntry> entries = new List<CatalogEntry>();

        private static AssetCatalog _cached;
        private static bool _cachedPlaying;

        public static bool ShowUnreviewed => Application.isEditor || Debug.isDebugBuild;

        /// <summary>The one shared instance. While the game runs it is a copy, because published prices are written into it and the asset must not change.</summary>
        public static AssetCatalog Load()
        {
            if (_cached != null && _cachedPlaying == Application.isPlaying) return _cached;
            _cachedPlaying = Application.isPlaying;
            _cached = Resources.Load<AssetCatalog>(ResourcePath);
            if (_cached != null && _cachedPlaying) _cached = Instantiate(_cached);
            return _cached;
        }

        public bool IsVisible(CatalogEntry e) => e != null && e.preview != null && (e.Reviewed || ShowUnreviewed);

        /// <summary>Entries of a kind, optionally of one group, that may be shown in this build.</summary>
        public List<CatalogEntry> Query(CatalogKind kind, string group = null)
        {
            var list = new List<CatalogEntry>();
            foreach (var e in entries)
            {
                if (e.kind != kind || !IsVisible(e)) continue;
                if (!string.IsNullOrEmpty(group) && e.group != group) continue;
                list.Add(e);
            }
            return list;
        }

        /// <summary>Group names in first-seen order, for the tab row.</summary>
        public List<string> Groups(CatalogKind kind)
        {
            var groups = new List<string>();
            foreach (var e in entries)
                if (e.kind == kind && IsVisible(e) && !groups.Contains(e.group)) groups.Add(e.group);
            return groups;
        }

        public CatalogEntry Find(string id)
        {
            foreach (var e in entries) if (e.id == id) return e;
            return null;
        }
    }
}
