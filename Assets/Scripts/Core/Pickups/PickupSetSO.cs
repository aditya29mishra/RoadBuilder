using System;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>How every pickup looks in the world: size, glow and the prefab. Pure data (Resources/Gameplay/PickupSet.asset); the sprites themselves come from <see cref="SmoothSliceArt"/>.</summary>
    [CreateAssetMenu(menuName = "Road Builder/Pickup Set", fileName = "PickupSet")]
    public class PickupSetSO : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public Collectible.Type type;
            [Tooltip("Sprite key in SmoothSliceArt.")] public string spriteKey;
            [Tooltip("Width and height in metres.")] public float worldSize;
            public Color glow;
        }

        public Collectible prefab;
        public Entry[] entries = Array.Empty<Entry>();
        [Tooltip("Seconds of the pop when a pickup is taken.")] public float popSeconds = 0.18f;
        [Tooltip("Pickups created up front, so a run creates none.")] public int prewarm = 48;

        public bool TryGet(Collectible.Type type, out Entry e)
        {
            for (int i = 0; i < entries.Length; i++) if (entries[i].type == type) { e = entries[i]; return true; }
            e = default; return false;
        }

        private static PickupSetSO _cached;
        public static PickupSetSO Load() { if (_cached == null) _cached = Resources.Load<PickupSetSO>("Gameplay/PickupSet"); return _cached; }
    }
}
