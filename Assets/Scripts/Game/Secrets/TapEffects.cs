using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>How the little things of a tap move.</summary>
    public enum TapMotionKind { Fountain, Flutter, Drift, Moon, Spark, Beat, Bubble }

    [Serializable]
    public struct TapMotion
    {
        public TapMotionKind kind;
        [Tooltip("Start speed (m/s) and the half angle around straight up; 180 = every direction.")] public Vector2 speed; public float spread;
        [Tooltip("Pull downwards (m/s2); below 0 it rises.")] public float gravity;
        [Tooltip("How fast the start speed is lost.")] public float drag;
        [Tooltip("Side to side: metres and swings per second.")] public float sway, swayRate;
        [Tooltip("Most turning, degrees per second.")] public float spin;
        [Tooltip("Seconds on screen.")] public Vector2 life;
        [Tooltip("Size in metres.")] public Vector2 size;
        [Tooltip("Size pulse, like music.")] public float beat;
    }

    [Serializable]
    public struct TapWorld { public string worldId; public TapMotionKind motion; [Tooltip("Soap bubbles between the things (water only).")] public bool bubbles; }

    /// <summary>
    /// What pops out of the finger on Home, per world: three pictures (Resources/RoadBuilder/Taps/&lt;world&gt;_0..2) and one way to move. Pictures load only for the world on show.
    /// Values: Resources/RoadBuilder/Taps/TapEffects.asset; without it the defaults here.
    /// </summary>
    [CreateAssetMenu(menuName = "Road Builder/Tap Effects", fileName = "TapEffects")]
    public sealed class TapEffects : ScriptableObject
    {
        public const string Folder = "RoadBuilder/Taps/"; public const int Pictures = 3;
        [Tooltip("Things per tap: on the car, and anywhere else.")] public int onCar = 9, elsewhere = 5;

        public List<TapMotion> motions = new List<TapMotion>
        {
            new TapMotion { kind = TapMotionKind.Fountain, speed = new Vector2(3.4f, 5.6f), spread = 52f, gravity = 9f, spin = 220f, life = new Vector2(0.9f, 1.15f), size = new Vector2(0.4f, 0.62f) },
            new TapMotion { kind = TapMotionKind.Flutter, speed = new Vector2(2.4f, 4.6f), spread = 88f, gravity = 2.2f, drag = 1.8f, sway = 0.28f, swayRate = 0.8f, spin = 90f, life = new Vector2(1.6f, 2.3f), size = new Vector2(0.36f, 0.6f) },
            new TapMotion { kind = TapMotionKind.Drift, speed = new Vector2(1.9f, 3.9f), spread = 85f, gravity = -0.5f, drag = 1.2f, sway = 0.2f, swayRate = 0.9f, spin = 12f, life = new Vector2(1.3f, 2f), size = new Vector2(0.4f, 0.64f) },
            new TapMotion { kind = TapMotionKind.Moon, speed = new Vector2(1.8f, 3.4f), spread = 78f, gravity = 1.6f, spin = 70f, life = new Vector2(1.7f, 2.4f), size = new Vector2(0.4f, 0.62f) },
            new TapMotion { kind = TapMotionKind.Spark, speed = new Vector2(2.6f, 5f), spread = 180f, gravity = -2.5f, drag = 3.2f, sway = 0.06f, swayRate = 2f, spin = 50f, life = new Vector2(0.6f, 1.05f), size = new Vector2(0.32f, 0.56f) },
            new TapMotion { kind = TapMotionKind.Beat, speed = new Vector2(2.6f, 4f), spread = 180f, drag = 3.5f, spin = 25f, life = new Vector2(0.9f, 1.3f), size = new Vector2(0.4f, 0.6f), beat = 0.16f },
            new TapMotion { kind = TapMotionKind.Bubble, speed = new Vector2(0.9f, 2f), spread = 35f, drag = 0.4f, sway = 0.06f, swayRate = 0.65f, life = new Vector2(0.8f, 1.5f), size = new Vector2(0.28f, 0.75f) },
        };

        public List<TapWorld> worlds = new List<TapWorld>
        {
            W("world-coast", TapMotionKind.Fountain), W("world-rolling-hills", TapMotionKind.Drift), W("world-summer", TapMotionKind.Drift), W("world-farm", TapMotionKind.Fountain),
            W("world-spring-blossom", TapMotionKind.Flutter), W("world-autumn-leaves", TapMotionKind.Flutter), W("world-winter", TapMotionKind.Flutter), W("world-arctic", TapMotionKind.Fountain),
            W("world-christmas", TapMotionKind.Fountain), W("world-desert", TapMotionKind.Fountain), W("world-canyon", TapMotionKind.Flutter), W("world-wild-west", TapMotionKind.Fountain),
            W("world-moon", TapMotionKind.Moon), W("world-mars", TapMotionKind.Moon), W("world-volcano", TapMotionKind.Spark), W("world-industrial", TapMotionKind.Spark),
            W("world-candy-land", TapMotionKind.Fountain), W("world-cloud-kingdom", TapMotionKind.Drift), W("world-haunted-halloween", TapMotionKind.Drift), W("world-cave", TapMotionKind.Fountain),
            W("world-night-city", TapMotionKind.Beat), W("world-synthwave", TapMotionKind.Beat), W("world-jungle", TapMotionKind.Flutter), W("world-underwater", TapMotionKind.Drift, true),
        };

        private static TapWorld W(string id, TapMotionKind m, bool bubbles = false) { return new TapWorld { worldId = id, motion = m, bubbles = bubbles }; }

        public static TapEffects Load() { var t = Resources.Load<TapEffects>(Folder + "TapEffects"); return t != null ? t : CreateInstance<TapEffects>(); }

        public bool TryWorld(string id, out TapWorld world)
        {
            for (int i = 0; i < worlds.Count; i++) if (worlds[i].worldId == id) { world = worlds[i]; return true; }
            world = default; return false;
        }

        public TapMotion Motion(TapMotionKind kind) { for (int i = 0; i < motions.Count; i++) if (motions[i].kind == kind) return motions[i]; return motions[0]; }

        /// <summary>Name of a world's picture: "world-coast", 0 -> "RoadBuilder/Taps/coast_0".</summary>
        public static string Picture(string worldId, int i) { return Folder + (worldId.StartsWith("world-", StringComparison.Ordinal) ? worldId.Substring(6) : worldId) + "_" + i; }
    }
}
