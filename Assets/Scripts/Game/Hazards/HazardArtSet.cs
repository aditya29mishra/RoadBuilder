using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>Own smooth-style hazard sprites (Assets/Art/Smooth/Hazards, tools/art/make_hazard_art.py) referenced as data. Any null sprite falls back to the code shapes.</summary>
    /// <summary>One flying boss character: six pictures that share a pivot (facing left) and where its parts sit, in metres from the pivot.</summary>
    [System.Serializable]
    public class BossLook
    {
        public Sprite idle, eyeOpen, eyeAngry, hurt, firing, damaged;
        public Vector2 muzzle, firingMuzzle, jetL, jetR, shieldCentre, spark;
        [Tooltip("Highest point of the picture above the pivot.")] public float top = 1.6f;
        public Sprite Pose(RoB0Data.Pose p)
        {
            switch (p)
            {
                case RoB0Data.Pose.Blink: return eyeOpen; case RoB0Data.Pose.Angry: return eyeAngry; case RoB0Data.Pose.Hurt: return hurt;
                case RoB0Data.Pose.Firing: return firing; case RoB0Data.Pose.Damaged: return damaged; default: return idle;
            }
        }
    }

    [CreateAssetMenu(menuName = "Road Builder/Hazards/Art Set", fileName = "HazardArt")]
    public class HazardArtSet : ScriptableObject
    {
        public const string ResourcePath = "Stage/Hazards/HazardArt";
        [Header("Flying bosses (Assets/Art/Smooth/Painted): the robot everywhere, the alien in the space worlds")]
        public BossLook robot = new BossLook();
        public BossLook alien = new BossLook();
        public string[] alienWorlds = { "moon", "mars" };
        /// <summary>The boss that flies in this world. Looks only: the fight is the same.</summary>
        public BossLook LookFor(string worldId)
        {
            string s = WorldProjectiles.ShortId(worldId);
            for (int i = 0; i < alienWorlds.Length; i++) if (alienWorlds[i] == s && alien.idle != null) return alien;
            return robot;
        }
        [Tooltip("771x779, ppu 170, about 90 percent opaque: drawn at alpha 0.35 in code.")] public Sprite rob0Shield;
        [Tooltip("Projectile art, ppu 128, about 0.85 u.")] public Sprite rob0Rock, rob0Bolt, rob0Bubble;
        [Tooltip("RoadBuilder/SpriteWhiteFlash: white silhouette for the hurt flash. Referenced here so it is never stripped.")] public Shader flashShader;
        [Header("Shared")] public Sprite tellRing, tellMarker, tellGlow, trapStrip, finishGate, vignette;
        [Header("Road-Eater (imported dragon, Assets/Art/Smooth/Hazards/RoadEater, 40 ppu, faces left)")]
        [Tooltip("Five whole-head chomp frames.")] public Sprite[] eaterHeads = new Sprite[0];
        [Tooltip("Separate upper head and lower jaw (80 ppu): the hinged mouth of the chase.")] public Sprite eaterUpperHead, eaterLowerJaw;
        [Tooltip("Trailing body segment.")] public Sprite eaterBodySegment;
        [Tooltip("Last piece of the body, pivot where it joins.")] public Sprite eaterTail;
        [Tooltip("RoadBuilder/SpriteHueShift: per-variant hue shift of the dragon art. Referenced here so it is never stripped.")] public Shader hueShader;
        [Tooltip("Four flame frames (white with yellow outline, tinted in code).")] public Sprite[] eaterFlames = new Sprite[0];

        private static HazardArtSet _cached; private static bool _tried;
        public static HazardArtSet Load() { if (!_tried) { _tried = true; _cached = Resources.Load<HazardArtSet>(ResourcePath); } return _cached; }
    }
}
