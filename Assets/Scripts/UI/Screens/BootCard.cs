using System.Collections;
using UnityEngine;

namespace RoadBuilderGame.UI
{
    /// <summary>
    /// The splash is a piece of the game: the car skids in, the Road-Eater bites the road apart behind it, the brush paints the way ahead and the logo slams down.
    /// The game loads underneath. The scene shows for a short minimum time (UIMotion.bootMinShow) and goes on moving for as long as the loading takes; then the car
    /// races off and the card fades. It has no raycaster, so it can never take a tap. Positions are canvas units on a 1920 x 1080 stage; nothing is allocated per frame.
    /// </summary>
    public class BootCard : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform stage, background, dragon, car, brush, logo;
        [SerializeField] private RectTransform[] chunks;
        [SerializeField] private CanvasGroup[] puffs;

        private const float LongestStep = 0.05f, LongestFrame = 1f;
        private const float BiteAt = 0.8f, BiteEvery = 1.25f;
        private static readonly Vector2 Mouth = new Vector2(-520f, -150f), RearWheel = new Vector2(-240f, -370f);

        private AsyncOperation _load;
        private float _age, _clock, _loadedAt = -1f;      // counted in frames shown, so time in the background does not use up the safety limits
        private int _readyFrames;
        private bool _ready, _leaving;
        private Vector2 _dragonHome, _carHome, _brushHome, _logoHome;
        private RectTransform[] _puffRects;

        /// <summary>True while a splash hides the game. It turns false at the moment the card starts to open; Home waits for that with its first entrance.</summary>
        public static bool Covers { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { Covers = false; }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            _dragonHome = dragon.anchoredPosition; _carHome = car.anchoredPosition; _brushHome = brush.anchoredPosition; _logoHome = logo.anchoredPosition;
            _puffRects = new RectTransform[puffs.Length];
            for (int i = 0; i < puffs.Length; i++) _puffRects[i] = (RectTransform)puffs[i].transform;
            Pose(0f, 0f);
        }

        private void OnEnable() { Covers = !_leaving; Bootstrap.Loading += OnLoading; UIFlow.FirstScreenShown += OnReady; }
        private void OnDisable() { Covers = false; Bootstrap.Loading -= OnLoading; UIFlow.FirstScreenShown -= OnReady; }

        private void OnLoading(AsyncOperation load) { _load = load; }
        private void OnReady() { _ready = true; }

        private void Update()
        {
            if (_leaving) return;
            var motion = UIMotionSO.Load();
            _age += Mathf.Min(Time.unscaledDeltaTime, LongestFrame);
            _clock += Mathf.Min(Time.unscaledDeltaTime, LongestStep);      // a loading hitch pauses the scene instead of skipping part of it
            if (_loadedAt < 0f && _load != null && _load.isDone) _loadedAt = _age;
            Pose(_clock, 0f);

            // Two frames of grace: the frame that built Home is a long one and would eat the fade.
            bool homeIsUp = _ready && ++_readyFrames > 2 && _clock >= motion.bootMinShow;
            bool gaveUp = (_loadedAt >= 0f && _age - _loadedAt > motion.bootReadyTimeout) || _age > motion.bootTimeout;
            if (homeIsUp || gaveUp) { _leaving = true; StartCoroutine(Leave(motion.bootLeave)); }
        }

        private IEnumerator Leave(float seconds)
        {
            for (float t = 0f; t < seconds; t += Mathf.Min(Time.unscaledDeltaTime, LongestStep))
            {
                float k = t / seconds;
                _clock += Mathf.Min(Time.unscaledDeltaTime, LongestStep);
                Pose(_clock, k);
                if (k > 0.5f) Covers = false;
                group.alpha = 1f - Mathf.Clamp01((k - 0.5f) / 0.5f);
                yield return null;
            }
            Destroy(gameObject);
        }

