using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// Every number that shapes how a run feels: boost, ink, coins, combo, power-ups, bonuses, daily rewards.
    /// Lives in Resources/Gameplay/GameplayTuning.asset so it can be tuned without code. Defaults here are the shipped values.
    /// </summary>
    /// <summary>Where the stage director drives a run.</summary>
    public enum StageEventsSwitch { Off, CountrysideOnly, Always }

    [CreateAssetMenu(menuName = "Road Builder/Gameplay Tuning", fileName = "GameplayTuning")]
    public class GameplayTuning : ScriptableObject
    {
        [Header("Speed (m/s)")]
        public float startSpeed = 5.5f;
        public float maxSpeed = 11.5f;
        public float speedGainPerMetre = 0.03f;
        [Tooltip("Hard limits of the car: X above the drive target, Y going up, Z falling. Stops any force from launching the car.")] public Vector3 speedLimits = new Vector3(9f, 13f, 26f);

        [Tooltip("Roads, craters and events may throw the car upward. Off: the car leaves the ground only where the drawn road does.")] public bool carHops = false;

        [Header("Camera")]
        [Tooltip("The car is put back on the road when a wheel is under the road while its body is above it for this long.")] public float straddleSeconds = 0.3f;
        [Tooltip("...or when it has moved less than stuckMetres for this long.")] public float stuckSeconds = 2.5f;
        public float stuckMetres = 1f;
        [Tooltip("Size of every vehicle in the world (1 = the size in the catalogue). Body, wheels and colliders grow together.")] public float vehicleScale = 1.3f;
        [Tooltip("Half of the view height in a run. Smaller shows a bigger car.")] public float cameraHalfHeight = 5.2f;
        [Range(0.15f, 0.5f), Tooltip("Where the car stands across the screen (0 left, 1 right).")] public float carScreenX = 0.3f;
        [Tooltip("The road ahead is always visible for at least this many seconds at the top speed.")] public float minLookAheadSeconds = 1.2f;
        [Tooltip("The view widens by this share at full speed.")] public float speedZoom = 0.1f;
        [Tooltip("The view widens by this share high in the air.")] public float airZoom = 0.12f;

        [Header("Race start")]
        [Tooltip("Seconds the car is held when a run starts from a menu (READY, then GO). Drawing already works.")] public float startHoldSeconds = 0.9f;
        [Tooltip("Seconds the car is held after Retry or a revive.")] public float retryHoldSeconds = 0.25f;
        [Range(0.5f, 1f), Tooltip("The view starts at this share of its normal size, close on the car, and opens during the hold.")] public float startZoom = 0.8f;
        [Tooltip("The view never opens faster than this, however short the hold is.")] public float startZoomMinSeconds = 0.45f;
        [Range(0f, 1f), Tooltip("How far the engine revs up while the car is held.")] public float startRev01 = 0.55f;
        [Tooltip("Dust puffs behind the car when it is released.")] public int launchDustPuffs = 8;

        [Header("Game over camera")]
        [Range(0.5f, 1f), Tooltip("The view closes in on the car to this share of its normal size.")] public float gameOverZoom = 0.85f;
        [Tooltip("Real seconds of that move.")] public float gameOverZoomSeconds = 0.6f;

        [Header("First Home after launch: the car arrives")]
        [Tooltip("Seconds before the car starts, so the first frames after loading are not spent on it.")] public float homeArrivalDelay = 0.05f;
        [Tooltip("The drawing lesson of the very first run ends after this many metres drawn by the player.")] public float lessonDoneMetres = 8f;
        [Tooltip("The car waits this long at most for the splash to open.")] public float homeArrivalMaxWait = 2.5f;
        [Tooltip("How far left of its place it starts (must be off the screen).")] public float homeArrivalMetres = 9f;
        public float homeArrivalSeconds = 1.1f;
        [Range(0.05f, 1f), Tooltip("Share of that time spent braking.")] public float homeArrivalBrakeShare = 0.6f;
        [Tooltip("How hard the nose dips when it stops (degrees per second).")] public float homeArrivalNod = 140f;
        [Tooltip("Seconds the suspension gets to calm down after the nod.")] public float homeArrivalSettleSeconds = 0.5f;

        [Header("Driver")]
        [Tooltip("Wave after the arrival (seconds).")] public float driverWaveSeconds = 1.6f;
        [Tooltip("Cheer on a new record or a finished course (seconds).")] public float driverCheerSeconds = 3f;
        [Tooltip("Dizzy on a normal game over (seconds).")] public float driverDizzySeconds = 4f;

        [Header("Landing and dust")]
        public float landingSquashSeconds = 0.1f;
        public float landingSquashAmount = 0.16f;
        [Tooltip("Seconds between two dust puffs at full speed.")] public float dustInterval = 0.09f;

        [Header("Boost")]
        [Tooltip("The very first run starts with a full boost meter, so the button is learnt at once.")] public bool firstRunFreeBoost = true;
        [Tooltip("Coins one boost costs when the free meter is not full.")] public int boostCoinCost = 5;
        public float boostDuration = 1.4f;
        [Tooltip("Extra seconds per boost upgrade level above 1.")] public float boostDurationPerLevel = 0.08f;
        [Tooltip("Extra target speed while boosting.")] public float boostSpeedBonus = 4.5f;
        public float boostCooldown = 0.8f;
        [Header("Free boost meter (0 to 1; a full meter makes the next boost free)")]
        public float meterPerAirSecond = 0.25f;
        public float meterPerFlip = 0.35f;
        public float meterPerComboCoin = 0.015f;

        [Header("Ink")]
        public float inkRegenPerSec = 1f;
        public float inkPickup = 45f;
        [Tooltip("Below this fraction of the tank an ink pickup is kept within reach of the end of the drawn road.")] public float inkRescueBelow = 0.45f;
        [Tooltip("Furthest (metres) past the end of the road a rescue ink is placed; it is placed at half of what the remaining ink can still draw.")] public float inkRescueMaxMetres = 14f;
        [Tooltip("Above this fraction no ink spawns.")] public float inkNoSpawnAbove = 0.8f;

        [Header("Spawning (percent chance per slot, rest are coins)")]
        public int heartChance = 7;
        public int powerUpChance = 10;
        public int gemChance = 3;
        public int inkChance = 14;

        [Header("Coins and combo")]
        public int coinValue = 1;
        [Range(0f, 1f), Tooltip("Chance that a coin slot spawns its coin shape. Many cheap coins instead of a few dear ones: the income per metre is the same as value 10 at 0.1.")]
        public float coinShapeKeepChance = 1f;
        [Tooltip("Metres from the start line of the hand-placed first coin line and first coin arc.")] public float firstCoinLineM = 18f, firstCoinArcM = 45f;
        public float comboWindow = 2.2f;
        public int comboPerStep = 12;
        public int maxMultiplier = 3;

        [Header("Power-ups (seconds)")]
        public float magnetTime = 10f;
        public float magnetRadius = 5f;
        public float doubleTime = 12f;
        public float slowMoTime = 6f;
        [Range(0.3f, 1f)] public float slowMoScale = 0.65f;
        public float ghostTime = 8f;

        [Header("Skill bonuses")]
        public float airMinSeconds = 0.8f;
        public int airCoinsPerSecond = 6;
        [Tooltip("Longest air time that still pays (a long fall off the road is not a trick).")] public float airMaxPaidSeconds = 4f;
        public int flipCoins = 10;
        [Tooltip("A front flip is rarer (it needs a high edge) and pays more.")] public int frontFlipCoins = 15;
        [Tooltip("Flips without losing a heart pay x2, x3 ... up to this.")] public int flipStreakMax = 3;
        public float flipDegrees = 300f;
        public float milestoneEvery = 250f;
        public int milestoneCoins = 12;
        [Tooltip("Chest k pays milestoneCoins x min(k, this). 0 = no cap (the old quadratic growth). Blueprint D5 needs a cap: uncapped chests alone pay about 26,000 coins by 8,000 m.")] public int milestoneIndexCap = 1;
        [Range(0f, 1f)] public float milestoneGemChance = 0.25f;
        public int recordBonus = 25;
        [Tooltip("Paid once, when the lifetime distance first passes firstJourneyMetres.")] public int firstJourneyCoins = 40;
        public float firstJourneyMetres = 250f;

        [Header("Frenzy (fills from coins, flips, rings and near misses; then 'overdrive' for a few seconds)")]
        public float frenzyDuration = 7f;
        public float frenzyPerCoin = 0.004f;      // times the combo multiplier
        public float frenzyPerFlip = 0.12f;
        public float frenzyPerAirSecond = 0.04f;
        public float frenzyPerNearMiss = 0.15f;
        public float frenzyPerRing = 0.2f;
        public float frenzySpeedBonus = 3f;
        public int frenzyCoinMultiplier = 2;

        [Header("Boost rings (fly through for a free burst)")]
        public float ringBoostSeconds = 0.9f;
        public int ringCoins = 5;
        [Range(0f, 1f)] public float ringChancePerArc = 0.6f;

        [Header("Meteor storms (sky hazard: warning marker, then a strike)")]
        public float meteorStartDistance = 150f;
        public float meteorIntervalMin = 6f;
        public float meteorIntervalMax = 11f;
        public float meteorWarnSeconds = 1.1f;
        public float meteorBlastRadius = 1.7f;
        [Tooltip("Surviving a strike within this distance of the car counts as a near miss.")] public float nearMissRadius = 4.5f;
        public int nearMissCoins = 8;
        [Header("Near-miss economy (stage mode; brief F4, approved)")]
        [Tooltip("Coins for chain step 1, 2, 3, 4 and later.")] public int[] nearMissCoinsStep = { 8, 10, 12, 15 };
        public int nearMissPerfectMultiplier = 2;
        public float nearMissChainWindow = 4f;
        [Range(0f, 0.5f)] public float nearMissRunCapFraction = 0.12f;
        public int nearMissEaterPay = 20;

        [Header("Stage events (vertical slice; Docs/design/stage-events.md)")]
        [Tooltip("The one switch for the stage director in a real run. Off: the old game, unchanged. CountrysideOnly: events run only in the Countryside world. Always (default): Countryside runs the 7-slot slice and then the endless ladder; every other world runs the endless ladder.")]
        public StageEventsSwitch stageEvents = StageEventsSwitch.Always;
        [Tooltip("Mud drag multiplier per slice vehicle (ClassicRed, SportCyan, MonsterTruck). The mud drag cap is 2.0 x this: Red 2.0, Cyan 2.5, Monster 1.2 m/s. Catalogue vehicles use 1.")]
        public float[] mudDragMulByVehicle = { 1f, 1.25f, 0.6f };
        [Tooltip("Haptic cue on the S3 warning. Default OFF, nothing is built on it until the open question is answered.")]
        public bool stageHaptics = false;

        [Header("Cheats (dev only)")]
        [Tooltip("Shows the CHEAT button and panel on Home and in the HUD. MUST be false (or the panel compiled out) in a Play Store build: Docs/design/PLAY_STORE_READINESS.md.")]
        public bool cheatsEnabled = true;

        [Header("Daily reward (7 day streak)")]
        public int[] dailyCoins = { 50, 75, 100, 125, 150, 200, 300 };
        public int dailyGemsOnLastDay = 3;
        public int missionsPerDay = 3;

        /// <summary>Mud drag multiplier for a slice vehicle (index = VehicleType); 1 for anything else.</summary>
        public float MudDragMul(int vehicleIndex)
        {
            return mudDragMulByVehicle != null && vehicleIndex >= 0 && vehicleIndex < mudDragMulByVehicle.Length ? mudDragMulByVehicle[vehicleIndex] : 1f;
        }

        private static GameplayTuning _cached;

        /// <summary>The tuning asset, or a default instance if the asset has not been created.</summary>
        public static GameplayTuning Load()
        {
            if (_cached != null) return _cached;
            _cached = Resources.Load<GameplayTuning>("Gameplay/GameplayTuning");
            if (_cached == null) _cached = CreateInstance<GameplayTuning>();
            return _cached;
        }
    }
}
