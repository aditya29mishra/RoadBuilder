using UnityEngine;

namespace RoadBuilderGame.UI
{
    /// <summary>
    /// Every duration, distance and strength of the UI motion (Docs/ANIMATION_SPEC.md) in one asset: Resources/UI/UIMotion.
    /// Without the asset the values below are used, so a bare scene and the tests still work. Seconds are unscaled; distances are canvas units.
    /// </summary>
    [CreateAssetMenu(menuName = "Road Builder/UI Motion", fileName = "UIMotion")]
    public class UIMotionSO : ScriptableObject
    {
        public const string ResourcePath = "UI/UIMotion";

        [Header("Screen wipe")]
        public float wipeCover = 0.22f;
        public float wipeReveal = 0.26f;
        [Tooltip("How far the solid part of the stroke reaches past every screen edge, as a share of the screen.")]
        public float wipeOverscan = 0.03f;
        [Tooltip("How much the stroke may be squeezed sideways from its painted shape. The screen is always covered, whatever this says.")]
        public float wipeMaxSqueeze = 1.6f;
        [Tooltip("Brush height as a share of the screen height.")]
        public float wipeBrushHeight = 0.5f;

        [Header("Splash card")]
        [Tooltip("The car races off and the card fades.")]
        public float bootLeave = 0.55f;
        [Tooltip("The splash scene shows at least this long; the game loads underneath in that time.")]
        public float bootMinShow = 2.4f;
        [Tooltip("The card leaves this long after Main has loaded, even when Home never reported.")]
        public float bootReadyTimeout = 4f;
        [Tooltip("The card leaves after this long in any case.")]
        public float bootTimeout = 30f;

        [Header("Home: first entrance after launch (1.4 s, starts when the splash opens)")]
        public float introLogoAt = 0.15f;
        public float introLogoTime = 0.5f;
        public float introLogoDrop = 420f;
        public float introButtonsAt = 0.35f;
        public float introButtonGap = 0.08f;
        public float introButtonTime = 0.32f;
        public float introPlayAt = 1f;
        public float introPlayTime = 0.4f;
        public float introPlayOvershoot = 2.6f;
        [Tooltip("When the game is told that the entrance is over: the car needs 1.1 s to arrive and 0.5 s to settle. Shorter makes it jump.")]
        public float introSeenAt = 1.75f;

        [Header("Home: every later entrance")]
        public float homeLogoTime = 0.35f;
        public float homeLogoDrop = 160f;
        public float homeButtonsAt = 0.04f;
        public float homeButtonGap = 0.03f;
        public float homeButtonTime = 0.26f;
        public float homeButtonScale = 0.7f;

        [Header("Home: idle life")]
        public float playBreatheScale = 1.035f;
        public float playBreatheTime = 0.95f;
        [Tooltip("One round of idle life: the dots wiggle at the half, the logo sparkles at the end.")]
        public float lifeEvery = 5f;
        public float sparkleTime = 0.7f;
        [Tooltip("Where the logo sparkles, in shares of its size from its centre.")]
        public Vector2[] sparkleSpots = { new Vector2(-0.4f, 0.22f), new Vector2(0.28f, 0.3f), new Vector2(0.44f, -0.12f), new Vector2(-0.12f, 0.34f) };
        public float dotWiggleDegrees = 22f;
        public float dotWiggleTime = 0.6f;
        public float coinCountTime = 0.6f;
        [Tooltip("Wait before coins count up when Home has just opened, so the count is not hidden by the wipe.")]
        public float coinCountDelay = 0.35f;
        public float coinIconPop = 0.35f;
        public float gearTurnTime = 0.5f;
        [Tooltip("How long the bubble under the level bar stays open.")]
        public float levelBubbleTime = 3f;

        [Header("Rewards")]
        [Tooltip("Wait before the reward popup opens over a Home that stands still.")]
        public float rewardPopupDelay = 0.25f;
        [Tooltip("The same after a tap: long enough for that tap to reach its button.")]
        public float rewardPopupAfterTap = 0.6f;
        public float giftDrop = 0.4f;
        public float giftBubbleGap = 0.14f;
        public float giftBubbleTime = 0.3f;
        [Tooltip("Height the closed box falls from.")] public float giftDropFrom = 900f;
        public float giftShake = 0.35f;
        public Vector2 giftLidFly = new Vector2(330f, 420f);
        public float giftLidTime = 0.6f;
        public float giftBurstTime = 1.1f;
        [Tooltip("How far the coins jump out of the box to each side, and up.")] public Vector2 giftSpread = new Vector2(420f, 260f);
        public float giftCoinGap = 0.045f;
        public float giftCoinUp = 0.34f;
        public float giftCoinHang = 0.16f;
        public float giftCoinFly = 0.42f;
        [Tooltip("Pictures of the turning coin per second.")] public float giftCoinTurns = 14f;
        [Tooltip("Seconds the popup stays after the last coin has landed.")] public float giftStay = 0.8f;
        [Tooltip("The same while the 2x button can still be tapped.")] public float giftOfferStay = 4f;

        [Header("Race start")]
        public float hudSlideTime = 0.34f;
        public float hudSlideDistance = 260f;
        public float readyPopTime = 0.22f;
        [Tooltip("READY removes itself this long after the start was due, should GO! never come. A banner waits no longer than this either.")]
        public float readyGrace = 1.5f;
        public float goPopTime = 0.16f;
        public float goHold = 0.4f;
        public float goHoldRetry = 0.18f;
        public float goFade = 0.22f;
        public float goScaleFrom = 1.7f;

        [Header("Result")]
        public float resultVeilTime = 0.2f;
        public float resultPanelTime = 0.32f;
        public float resultPanelSlide = 260f;
        public float resultPanelFade = 0.16f;
        public float resultStarsAt = 0.5f;
        public float resultStarGap = 0.16f;
        public float resultDistanceAt = 0.24f;
        [Tooltip("The played car flies from its place in the world onto the start of the way.")] public float resultCarFly = 0.6f;
        public float resultCarArc = 170f;
        public float resultCoinsAt = 0.55f;
        public float resultGemsAt = 0.95f;
        public float resultPopTime = 0.24f;
        public float countMin = 0.4f, countMax = 1.1f;
        public float metresPerSecond = 700f;
        public float coinsPerSecond = 160f;
        [Tooltip("Tapping anywhere finishes the show after this long. Buttons always do. Keeps a finger that was still drawing from cutting it.")]
        public float resultTapSkipAfter = 0.7f;

        [Header("New record")]
        public float stampAt = 0.45f;
        public float stampTime = 0.17f;
        public float stampScaleFrom = 2.6f;
        public float stampShakeTime = 0.28f;
        public float stampShake = 14f;
        public float confettiTime = 1.1f;
        public float confettiReach = 560f;
        public float confettiFall = 620f;
        public float confettiSpin = 540f;

        private static UIMotionSO _loaded;

        /// <summary>The project's asset, or the values written above when there is none.</summary>
        public static UIMotionSO Load()
        {
            if (_loaded == null) _loaded = Resources.Load<UIMotionSO>(ResourcePath);
            if (_loaded == null) { _loaded = CreateInstance<UIMotionSO>(); _loaded.hideFlags = HideFlags.HideAndDontSave; }
            return _loaded;
        }
    }
}
