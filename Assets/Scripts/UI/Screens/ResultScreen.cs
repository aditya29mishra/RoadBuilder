using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI
{
    /// <summary>
    /// End of a run, told with pictures: stars, the distance, the car driving along the way to the flag of the best distance, and the coins it brought.
    /// PLAY AGAIN is the one big button.
    /// </summary>
    public class ResultScreen : AnimatedScreen
    {
        [SerializeField] private TMP_Text distanceText;
        [SerializeField] private TMP_Text coinsWonText;
        [SerializeField] private TMP_Text gemsText;
        [SerializeField] private GameObject gemsGroup;
        [SerializeField] private Image[] stars = new Image[3];
        [Header("The way: start on the left, flag at the best distance")]
        [SerializeField] private RectTransform wayFill;
        [SerializeField] private RectTransform wayCar;
        [SerializeField] private Image wayCarImage;
        [SerializeField] private RectTransform wayFlag;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button menuButton;
        [Header("Optional rewarded offers (never mid-run)")]
        [SerializeField] private Button doubleButton;
        [SerializeField] private Button reviveButton;

        [Header("Motion (wired by MotionPrefabBuilder)")]
        [SerializeField] private CanvasGroup veil;
        [SerializeField] private CanvasGroup panel;
        [SerializeField] private CanvasGroup recordStamp;
        [SerializeField] private ConfettiBurst confetti;

        private Tween _show;
        private Vector2 _panelRest;
        private float _shownAt;
        private int _metres, _coins, _shownMetres, _shownCoins, _stars;
        private float _wayMetres = 1f;
        private bool _showing;

        private void Awake()
        {
            retryButton.onClick.AddListener(() => { FinishShow(); GameServices.Actions?.StartRace(); });      // straight into the run: no wipe
            menuButton.onClick.AddListener(GoHome);
            if (doubleButton != null) doubleButton.onClick.AddListener(() => Watch(AdPlacement.DoubleCoins));
            if (reviveButton != null) reviveButton.onClick.AddListener(() => Watch(AdPlacement.Revive));
        }

        public override void OnBackPressed() { GoHome(); }

        private void GoHome() { FinishShow(); ScreenNav.Go(() => { if (GameServices.Model.Screen == ScreenState.GameOver) GameServices.Actions?.GoHome(); }); }      // a revive may have started a run behind the wipe
        private void Watch(AdPlacement offer) { FinishShow(); GameServices.Actions?.WatchOffer(offer); }

        public override void OnHide() { FinishShow(); wayCarImage.enabled = false; GameServices.Model.Changed -= RefreshOffers; }

        // The buttons stand at their place from the first frame: no entrance for the whole screen, only for the panels behind them.
        public override void PlayIn(Action done) { SnapIn(done); }

        protected override void OnDisable()
        {
            base.OnDisable();
            FinishShow();
            GameServices.Model.Changed -= RefreshOffers;
        }

        private void RefreshOffers()
        {
            var m = GameServices.Model;
            var r = m.LastRun;
            _coins = r.coinsWon;
            if (!_showing) coinsWonText.SetText("+{0}", _coins);
            if (doubleButton != null) doubleButton.gameObject.SetActive(m.OfferDouble);
            if (reviveButton != null) reviveButton.gameObject.SetActive(m.OfferRevive);
        }

        public override void OnShow(object args)
        {
            FinishShow();
            GameServices.Model.Changed += RefreshOffers;
            RefreshOffers();
            var r = GameServices.Model.LastRun;
            gemsGroup.SetActive(r.gems > 0);
            gemsText.SetText("+{0}", r.gems);
            _metres = Mathf.FloorToInt(r.distance);
            _stars = r.stars;
            // The way is as long as the better of the two distances, with a little room behind it.
            _wayMetres = Mathf.Max(1f, Mathf.Max(r.distance, r.bestBefore) * WayRoom);
            wayFlag.gameObject.SetActive(r.bestBefore >= 1f);
            wayFlag.anchorMin = wayFlag.anchorMax = new Vector2(Mathf.Clamp01(r.bestBefore / _wayMetres), 0.5f);
            wayCarImage.sprite = AssetCatalog.Load()?.Find(GameServices.Model.SelectedVehicleId)?.PreviewFor(ThemeArtStyles.For(GameServices.Model.World));
            wayCarImage.enabled = wayCarImage.sprite != null;
            var theme = UIThemeManager.Current;
            for (int i = 0; i < stars.Length; i++) stars[i].sprite = theme.GetSprite(i < _stars ? SpriteSlot.SkyIconStar : SpriteSlot.SkyIconStarOff);
            StartShow(r.newBest);
        }

        private const float WayRoom = 1.06f;

        // ---------------------------------------------------------------- the show: the car drives to its distance, the stars pop, the coins count up, record stamp
        private void Update()
        {
            if (_showing && Time.unscaledTime - _shownAt > UIMotionSO.Load().resultTapSkipAfter && UIAnim.TapStarted()) FinishShow();
        }

        private void StartShow(bool record)
        {
            var motion = UIMotionSO.Load();
            _showing = true; _shownAt = Time.unscaledTime;
            var show = DOTween.Sequence();

            if (veil != null) { veil.alpha = 0f; show.Insert(0f, veil.DOFade(1f, motion.resultVeilTime)); }
            if (panel != null) _panelRest = SlideIn(show, panel, 0f, motion);

            PopIn(show, distanceText.transform, motion.resultDistanceAt, motion);
            PopIn(show, coinsWonText.transform.parent, motion.resultCoinsAt, motion);
            PopIn(show, gemsGroup.transform, motion.resultGemsAt, motion);
            for (int i = 0; i < stars.Length; i++) PopIn(show, stars[i].transform, motion.resultStarsAt + i * motion.resultStarGap, motion);

            SetMetres(0); SetCoins(0);
            float drive = BringCar(show, motion);
            if (_metres > 0) show.Insert(drive, DOTween.To(() => _shownMetres, SetMetres, _metres, MotionMath.CountTime(_metres, motion.metresPerSecond, motion.countMin, motion.countMax)).SetEase(Ease.OutQuad));
            if (_coins > 0) show.Insert(motion.resultCoinsAt, DOTween.To(() => _shownCoins, SetCoins, _coins, MotionMath.CountTime(_coins, motion.coinsPerSecond, motion.countMin, motion.countMax)).SetEase(Ease.OutQuad));
            if (recordStamp != null) recordStamp.gameObject.SetActive(record);
            if (record && recordStamp != null)
            {
                recordStamp.alpha = 0f;
                recordStamp.transform.localScale = Vector3.one * motion.stampScaleFrom;
                show.Insert(motion.stampAt, recordStamp.DOFade(1f, motion.stampTime * 0.6f));
                show.Insert(motion.stampAt, recordStamp.transform.DOScale(1f, motion.stampTime).SetEase(Ease.InQuad));
                float hit = motion.stampAt + motion.stampTime;
                show.InsertCallback(hit, OnStampHit);
                show.InsertCallback(hit + Mathf.Max(motion.stampShakeTime, motion.confettiTime), Nothing);       // the show ends after the shake and the confetti
            }

            _show = show.Own(gameObject).OnComplete(FinishShow);
        }

        /// <summary>The played car leaves the world and flies onto the start of the way, so there is only one car to see. Returns when it can start driving.</summary>
        private float BringCar(Sequence show, UIMotionSO motion)
        {
            if (!wayCarImage.enabled || GameServices.Actions == null || !GameServices.Actions.PickUpCar(out var at)) return motion.resultDistanceAt;
            var canvas = wayCar.GetComponentInParent<Canvas>().rootCanvas; var full = ((RectTransform)canvas.transform).rect; float unit = wayCar.lossyScale.x / canvas.transform.lossyScale.x;
            Vector3 from = canvas.transform.TransformPoint(new Vector3((at.middle.x - 0.5f) * full.width, (at.middle.y - 0.5f) * full.height, 0f));
            float size = Mathf.Clamp(at.width01 * full.width / Mathf.Max(1f, wayCar.rect.width * unit), 0.5f, 4f), tilt = Mathf.DeltaAngle(0f, at.angle);
            var rest = wayCar.anchoredPosition; float arc = motion.resultCarArc * canvas.transform.lossyScale.y;
            _carRest = rest; _carFlies = true;
            void Pose(float t)
            {
                wayCar.anchoredPosition = rest;                                  // the panel is still sliding in: aim at where the place is now
                Vector3 to = wayCar.position;
                wayCar.position = Vector3.Lerp(from, to, t) + Vector3.up * (arc * 4f * t * (1f - t));
                wayCar.localScale = Vector3.one * Mathf.Lerp(size, 1f, t);
                wayCar.localRotation = Quaternion.Euler(0f, 0f, tilt * (1f - t));
            }
            Pose(0f);
            show.Insert(0f, DOVirtual.Float(0f, 1f, motion.resultCarFly, Pose).SetEase(Ease.InOutSine));
            show.InsertCallback(motion.resultCarFly, () => { LandCar(); wayCar.DOPunchScale(new Vector3(0.12f, -0.18f, 0f), 0.22f, 6, 0.6f).SetUpdate(true).SetLink(wayCar.gameObject); });
            return motion.resultCarFly + 0.05f;
        }

        private Vector2 _carRest; private bool _carFlies;
        private void LandCar()
        {
            if (!_carFlies) return;
            _carFlies = false; wayCar.DOKill();
            wayCar.anchoredPosition = _carRest; wayCar.localScale = Vector3.one; wayCar.localRotation = Quaternion.identity;
        }

        private static readonly TweenCallback Nothing = () => { };

        /// <summary>Puts the group at its start pose, adds its slide to the show and returns its rest place.</summary>
        private static Vector2 SlideIn(Sequence show, CanvasGroup group, float at, UIMotionSO motion)
        {
            var rt = (RectTransform)group.transform; var rest = rt.anchoredPosition;
            group.alpha = 0f;
            rt.anchoredPosition = rest + new Vector2(0f, -motion.resultPanelSlide);
            show.Insert(at, group.DOFade(1f, motion.resultPanelFade));
            show.Insert(at, rt.DOAnchorPos(rest, motion.resultPanelTime).SetEase(Ease.OutCubic));
            return rest;
        }

        private static void PopIn(Sequence show, Transform part, float at, UIMotionSO motion)
        {
            part.localScale = Vector3.zero;
            show.Insert(at, part.DOScale(1f, motion.resultPopTime).SetEase(Ease.OutBack));
        }

        private void OnStampHit()
        {
            var motion = UIMotionSO.Load();
            if (panel != null) ((RectTransform)panel.transform).DOShakeAnchorPos(motion.stampShakeTime, motion.stampShake, 18, 90f).SetUpdate(true).SetLink(gameObject);
            if (confetti != null) confetti.Play();
        }

        private void SetMetres(int value)
        {
            _shownMetres = value; distanceText.SetText("{0} m", value);
            float share = Mathf.Clamp01(value / _wayMetres);
            wayFill.anchorMax = new Vector2(share, 1f); wayFill.gameObject.SetActive(share > 0.01f);
            wayCar.anchorMin = wayCar.anchorMax = new Vector2(share, 0.5f);
        }
        private void SetCoins(int value) { _shownCoins = value; coinsWonText.SetText("+{0}", value); }

        /// <summary>Everything at its final state, now: the end of the show, any button, a later tap, or the screen closing.</summary>
        private void FinishShow()
        {
            if (!_showing) return;
            _showing = false;
            _show?.Kill(); _show = null;
            if (veil != null) veil.alpha = 1f;
            if (panel != null) Settle(panel, _panelRest);
            distanceText.transform.localScale = coinsWonText.transform.parent.localScale = gemsGroup.transform.localScale = Vector3.one;
            foreach (var star in stars) star.transform.localScale = Vector3.one;
            LandCar(); wayCar.DOKill(true);
            SetMetres(_metres); SetCoins(_coins);
            if (confetti != null) confetti.Stop();
            if (recordStamp == null) return;
            recordStamp.gameObject.SetActive(GameServices.Model.LastRun.newBest);
            recordStamp.alpha = 1f;
            recordStamp.transform.localScale = Vector3.one;
        }

        private static void Settle(CanvasGroup group, Vector2 rest)
        {
            group.transform.DOKill();
            group.alpha = 1f;
            ((RectTransform)group.transform).anchoredPosition = rest;
        }
    }
}
