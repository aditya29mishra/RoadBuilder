using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI
{
    /// <summary>Home (hero screen, Clear Sky look over the live world): one big RACE, round picture buttons, coins and the level bar. Rewards of the last run come as one popup.</summary>
    public class HomeScreen : AnimatedScreen
    {
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private Button playButton;
        [SerializeField] private Button garageButton;
        [SerializeField] private Button worldsButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button calendarButton;
        [SerializeField] private GameObject calendarDot;
        [SerializeField] private Button shopButton;
        [Header("Today's challenge")]
        [SerializeField] private Button challengeButton;
        [SerializeField] private TMP_Text challengeCoins;
        [SerializeField] private GameObject challengeReward;
        [SerializeField] private GameObject challengeTick;
        [Header("Level bar (a tap shows how far it is to the gift)")]
        [SerializeField] private Button levelButton;
        [SerializeField] private RectTransform levelFill;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text nextLevelText;
        [SerializeField] private GameObject levelBubble;
        [SerializeField] private TMP_Text levelMetres;
        [SerializeField] private TMP_Text levelGift;
        [Header("Exit (Android Back on Home)")]
        [SerializeField] private TMP_Text exitHint;
        [Header("Entrance")]
        [SerializeField] private RectTransform titlePlate;
        [SerializeField] private RectTransform[] popIns;

        [Header("Motion (wired by MotionPrefabBuilder)")]
        [Tooltip("The picture of the Play button; the button itself never moves, so its hit area stays put. Last in Pop Ins.")]
        [SerializeField] private RectTransform playFace;
        [SerializeField] private RectTransform logoSparkle;
        [SerializeField] private RectTransform coinIcon;
        [SerializeField] private RectTransform gearIcon;

        private readonly List<Tween> _tweens = new List<Tween>();
        private Tween _breathe, _life, _sparkle;
        private Coroutine _entrance;
        private Vector2 _titleRest;
        private Vector3[] _popRest = System.Array.Empty<Vector3>();
        private bool _entering, _introRuns, _visibleSent;
        private int _sparkleSpot;
        private int _lastCoins = -1;          // kept while Home is closed, so coins won in a run count up on the way back

        // Back on Home: the first press shows "press back again", a second one within two seconds closes the app.
        private const float ExitWindow = 2f;
        private float _lastBackAt = -10f;
        private Tween _hintTween;

        public override bool BackCloses => true;

        public override void OnBackPressed()
        {
            if (Time.unscaledTime - _lastBackAt <= ExitWindow) { GameServices.Actions?.QuitApp(); return; }
            _lastBackAt = Time.unscaledTime;
            if (exitHint == null) return;
            _hintTween?.Kill();
            exitHint.alpha = 1f;
            exitHint.transform.parent.gameObject.SetActive(true);
            _hintTween = DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
                .AppendInterval(ExitWindow - 0.3f).Append(exitHint.DOFade(0f, 0.3f))
                .OnComplete(() => exitHint.transform.parent.gameObject.SetActive(false));
        }

        private void Awake()
        {
            playButton.onClick.AddListener(() => ScreenNav.Go(() => GameServices.Actions?.StartRace()));
            garageButton.onClick.AddListener(() => ScreenNav.Go(() => GameServices.Actions?.OpenGarage()));
            worldsButton.onClick.AddListener(() => ScreenNav.Go(() => GameServices.Actions?.OpenWorlds()));
            settingsButton.onClick.AddListener(() => { TurnGear(); Stack?.Push<SettingsScreen>(); });
            challengeButton.onClick.AddListener(() => ScreenNav.Go(() => GameServices.Actions?.StartDaily()));
            calendarButton.onClick.AddListener(() => ScreenNav.Go(() => GameServices.Actions?.OpenCalendar()));
            shopButton.onClick.AddListener(() => ScreenNav.Go(() => GameServices.Actions?.OpenShop()));
            levelButton.onClick.AddListener(ToggleLevelBubble);
        }

        public override void OnShow(object args)
        {
            _lastBackAt = -10f;
            if (exitHint != null) exitHint.transform.parent.gameObject.SetActive(false);
            levelBubble.SetActive(false);
            GameServices.Model.Changed += Refresh;
            StartEntrance();
            Refresh();
        }

        public override void OnHide()
        {
            GameServices.Model.Changed -= Refresh;
            _hintTween?.Kill(); _bubbleTween?.Kill(); _offer?.Kill();
            EndIntro();
            StopMotion();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            GameServices.Model.Changed -= Refresh;
            _introRuns = false;
            StopMotion();
        }

        // ---------------------------------------------------------------- entrance
        // The logo drops in and the pictures of the controls pop in one after another, Play last. The first time after launch the show is longer and
        // starts when the splash opens, together with the arriving car. The buttons themselves never move, so they work from the first frame.
        private void StartEntrance()
        {
            StopMotion();
            bool intro = GameServices.Model.FirstHome;
            _introRuns = intro;
            _entering = true;
            if (titlePlate != null) _titleRest = titlePlate.anchoredPosition;
            int count = popIns != null ? popIns.Length : 0;
            if (_popRest.Length != count) _popRest = new Vector3[count];
            for (int i = 0; i < count; i++) if (popIns[i] != null) _popRest[i] = popIns[i].localScale;

            var motion = UIMotionSO.Load();
            if (titlePlate != null) titlePlate.anchoredPosition = _titleRest + new Vector2(0f, intro ? motion.introLogoDrop : motion.homeLogoDrop);
            for (int i = 0; i < count; i++) if (popIns[i] != null) popIns[i].localScale = _popRest[i] * (intro ? 0f : motion.homeButtonScale);
            if (intro && !BootCard.Covers) SendVisible();
            _entrance = StartCoroutine(Entrance(motion, intro));
        }

        private IEnumerator Entrance(UIMotionSO motion, bool intro)
        {
            if (intro && BootCard.Covers)
            {
                while (BootCard.Covers) yield return null;
                SendVisible();
            }
            else { yield return null; yield return null; }       // the frame that opened the screen is a long one and would eat the first tweens
            float visibleAt = Time.realtimeSinceStartup;

            float end = intro ? motion.introLogoAt + motion.introLogoTime : motion.homeLogoTime;
            if (titlePlate != null)
                _tweens.Add(titlePlate.DOAnchorPos(_titleRest, intro ? motion.introLogoTime : motion.homeLogoTime).SetEase(Ease.OutBack)
                    .SetDelay(intro ? motion.introLogoAt : 0f).Own(gameObject));
            for (int i = 0; i < _popRest.Length; i++)
            {
                if (popIns[i] == null) continue;
                bool last = intro && popIns[i] == playFace;
                float at = last ? motion.introPlayAt : intro ? MotionMath.StaggerAt(motion.introButtonsAt, motion.introButtonGap, i) : MotionMath.StaggerAt(motion.homeButtonsAt, motion.homeButtonGap, i);
                float time = last ? motion.introPlayTime : intro ? motion.introButtonTime : motion.homeButtonTime;
                _tweens.Add(popIns[i].DOScale(_popRest[i], time).SetEase(Ease.OutBack, last ? motion.introPlayOvershoot : 1.7f).SetDelay(at).Own(gameObject));
                end = Mathf.Max(end, at + time);
            }
            yield return new WaitForSecondsRealtime(end + 0.03f);
            SettleEntrance();
            StartLife();
            while (_introRuns && Time.realtimeSinceStartup - visibleAt < motion.introSeenAt) yield return null;      // the car is still settling
            _entrance = null;
            EndIntro();
            OfferRewards(motion.rewardPopupDelay);
        }

        private void Update()
        {
            if ((_entering || _introRuns) && UIAnim.TapStarted()) SkipEntrance();
        }

        /// <summary>Any tap: everything stands at its place at once, the car too.</summary>
        private void SkipEntrance()
        {
            if (_introRuns && BootCard.Covers) return;           // nothing to skip yet: the splash is still closed
            if (_entrance != null) { StopCoroutine(_entrance); _entrance = null; }
            bool moving = _entering;
            SettleEntrance();
            EndIntro();
            if (moving) StartLife();
            OfferRewards(UIMotionSO.Load().rewardPopupAfterTap);
        }

        /// <summary>What the last run earned is handed over once, when Home stands still. The wait leaves room for a tap that is already on its way to a button.</summary>
        private void OfferRewards(float wait)
        {
            _offer?.Kill();
            if (!GameServices.Model.Rewards.Any) return;
            _offer = DOVirtual.DelayedCall(wait, () => { if (Stack != null && Stack.Top == this && !ScreenNav.Covered) Stack.Push<RewardPopup>(); }, true).SetLink(gameObject);
        }

        private Tween _offer, _bubbleTween;

        private void ToggleLevelBubble()
        {
            _bubbleTween?.Kill();
            bool open = !levelBubble.activeSelf;
            levelBubble.SetActive(open);
            if (!open) return;
            UIAnim.Punch(levelBubble.transform, 0.1f);
            _bubbleTween = DOVirtual.DelayedCall(UIMotionSO.Load().levelBubbleTime, () => levelBubble.SetActive(false), true).SetLink(gameObject);
        }

        private void SettleEntrance()
        {
            foreach (var t in _tweens) t.Kill();
            _tweens.Clear();
            if (!_entering) return;
            _entering = false;
            if (titlePlate != null) titlePlate.anchoredPosition = _titleRest;
            for (int i = 0; i < _popRest.Length; i++) if (popIns[i] != null) popIns[i].localScale = _popRest[i];
        }

        private void SendVisible()
        {
            if (_visibleSent) return;
            _visibleSent = true;
            GameServices.Actions?.HomeVisible();
        }

        private void EndIntro()
        {
            if (!_introRuns) return;
            _introRuns = false;
            GameServices.Actions?.HomeIntroSeen();
        }

        private void StopMotion()
        {
            if (_entrance != null) { StopCoroutine(_entrance); _entrance = null; }
            SettleEntrance();
            StopLife();
            if (coinsText != null) { coinsText.DOKill(); if (_lastCoins >= 0) coinsText.SetText("{0}", _lastCoins); }
            if (coinIcon != null) coinIcon.DOKill(true);
            if (gearIcon != null) { gearIcon.DOKill(); gearIcon.localRotation = Quaternion.identity; }
        }

        // ---------------------------------------------------------------- idle life: Play breathes; every few seconds the dots wiggle, then the logo sparkles
        private void StartLife()
        {
            StopLife();
            var motion = UIMotionSO.Load();
            if (playFace != null)
                _breathe = playFace.DOScale(motion.playBreatheScale, motion.playBreatheTime).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).Own(gameObject);
            _life = DOTween.Sequence().AppendInterval(motion.lifeEvery * 0.5f).AppendCallback(WiggleDots)
                .AppendInterval(motion.lifeEvery * 0.5f).AppendCallback(Sparkle).SetLoops(-1).Own(gameObject);
        }

        private void StopLife()
        {
            _breathe?.Kill(); _breathe = null;
            _life?.Kill(); _life = null;
            _sparkle?.Kill(); _sparkle = null;
            if (playFace != null) playFace.localScale = Vector3.one;
            if (logoSparkle != null) logoSparkle.gameObject.SetActive(false);
            RestDot(calendarDot);
        }

        private static void RestDot(GameObject dot)
        {
            if (dot == null) return;
            dot.transform.DOKill();
            dot.transform.localRotation = Quaternion.identity;
        }

        private void WiggleDots() { Wiggle(calendarDot); }

        private static void Wiggle(GameObject dot)
        {
            if (dot == null || !dot.activeInHierarchy) return;
            var motion = UIMotionSO.Load();
            RestDot(dot);
            dot.transform.DOPunchRotation(new Vector3(0f, 0f, motion.dotWiggleDegrees), motion.dotWiggleTime, 7, 0.6f).SetUpdate(true).SetLink(dot);
        }

        private void Sparkle()
        {
            var motion = UIMotionSO.Load();
            if (logoSparkle == null || titlePlate == null || motion.sparkleSpots.Length == 0) return;
            _sparkle?.Kill();
            logoSparkle.anchoredPosition = Vector2.Scale(motion.sparkleSpots[_sparkleSpot++ % motion.sparkleSpots.Length], titlePlate.rect.size);
            logoSparkle.localScale = Vector3.zero;
            logoSparkle.localRotation = Quaternion.identity;
            logoSparkle.gameObject.SetActive(true);
            _sparkle = DOTween.Sequence()
                .Append(logoSparkle.DOScale(1f, motion.sparkleTime * 0.4f).SetEase(Ease.OutBack))
                .Append(logoSparkle.DOScale(0f, motion.sparkleTime * 0.6f).SetEase(Ease.InQuad))
                .Insert(0f, logoSparkle.DOLocalRotate(new Vector3(0f, 0f, -90f), motion.sparkleTime).SetEase(Ease.Linear))
                .Own(gameObject).OnComplete(() => logoSparkle.gameObject.SetActive(false));
        }

        private void TurnGear()
        {
            if (gearIcon == null) return;
            gearIcon.DOKill();
            gearIcon.localRotation = Quaternion.identity;
            gearIcon.DOLocalRotate(new Vector3(0f, 0f, -360f), UIMotionSO.Load().gearTurnTime, RotateMode.FastBeyond360).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(gameObject);
        }

        private void ShowCoins(int coins)
        {
            if (coins == _lastCoins) return;
            int from = _lastCoins; _lastCoins = coins;
            coinsText.DOKill();
            if (from < 0 || coins < from)
            {
                coinsText.SetText("{0}", coins);
                if (from >= 0) UIAnim.Punch(coinIcon != null ? coinIcon : coinsText.transform.parent, 0.1f);
                return;
            }
            var motion = UIMotionSO.Load();
            float wait = _entering ? motion.coinCountDelay : 0f;
            UIAnim.CountUp(coinsText, from, coins, motion.coinCountTime).SetDelay(wait);
            var icon = coinIcon != null ? coinIcon : coinsText.transform.parent;
            icon.DOKill(true);
            icon.DOPunchScale(Vector3.one * motion.coinIconPop, 0.4f, 5, 0.6f).SetDelay(wait).SetUpdate(true).SetLink(gameObject);
        }

        private void Refresh()
        {
            var m = GameServices.Model;
            ShowCoins(m.Coins);
            calendarDot.SetActive(m.CalendarWaiting);
            challengeButton.gameObject.SetActive(m.DailyChallengeOn);
            challengeReward.SetActive(!m.DailyChallengeClaimed);
            challengeTick.SetActive(m.DailyChallengeClaimed);
            challengeCoins.SetText("{0}", m.DailyChallengeCoins);
            levelText.SetText("{0}", m.Level);
            nextLevelText.SetText("{0}", m.Level + 1);
            levelFill.anchorMax = new Vector2(m.Level01, 1f);
            levelFill.gameObject.SetActive(m.Level01 > 0.02f);
            levelMetres.SetText("{0} / {1} m", m.LevelMetres - m.LevelFrom, m.LevelTo - m.LevelFrom);
            levelGift.SetText("+{0}", m.LevelGiftCoins);
        }
    }
}
