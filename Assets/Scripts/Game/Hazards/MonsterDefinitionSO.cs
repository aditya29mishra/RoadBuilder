using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>Road-Eater numbers (Docs/design/hazards.md 2.7). Pure data; defaults are the shipped values. Lives in Resources/Stage/Hazards/MonsterDef-RoadEater.asset (a missing asset falls back to these defaults).</summary>
    [CreateAssetMenu(menuName = "Road Builder/Hazards/Monster Definition", fileName = "MON-EATER")]
    public class MonsterDefinitionSO : ScriptableObject
    {
        public string id = "MON-EATER";
        [Header("Distances (m of path)")]
        public float triggerDistance = 1000f;
        public float warnMetres = 60f;
        public float warnSeconds = 6f;
        public float startGap = 24f;
        [Tooltip("Where it runs while stalking: mouth to car. The view keeps this on screen.")] public float targetGap = 7.6f;
        public float timeoutDistance = 1750f;
        [Header("Stalk (runs with the car, the gap breathes)")]
        [Tooltip("Slowest it runs: a stopped car is always caught.")] public float vFloor = 3f;
        [Tooltip("How hard it corrects towards the stalk gap, m/s per metre.")] public float stalkGain = 0.9f;
        [Tooltip("Fastest it closes in or falls behind compared with the car, m/s.")] public float closeMax = 5f, fallMax = 3f;
        [Tooltip("It inches closer and drops back while stalking, so the distance is never constant.")] public float swayAmp = 1.3f, swayHz = 0.35f;
        public float accelMax = 9f, decelMax = 12f;
        [Tooltip("Below this car speed it stops stalking and simply comes for you.")] public float slowCarSpeed = 2.5f;
        [Header("Snap")]
        public float snapGap = 3.2f, snapCancelGap = 4.6f;
        [Range(0.8f, 1.5f)] public float snapSeconds = 1f;
        public float snapAirborneMaxS = 1.5f;
        [Header("Deletion")]
        [Tooltip("Road this close behind the car is never eaten.")] public float protectedZone = 3.6f;
        public float trimTickSeconds = 0.1f;
        public float trimQuantum = 1f;
        public float wholeChunkMargin = 1.5f;
        [Tooltip("Metres of road per bite. The jaw shuts once per bite and the road disappears at that moment.")] public float biteWidth = 2.4f;
        [Header("Pushback")]
        public float pushbackGap = 20f;
        public float pushbackFreeze = 1.5f, pushbackGrace = 1.5f;
        [Header("Lunge (crouch, spring, CHOMP, choke)")]
        [Tooltip("Seconds of stalking between lunges.")] public float surgeIntervalMin = 2.4f, surgeIntervalMax = 3.6f;
        [Tooltip("Crouch before the spring, never under 1.2 s.")] [Range(1.2f, 2f)] public float surgeTelegraph = 1.25f;
        [Tooltip("The crouch drops back this far, so the spring reads.")] public float crouchBack = 1.2f;
        [Tooltip("The spring itself.")] public float surgeDuration = 0.7f;
        [Tooltip("Too far behind for a lunge above this gap.")] public float surgeMaxGap = 13f;
        [Tooltip("Mouth to car at the CHOMP when nobody reacts, lunge by lunge (the last one repeats from lungeLoopFrom). Under biteReach = a real bite: dodge it.")]
        public float[] lungeReach = { 5.2f, 4.2f, 1.6f, 4.4f, 1.6f, 1.6f, 4f, 1.6f };
        public int lungeLoopFrom = 3;
        [Tooltip("A CHOMP this close costs a heart, unless the car is in the air.")] public float biteReach = 2.7f;
        [Tooltip("Smallest gap of a lunge the player has no answer for (no boost, coins or ink).")] public float fairReach = 4f;
        [Tooltip("After a missed CHOMP it chokes on the road and falls behind.")] public float recoverSeconds = 1.7f, recoverSpeedRatio = 0.55f;
        [Tooltip("The world's special attack starts only after this many lunges, and no lunge begins this soon after it.")] public int specialAfterLunges = 2; [Tooltip("The way to beat this world's monster (ring, trap, gate) shows up only after this many lunges.")] public int counterAfterLunges = 3; public float specialGapSeconds = 1.5f, specialMaxGap = 14f;
        [Tooltip("Missed lunges until it is worn out and gives up.")] public int lungesToTire = 8;
        [Tooltip("A dodged real lunge tires it this much more.")] public int dodgeTireBonus = 1;
        [Header("Jump delay (chew)")]
        public float jumpMinGapLength = 6f, jumpMaxGapLength = 14f;
        public float jumpDelaySeconds = 2f, jumpSlowRatio = 0.4f, jumpCooldown = 8f;
        public int jumpMaxPerChase = 4;
        [Header("Escape and timeout")]
        public float escapeGap = 40f, escapeHoldSeconds = 5f, escapeResetGap = 38f, escapeResetSeconds = 0.5f;
        public float exitSeconds = 3f;
        public int escapeCoinsFirst = 150, escapeCoinsRepeat = 75;
        public float escapeFrenzy = 0.5f;
        public int timeoutCoinsFirst = 75, timeoutCoinsRepeat = 38;
        public float timeoutFrenzy = 0.25f;
        [Header("Bands (m)")]
        public float bandCalm = 14f, bandEdge = 7f, bandDanger = 4f;
        [Header("Near miss")]
        public float nearMissLowGap = 3.4f, nearMissRecoverGap = 7f, nearMissWindowS = 4f, nearMissCooldownS = 10f;
        [Header("View during the chase (the monster must be on screen)")]
        [Tooltip("The camera looks this much further back, m.")] public float viewShift = 2.6f;
        [Tooltip("Camera size multiplier.")] public float viewZoom = 1.1f;
        [Tooltip("Metres of head that must show while it stalks, and the closest stalk gap a narrow screen may force.")] public float viewHeadShown = 3.4f, stalkGapMin = 5.4f;
        [Header("Hot pepper (throw it into the mouth)")]
        [Tooltip("Appears this many metres ahead once this many lunges were seen; a new one after pepperEvery more. 0 = never.")] public int pepperAfterLunges = 2, pepperEvery = 4;
        public float pepperAheadM = 15f, pepperHeight = 1.5f, pepperReach = 1.5f, pepperThrowSeconds = 0.55f;
        [Tooltip("Counts as this many missed lunges.")] public int pepperTire = 3;
        [Header("Rescue")]
        public float inkRescueThreshold = 0.15f;

        /// <summary>How close lunge number <paramref name="i"/> (from 0) comes when the car just drives on.</summary>
        public float Reach(int i)
        {
            if (lungeReach == null || lungeReach.Length == 0) return fairReach;
            if (i < lungeReach.Length) return lungeReach[i];
            int from = Mathf.Clamp(lungeLoopFrom, 0, lungeReach.Length - 1);
            return lungeReach[from + (i - from) % (lungeReach.Length - from)];
        }
    }
}