        /// <summary>The whole scene at one moment. <paramref name="leave"/> runs 0..1 while the card goes.</summary>
        private void Pose(float t, float leave)
        {
            // One bite: the head darts forward and snaps back. 1 at the bite, 0 between bites.
            float since = t - BiteAt, beat = since < -0.15f ? 1f : Mathf.Repeat(since + 0.15f, BiteEvery) - 0.15f;
            float lunge = Mathf.Exp(-beat * beat * (beat < 0f ? 160f : 26f));
            float shake = since < 0f || beat < 0f ? 0f : Mathf.Exp(-beat * 9f) * (since < BiteEvery ? 16f : 7f);

            float zoom = 1.04f + 0.08f * (1f - Out(t / 2.4f));
            background.localScale = Vector3.one * zoom;
            stage.anchoredPosition = new Vector2(Mathf.Sin(t * 71f), Mathf.Cos(t * 83f)) * shake;

            float drive = OutBack(t / 0.7f, 1.2f), away = leave * leave;
            car.anchoredPosition = _carHome + new Vector2(-1500f, -260f) * (1f - drive) + new Vector2(1900f, 620f) * away + new Vector2(Mathf.Sin(t * 5.1f) * 8f, Mathf.Abs(Mathf.Sin(t * 11f)) * 9f);
            car.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(t * 7.3f) * 1.3f + lunge * 2.5f - 5f * (1f - drive));

            float come = OutBack((t - 0.3f) / 0.5f, 1.1f);
            dragon.anchoredPosition = _dragonHome + new Vector2(-1000f, 120f) * (1f - come) + new Vector2(80f, -18f) * lunge + new Vector2(-900f * away, Mathf.Sin(t * 2.6f) * 10f);
            dragon.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(t * 2.1f) * 1.5f - 6f * lunge);
            dragon.localScale = Vector3.one * (1f + 0.05f * lunge);

            float paint = Out((t - 0.1f) / 0.8f);
            brush.anchoredPosition = _brushHome + new Vector2(-1100f, -480f) * (1f - paint) + new Vector2(500f, 500f) * away + new Vector2(Mathf.Sin(t * 6.5f) * 16f, Mathf.Cos(t * 6.5f) * 12f);
            brush.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(t * 6.5f + 0.8f) * 5f);

            float slam = Mathf.Clamp01((t - 0.95f) / 0.45f), pop = OutBack(slam, 2.2f);
            logo.anchoredPosition = _logoHome + new Vector2(0f, 300f * (1f - Out(slam)));
            logo.localScale = Vector3.one * (Mathf.Max(0f, slam <= 0f ? 0f : 0.4f + 0.6f * pop) * (1f + 0.012f * Mathf.Sin(t * 3f)));

            // The bitten road: every piece flies out of the mouth on its own arc, again after every bite.
            bool flying = since >= 0f;
            float air = flying ? Mathf.Repeat(since, BiteEvery) : 0f;
            for (int i = 0; i < chunks.Length; i++)
            {
                var c = chunks[i];
                float spread = chunks.Length > 1 ? i / (chunks.Length - 1f) : 0f;
                var speed = new Vector2(Mathf.Lerp(-820f, 460f, spread), 170f + 240f * Mathf.Abs(Mathf.Sin(i * 2.3f + 0.7f)));
                c.anchoredPosition = Mouth + speed * air + new Vector2(0f, -1000f * air * air);
                c.localEulerAngles = new Vector3(0f, 0f, (i % 2 == 0 ? 260f : -320f) * air + i * 40f);
                c.localScale = Vector3.one * (flying ? Mathf.Clamp01(air * 9f) * (0.6f + 0.18f * (i % 3)) * (1f + 0.5f * air) : 0f);
            }

            for (int i = 0; i < puffs.Length; i++)
            {
                float p = Mathf.Repeat(t / 0.8f + i / (float)puffs.Length, 1f);
                puffs[i].alpha = drive < 0.05f ? 0f : Mathf.Sin(Mathf.Sqrt(p) * Mathf.PI) * 0.95f;
                _puffRects[i].anchoredPosition = RearWheel + (car.anchoredPosition - _carHome) * 0.85f + new Vector2(-420f * p, 90f * p + 20f * (i % 2));
                _puffRects[i].localScale = Vector3.one * (0.45f + 0.9f * p);
            }
        }

        private static float Out(float x) { x = 1f - Mathf.Clamp01(x); return 1f - x * x * x; }
        private static float OutBack(float x, float s) { x = Mathf.Clamp01(x) - 1f; return x * x * ((s + 1f) * x + s) + 1f; }
    }
}
