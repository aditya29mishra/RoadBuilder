using System;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>Road prices: coins only, dearer from Basic to Exotic. The road a world brings along is always free in that world.</summary>
    [CreateAssetMenu(menuName = "Road Builder/Progression/Surface Gates", fileName = "SurfaceGates")]
    public class SurfaceGateSO : ScriptableObject
    {
        public SurfaceGate[] gates = Defaults();
        private static SurfaceGateSO _cached;
        public static SurfaceGateSO Load()
        {
            if (_cached == null)
            {
                _cached = Resources.Load<SurfaceGateSO>("Progression/SurfaceGates"); if (_cached == null) _cached = CreateInstance<SurfaceGateSO>();
                _cached.MergeMissingDefaults();
            }
            return _cached;
        }

        /// <summary>Adds the default row of every surface the saved asset does not list yet (the 13 behaviour surfaces), in memory only.</summary>
        public void MergeMissingDefaults()
        {
            var def = Defaults(); var list = new System.Collections.Generic.List<SurfaceGate>(gates ?? new SurfaceGate[0]);
            foreach (var d in def) { bool have = false; for (int i = 0; i < list.Count; i++) if (list[i].surfaceId == d.surfaceId) { have = true; break; } if (!have) list.Add(d); }
            gates = list.ToArray();
        }
        public bool TryGet(string id, out SurfaceGate g) { if (gates != null) for (int i = 0; i < gates.Length; i++) if (gates[i].surfaceId == id) { g = gates[i]; return true; } g = default; return false; }

        public static SurfaceGate[] Defaults()
        {
            const SurfaceCategory B = SurfaceCategory.Basic, U = SurfaceCategory.Unstable, A = SurfaceCategory.Advanced, S = SurfaceCategory.Special, X = SurfaceCategory.Exotic;
            return new[]
            {
                G("surface-asphalt", B, 0), G("surface-dirt", B, 0), G("surface-neon-grid", B, 600),
                G("surface-gravel", B, 300), G("surface-cobblestone", B, 350), G("surface-grass-trail", B, 400),
                G("surface-sand", B, 450), G("surface-beach", B, 500), G("surface-wooden-bridge", B, 500),
                G("surface-rail-track", B, 550), G("surface-snow", B, 600),
                G("surface-mud", U, 900), G("surface-salt-flat", U, 1000), G("surface-river", U, 1200),
                G("surface-moon-dust", U, 1400), G("surface-rope-bridge", U, 1500),
                G("surface-ice", A, 2200), G("surface-glass", A, 2800), G("surface-coral", A, 3200),
                G("surface-magma-bridge", A, 3800),
                G("surface-ice-bridge", S, 5500), G("surface-sea-water", S, 7000), G("surface-lava-crust", S, 8500),
                // the 13 behaviour surfaces (category = SurfaceUnlockCategories)
                G("surface-conveyor", B, 600),
                G("surface-spring-road", A, 2400), G("surface-honey", A, 3000), G("surface-sticky-candy", A, 3300),
                G("surface-metal-plates", A, 3500), G("surface-ice-crystals", A, 3700),
                G("surface-lava-river", S, 6000), G("surface-oil", S, 6200), G("surface-acid", S, 7500),
                G("surface-magnetic-rail", S, 8000), G("surface-electric-rail", S, 8500),
                G("surface-haunted-shadow", X, 11000), G("surface-fragile-paper", X, 13000),
                G("surface-cloud", X, 10000), G("surface-candy", X, 12500), G("surface-floating-islands", X, 15000),
            };
        }
        private static SurfaceGate G(string id, SurfaceCategory c, int coins) { return new SurfaceGate { surfaceId = id, category = c, coins = coins }; }
    }
}
