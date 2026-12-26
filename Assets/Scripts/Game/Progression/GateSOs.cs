using System;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>Extra unlock conditions. Append new members at the end only (the SO assets store the numbers).</summary>
    public enum ExtraGate { None, FirstMonster, Missions, CleanJumps, BossEncounter, SurviveLava, WaterMastery, StageEvents, SurvivalRuns, RhythmChallenge, BossDefeated, SurfaceTutorial, WorldMastery }

    public enum SurfaceCategory { Basic, Unstable, Advanced, Special, Exotic }

    [Serializable] public struct WorldGate { public string worldId; public int unlockMetres; public int coins; public ExtraGate extra; public int extraCount; [Tooltip("Ships switched off: nobody sees it until it is turned on in the admin page.")] public bool hidden; }
    [Serializable] public struct VehicleGate { public string vehicleId; public int tier; public int unlockMetres; public int coins; [Tooltip("Ships switched off: nobody sees it until it is turned on in the admin page.")] public bool hidden; }
    [Serializable] public struct SurfaceGate { public string surfaceId; public SurfaceCategory category; public int unlockMetres; public int coins; public ExtraGate extra; public int extraCount; }
}
