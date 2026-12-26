using System;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>World prices: coins only, in the order the player meets them. The first world is free. Owned worlds stay owned whatever the table says.</summary>
    [CreateAssetMenu(menuName = "Road Builder/Progression/World Gates", fileName = "WorldGates")]
    public class WorldGateSO : ScriptableObject
    {
        /// <summary>The world every new player starts in.</summary>
        public const string StartWorld = "world-autumn-leaves";
        public WorldGate[] gates = Defaults();
        private static WorldGateSO _cached;
        public static WorldGateSO Load() { if (_cached == null) { _cached = Resources.Load<WorldGateSO>("Progression/WorldGates"); if (_cached == null) _cached = CreateInstance<WorldGateSO>(); } return _cached; }
        public bool TryGet(string id, out WorldGate g) { if (gates != null) for (int i = 0; i < gates.Length; i++) if (gates[i].worldId == id) { g = gates[i]; g.coins = LiveCatalog.Price(id, g.coins); return true; } g = default; return false; }
        public static WorldGate[] Defaults()
        {
            return new[]
            {
                W("world-autumn-leaves", 0), W("world-christmas", 400), W("world-summer", 800), W("world-winter", 1200),
                W("world-spring-blossom", 1600), W("world-rolling-hills", 2000), W("world-farm", 2500), W("world-coast", 3000),
                W("world-desert", 3500), W("world-canyon", 4000), W("world-wild-west", 5000), W("world-arctic", 6000),
                W("world-night-city", 7000), W("world-jungle", 8000), W("world-moon", 9000), W("world-cave", 10000),
                W("world-synthwave", 11000), W("world-volcano", 12000), W("world-mars", 13000), W("world-underwater", 14000),
                W("world-industrial", 15000), W("world-candy-land", 16000), W("world-cloud-kingdom", 17000), W("world-haunted-halloween", 18000),
            };
        }
        private static WorldGate W(string id, int coins) { return new WorldGate { worldId = id, coins = coins }; }
    }
}
