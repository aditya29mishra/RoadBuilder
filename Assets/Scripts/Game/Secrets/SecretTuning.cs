using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>One hidden thing. Found once per save (counter "secret:ID"), then it pays its reward and never again.</summary>
    [Serializable]
    public class SecretDef
    {
        public string id, title; public int coins = 50, gems = 1;
        [Tooltip("Run distance that triggers it, m. 0 = triggered by something the player does.")] public int atMetres;
        [Tooltip("Text shown every time the distance is passed, also after it was found.")] public string line = "";
    }

    /// <summary>
    /// Easter eggs and hidden items: what exists, what it pays, where the golden cog hides. Data only; <see cref="SecretHunt"/> runs it.
    /// Asset: Resources/Stage/Secrets; the code defaults below are the fallback.
    /// </summary>
    [CreateAssetMenu(menuName = "Road Builder/Secrets", fileName = "Secrets")]
    public class SecretTuning : ScriptableObject
    {
        public const string Pepper = "spicy-chef", Return = "return-to-sender", Tickle = "car-tickler", Balloon = "balloon-popper", BigAir = "frequent-flyer", Matador = "matador";

        public List<SecretDef> secrets = new List<SecretDef>
        {
            new SecretDef { id = Pepper, title = "SPICY CHEF" }, new SecretDef { id = Return, title = "RETURN TO SENDER" }, new SecretDef { id = Tickle, title = "CAR TICKLER" },
            new SecretDef { id = Balloon, title = "BALLOON POPPER" }, new SecretDef { id = BigAir, title = "FREQUENT FLYER" }, new SecretDef { id = Matador, title = "MATADOR", coins = 100 },
            new SecretDef { id = "road-404", title = "ROAD NOT FOUND", atMetres = 404, line = "404: ROAD NOT FOUND", coins = 40 },
            new SecretDef { id = "lucky-777", title = "LUCKY 777", atMetres = 777, line = "LUCKY 777!", coins = 77 },
            new SecretDef { id = "count-1234", title = "ONE TWO THREE FOUR", atMetres = 1234, line = "1, 2, 3, 4!", coins = 123 },
        };

        [Header("Golden cog: one hidden in every world, high above the road, at its own fixed place")]
        public int cogCoins = 60, cogGems = 2;
        public float cogMinM = 160f, cogSpanM = 320f, cogHeight = 4.6f, cogReach = 1.7f, cogShowAheadM = 30f;
        [Header("Gift balloon")]
        [Range(0f, 1f)] public float balloonChance = 0.4f;
        public float balloonMinM = 120f, balloonSpanM = 500f, balloonHeight = 3.4f, balloonReach = 1.8f; public int balloonCoins = 15;
        [Header("Frequent flyer")] public float bigAirSeconds = 2.2f;
        [Header("Matador: real lunges dodged in one chase")] public int matadorDodges = 3;
        [Header("Tickling the car on the home screen")] public int tickles = 5; public float tickleWindow = 1.2f, tickleHop = 3.2f, tickleReach = 1.7f;

        private static SecretTuning _cached;
        public static SecretTuning Load()
        {
            if (_cached == null) _cached = Resources.Load<SecretTuning>("Stage/Secrets");
            if (_cached == null) _cached = CreateInstance<SecretTuning>();
            return _cached;
        }

        public SecretDef Find(string id) { for (int i = 0; i < secrets.Count; i++) if (secrets[i].id == id) return secrets[i]; return null; }

        /// <summary>Where the cog of a world hides, metres from the start: always the same place, so players can tell each other.</summary>
        public float CogAt(string worldId)
        {
            uint h = 2166136261u; if (worldId != null) for (int i = 0; i < worldId.Length; i++) h = (h ^ worldId[i]) * 16777619u;
            h ^= h >> 15; return cogMinM + (h % 1000u) / 1000f * cogSpanM;
        }
    }
}
