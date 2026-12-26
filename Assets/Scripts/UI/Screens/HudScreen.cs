using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI
{
    /// <summary>In-run HUD: distance, speed, coins, lives, ink and the boost button. Never covers the drawing area.</summary>
    public class HudScreen : AnimatedScreen
    {
        [SerializeField] private TMP_Text distanceText;
        [SerializeField] private TMP_Text speedText;
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private Image[] hearts;
        [SerializeField] private RectTransform inkBar;
        [SerializeField] private RectTransform inkFill;
        [SerializeField] private TMP_Text inkLabel;
        [SerializeField] private Button boostButton;
        [SerializeField] private RectTransform needle;
        [Header("Boost, combo, power-ups")]
        [SerializeField] private RectTransform boostMeter;
        [SerializeField] private TMP_Text boostCostText;
        [SerializeField] private TMP_Text comboText;
        [SerializeField] private TMP_Text powerText;
        [SerializeField] private TMP_Text toastText;
        [SerializeField] private TMP_Text gemsText;
        [SerializeField] private float gaugeMaxKmh = 80f;
        [Header("Stage event warning (S1 banner, S2 sign, S3 edge flash)")]
        [SerializeField] private TMP_Text stageBanner;
        [SerializeField] private Image stageBannerIcon;      // surface tutorial icon under the banner text (SurfaceBehaviourLibrary.Icon)
        [SerializeField] private RectTransform stageSign;
        [SerializeField] private TMP_Text stageSignName;
        [SerializeField] private TMP_Text stageSignMetres;
        [SerializeField] private Image edgeFlashLeft;
        [SerializeField] private Image edgeFlashRight;
        [Header("Pause")]
        [SerializeField] private Button pauseButton;

        [Header("Motion (wired by MotionPrefabBuilder)")]
        [Tooltip("READY and GO!, straight on the world.")]
        [SerializeField] private TMP_Text startWord;
        [Tooltip("Pictures that slide in from the nearest edge. Never a button itself: its hit area must not move.")]
        [SerializeField] private RectTransform[] slideIns;
        [Tooltip("The plate of the boost button when it is separate from the button.")]
        [SerializeField] private Image boostFace;

        private Vector2[] _slideRest = System.Array.Empty<Vector2>();
        private float[] _slideFrom = System.Array.Empty<float>();
        private bool _sliding, _starting, _readyShown;
        private float _slide, _startUntil;
        private Tween _slideTween, _wordTween;

        private const float LowInk = 0.2f;

        private int _distance = -1, _speed = -1, _coins = -1, _lives = -1, _inkPercent = -1;
        private bool _lowPulse;
        private int _boostPercent = -1, _boostCost = -2, _multiplier = -1, _combo = -1, _gems = -1, _toastId;
        private bool _boostReady, _boostReadyKnown;
        private string _power;
        private Tween _toastTween;
        private int _bannerId, _flashId, _signMetres = -1;
        private bool _signShown, _signActive;
        private string _signName;
        private Tween _bannerTween, _flashTween;
        private bool _bannerShown;
        private float _bannerHideAt, _pauseStartedAt;
        private const float BannerLifeS = 0.22f + 1.1f + 0.3f + 0.1f;     // pop + hold + fade; the tween normally ends first, this is the safety net for a stale banner/icon (QA11 B1)
        private const float FlashPeakAlpha = 0.28f, FlashRampInS = 0.35f, FlashOutS = 0.75f;

        // Android Back during a run opens the pause popup instead of leaving.
        public override bool BackCloses => true;
        public override void OnBackPressed() { GameServices.Actions?.PauseRun(); }

        private void Awake()
        {
            foreach (var t in GetComponentsInChildren<TMP_Text>(true)) if (t.overflowMode == TextOverflowModes.Ellipsis) t.overflowMode = TextOverflowModes.Truncate;   // LilitaOne SDF lacks U+2026
            _boostLabels = boostButton.GetComponentsInChildren<TMP_Text>(true);
            boostButton.onClick.AddListener(() => GameServices.Actions?.Boost());
            var hazardHud = Resources.Load<HazardHudView>("UI/HazardHud"); if (hazardHud != null) Instantiate(hazardHud, transform, false);      // boss meter, vignette and announcer subtitle (gap list B)
            if (pauseButton != null) pauseButton.onClick.AddListener(() => GameServices.Actions?.PauseRun());
        }

        public override void OnShow(object args)
        {
            _distance = _speed = _coins = _lives = _inkPercent = -1;
            _boostPercent = -1; _boostCost = -2; _multiplier = _combo = _gems = -1; _boostReadyKnown = false; _power = null;
            _toastId = GameServices.Model.ToastId;
            _flashId = GameServices.Model.StageFlashId;
            _signShown = false; _signActive = false; _signMetres = -1; _signName = null;
            if (stageBanner != null) stageBanner.alpha = 0f;
            if (stageBannerIcon != null) stageBannerIcon.gameObject.SetActive(false);
            _bannerShown = false;
            if (stageSign != null) stageSign.gameObject.SetActive(false);
            foreach (var t in new[] { stageBanner, toastText, comboText, powerText, startWord }) OutlineOverWorld(t);
            SetupFlashOverlay();
            SetFlashAlpha(0f);
            if (toastText != null) toastText.alpha = 0f;
            if (_lowPulse) { UIAnim.StopPulse(inkBar); _lowPulse = false; }
            GameServices.Model.HudChanged += Refresh;
            GameServices.Model.PausedChanged += OnPausedChanged;
            // From here to the end of GO! the middle of the screen belongs to the start words; a banner raised meanwhile waits (see RefreshStage).
            _starting = startWord != null; _readyShown = false; _startUntil = Time.unscaledTime + UIMotionSO.Load().readyGrace;
            if (startWord != null) startWord.alpha = 0f;
            StartSlide();
            Refresh();
        }

        // ---------------------------------------------------------------- race start
        private void StartSlide()
        {
            EndSlide();
            int count = slideIns != null ? slideIns.Length : 0;
            if (count == 0) return;
            var motion = UIMotionSO.Load();
            if (_slideRest.Length != count) { _slideRest = new Vector2[count]; _slideFrom = new float[count]; }
            for (int i = 0; i < count; i++)
            {
                _slideRest[i] = slideIns[i].anchoredPosition;
                _slideFrom[i] = transform.InverseTransformPoint(slideIns[i].position).y > 0f ? motion.hudSlideDistance : -motion.hudSlideDistance;
            }
            _sliding = true;
            SetSlide(0f);
            // The frame that builds the run is a long one: a short delay keeps it from eating the slide.
            _slideTween = DOTween.To(() => _slide, SetSlide, 1f, motion.hudSlideTime).SetEase(Ease.OutCubic).SetDelay(0.05f).Own(gameObject).OnComplete(EndSlide);
        }

        private void SetSlide(float share)
        {
            _slide = share;
            for (int i = 0; i < slideIns.Length; i++) slideIns[i].anchoredPosition = _slideRest[i] + new Vector2(0f, _slideFrom[i] * (1f - share));
        }

        private void EndSlide()
        {
            _slideTween?.Kill(); _slideTween = null;
            if (_sliding) SetSlide(1f);
            _sliding = false;
        }

        /// <summary>The car is held for this many seconds: READY stays until GO!.</summary>
        public void ShowReady(float seconds)
        {
            if (startWord == null) return;
            var motion = UIMotionSO.Load();
            _readyShown = _starting = true; _startUntil = Time.unscaledTime + seconds + motion.readyGrace;
            Word("READY", 0.5f);
            _wordTween = DOTween.Sequence()
                .Append(startWord.transform.DOScale(1f, motion.readyPopTime).SetEase(Ease.OutBack))
                .AppendInterval(seconds + motion.readyGrace)
                .Append(startWord.DOFade(0f, motion.goFade))
                .Own(gameObject).OnComplete(EndStart);
        }

        /// <summary>The car is let go. The sound belongs to the game layer.</summary>
        public void ShowGo()
        {
            if (startWord == null) return;
            var motion = UIMotionSO.Load();
            float hold = _readyShown ? motion.goHold : motion.goHoldRetry;
            _starting = true; _startUntil = Time.unscaledTime + motion.goPopTime + hold + motion.goFade + 0.2f;
            Word("GO!", motion.goScaleFrom);
            _wordTween = DOTween.Sequence()
                .Append(startWord.transform.DOScale(1f, motion.goPopTime).SetEase(Ease.OutCubic))
                .AppendInterval(hold)
                .Append(startWord.DOFade(0f, motion.goFade))
                .Own(gameObject).OnComplete(EndStart);
        }

        private void Word(string word, float scale)
        {
            _wordTween?.Kill();
            startWord.SetText(word);
            startWord.alpha = 1f;
            startWord.transform.localScale = Vector3.one * scale;
        }

        private void EndStart()
        {
            _wordTween?.Kill(); _wordTween = null;
            _starting = false;
            if (startWord != null) { startWord.alpha = 0f; startWord.transform.localScale = Vector3.one; }
        }

        public override void OnHide()
        {
            KillToast(); KillStageTweens(); EndSlide(); EndStart();
            _bannerId = GameServices.Model.StageBannerId;        // only a banner raised after this one is news for the next run
            GameServices.Model.HudChanged -= Refresh;
            GameServices.Model.PausedChanged -= OnPausedChanged;
            if (_lowPulse) { UIAnim.StopPulse(inkBar); _lowPulse = false; }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            KillToast(); KillStageTweens(); EndSlide(); EndStart();
            GameServices.Model.HudChanged -= Refresh;
            GameServices.Model.PausedChanged -= OnPausedChanged;
        }

        // The warning banner, edge flash and toast are unscaled tweens, so a pause would let them run out unseen. Hold them while paused:
        // a pause during a warning never shortens what the player gets to read (stage brief F0).
        private void OnPausedChanged()
        {
            bool paused = GameServices.Model.Paused;
            if (paused) _pauseStartedAt = Time.unscaledTime;
            else
            {
                float away = Time.unscaledTime - _pauseStartedAt;
                if (_bannerShown) _bannerHideAt += away;
                _startUntil += away;
            }
            SetTweenPaused(_wordTween, paused); SetTweenPaused(_bannerTween, paused); SetTweenPaused(_flashTween, paused); SetTweenPaused(_toastTween, paused);
        }

        private static void SetTweenPaused(Tween t, bool paused)
        {
            if (t == null || !t.IsActive()) return;
            if (paused) t.Pause(); else t.Play();
        }

        // Runs every frame while playing, so it only touches a label when its value actually changed.
        private void Refresh()
        {
            var m = GameServices.Model;
            var theme = UIThemeManager.Current;

            int d = Mathf.FloorToInt(m.Distance);
            if (d != _distance) { _distance = d; distanceText.SetText("{0} m", d); }

            int s = Mathf.RoundToInt(m.SpeedKmh);
            if (s != _speed) { _speed = s; speedText.SetText("{0}", s); }
            // The needle sweeps 240 degrees: -120 at rest to +120 at full scale.
            if (needle != null) needle.localEulerAngles = new Vector3(0f, 0f, 120f - 240f * Mathf.Clamp01(m.SpeedKmh / gaugeMaxKmh));

            int c = m.Coins + m.SessionCoins;
            if (c != _coins)
            {
                bool gained = _coins >= 0 && c > _coins;
                _coins = c;
                coinsText.SetText("{0}", c);
                if (gained) UIAnim.Punch(coinsText.transform.parent, 0.12f);
            }

            if (m.Lives != _lives)
            {
                int previous = _lives;
                _lives = m.Lives;
                for (int i = 0; i < hearts.Length; i++)
                {
                    bool full = i < m.Lives;
                    hearts[i].sprite = theme.GetSprite(full ? SpriteSlot.SkyHeartOn : SpriteSlot.SkyHeartOff);
                    if (previous >= 0 && full != (i < previous)) UIAnim.Punch(hearts[i].transform, 0.4f);
                }
            }

            int ink = Mathf.RoundToInt(m.Ink01 * 100f);
            if (ink != _inkPercent)
            {
                _inkPercent = ink;
                inkFill.anchorMax = new Vector2(Mathf.Max(0.02f, m.Ink01), 1f);
                inkLabel.SetText("INK {0}%", ink);

                bool low = m.Ink01 < LowInk;
                if (low && !_lowPulse) { _lowPulse = true; UIAnim.StartPulse(inkBar, 1.05f); }
                else if (!low && _lowPulse) { _lowPulse = false; UIAnim.StopPulse(inkBar); }
            }

            RefreshExtras(m, theme);
            RefreshStage(m, theme);
        }

        // QA11 P2: words that sit straight on the world carry a navy outline, so contrast never depends on the sky or cloud colour behind them.
        // The outline is a saved material: a keyword switched on in code would be stripped from a phone build.
        private void OutlineOverWorld(TMP_Text t)
        {
            if (t != null && worldTextMaterial != null) t.fontSharedMaterial = worldTextMaterial;
        }

        private void HideBanner()
        {
            _bannerShown = false;
            if (_bannerTween != null && _bannerTween.IsActive()) _bannerTween.Kill(); _bannerTween = null;
            if (stageBanner != null) stageBanner.alpha = 0f;
            if (stageBannerIcon != null) stageBannerIcon.gameObject.SetActive(false);
        }

        private void KillStageTweens()
        {
            if (_bannerTween != null && _bannerTween.IsActive()) _bannerTween.Kill(); _bannerTween = null;
            if (_flashTween != null && _flashTween.IsActive()) _flashTween.Kill(); _flashTween = null;
        }

        private static Color TokenColor(UITheme theme, string token, ColorToken fallback)
        {
            return theme.GetColor(System.Enum.TryParse(token, out ColorToken t) ? t : fallback);
        }

        // QA11 P1: the two 110 px edge columns read as hard side bands. One full-screen overlay (stretched to the canvas, so it follows any camera/aspect, portrait included) with a soft ramp replaces them.
        private void SetupFlashOverlay()
        {
            if (edgeFlashLeft != null)
            {
                var r = edgeFlashLeft.rectTransform;
                r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = new Vector2(0.5f, 0.5f);
                r.offsetMin = r.offsetMax = Vector2.zero; edgeFlashLeft.raycastTarget = false;
            }
            if (edgeFlashRight != null) edgeFlashRight.gameObject.SetActive(false);
        }

        private void SetFlashAlpha(float a)
        {
            if (edgeFlashLeft != null) { var c = edgeFlashLeft.color; c.a = a; edgeFlashLeft.color = c; }
            if (edgeFlashRight != null) { var c = edgeFlashRight.color; c.a = a; edgeFlashRight.color = c; }
        }

        // The three warning signals. Each part reacts to a changed id or value only, so a quiet frame touches nothing.
        private void RefreshStage(GameModel m, UITheme theme)
        {
            if (_bannerShown && !m.Paused && Time.unscaledTime >= _bannerHideAt) HideBanner();       // expired by time: never leave text or icon stuck on screen
            if (_starting && !m.Paused && Time.unscaledTime >= _startUntil) EndStart();
            if (stageBanner != null && m.StageBannerId != _bannerId && !_starting)
            {
                _bannerId = m.StageBannerId;
                if (_bannerTween != null && _bannerTween.IsActive()) _bannerTween.Kill();
                if (string.IsNullOrEmpty(m.StageBanner)) { HideBanner(); goto afterBanner; }       // an empty banner is a clear request (event ended)
                _bannerShown = true; _bannerHideAt = Time.unscaledTime + BannerLifeS;
                stageBanner.SetText(m.StageBanner);
                stageBanner.color = TokenColor(theme, m.StageBannerTint, ColorToken.SkySun);
                stageBanner.alpha = 1f;
                stageBanner.transform.localScale = Vector3.one * 0.7f;
                var seq = DOTween.Sequence().SetUpdate(true);          // scaled-time independent: a warning never shortens under slow-mo
                seq.Append(stageBanner.transform.DOScale(1f, 0.22f).SetEase(Ease.OutBack));
                seq.AppendInterval(1.1f);
                seq.Append(stageBanner.DOFade(0f, 0.3f));
                if (stageBannerIcon != null)
                {
                    var icon = SurfaceBehaviourLibrary.Icon(m.StageBannerIcon);
                    stageBannerIcon.sprite = icon; stageBannerIcon.gameObject.SetActive(icon != null);
                    if (icon != null) { stageBannerIcon.color = Color.white; seq.Join(stageBannerIcon.DOFade(0f, 0.3f).SetDelay(0f)); }
                }
                _bannerTween = seq;
            }
            afterBanner:

            if (stageSign != null)
            {
                if (m.StageSignOn != _signShown)
                {
                    _signShown = m.StageSignOn;
                    stageSign.gameObject.SetActive(_signShown);
                    if (_signShown)
                    {
                        var img = stageSign.GetComponent<Image>();
                        if (img != null) { var c = TokenColor(theme, m.StageSignTint, ColorToken.SkySun); c.a = 0.92f; img.color = c; }
                        UIAnim.Punch(stageSign, 0.2f);
                        _signName = null; _signMetres = -1;
                        FitSign();
                    }
                }
                if (_signShown)
                {
                    if (m.StageSignName != _signName || m.StageSignActive != _signActive)
                    {
                        _signName = m.StageSignName; _signActive = m.StageSignActive;
                        stageSignName.SetText(_signName);
                        _signMetres = -1;
                    }
                    if (m.StageSignMetres != _signMetres) { _signMetres = m.StageSignMetres; stageSignMetres.SetText(_signActive ? "{0} M LEFT" : "IN {0} M", _signMetres); }
                }
            }

            if (m.StageFlashId != _flashId)
            {
                _flashId = m.StageFlashId;
                if (_flashTween != null && _flashTween.IsActive()) _flashTween.Kill();
                var col = TokenColor(theme, m.StageFlashTint, ColorToken.Danger);
                if (edgeFlashLeft != null) edgeFlashLeft.color = col;
                if (edgeFlashRight != null) edgeFlashRight.color = col;
                SetFlashAlpha(0f);
                _flashTween = DOTween.Sequence().SetUpdate(true)
                    .Append(DOVirtual.Float(0f, FlashPeakAlpha, FlashRampInS, SetFlashAlpha).SetEase(Ease.InOutSine))
                    .Append(DOVirtual.Float(FlashPeakAlpha, 0f, FlashOutS, SetFlashAlpha).SetEase(Ease.InOutSine));       // S3: soft full-screen tint, 1.1 s total
            }
        }

        /// <summary>Name on the left 60 percent, metres on the right 40 percent of a wider pill; both shrink to fit so "RO-B0" and "325 M LEFT" never overprint.</summary>
        private void FitSign()
        {
            if (_signFitted || stageSignName == null || stageSignMetres == null) return;
            _signFitted = true;
            var sd = stageSign.sizeDelta; sd.x = Mathf.Max(sd.x, 560f); stageSign.sizeDelta = sd;
            Place(stageSignName.rectTransform, 0f, 0.58f, 22f, 4f, TextAlignmentOptions.MidlineLeft);
            Place(stageSignMetres.rectTransform, 0.58f, 1f, 4f, 22f, TextAlignmentOptions.MidlineRight);
            foreach (var t in new[] { stageSignName, stageSignMetres }) { t.enableAutoSizing = true; t.fontSizeMax = 40f; t.fontSizeMin = 16f; t.overflowMode = TextOverflowModes.Truncate; t.textWrappingMode = TextWrappingModes.NoWrap; }
        }

        private static void Place(RectTransform r, float x0, float x1, float padL, float padR, TextAlignmentOptions a)
        {
            r.anchorMin = new Vector2(x0, 0f); r.anchorMax = new Vector2(x1, 1f); r.offsetMin = new Vector2(padL, 0f); r.offsetMax = new Vector2(-padR, 0f);
            r.GetComponent<TMP_Text>().alignment = a;
        }

        [SerializeField] private Material worldTextMaterial;
        private bool _signFitted;
        private TMP_Text[] _boostLabels;
        private void KillToast() { if (_toastTween != null && _toastTween.IsActive()) _toastTween.Kill(); _toastTween = null; }

        // Boost meter and price, combo, power-up timers, gems and the event toast. Each part only touches the UI when its value changed.
        private void RefreshExtras(GameModel m, UITheme theme)
        {
            int bp = Mathf.RoundToInt(m.Boost01 * 100f);
            if (bp != _boostPercent && boostMeter != null)
            {
                _boostPercent = bp;
                boostMeter.anchorMax = new Vector2(Mathf.Max(0.001f, m.Boost01), 1f);
            }
            if (boostCostText != null && m.BoostCost != _boostCost)
            {
                _boostCost = m.BoostCost;
                if (_boostCost == 0) boostCostText.SetText("FREE"); else boostCostText.SetText("{0} COINS", _boostCost);
            }
            if (!_boostReadyKnown || m.BoostReady != _boostReady)
            {
                _boostReadyKnown = true; _boostReady = m.BoostReady;
                foreach (var t in _boostLabels) t.color = theme.GetColor(_boostReady ? ColorToken.TextOnAccent : ColorToken.TextPrimary);
                var plate = boostFace != null ? boostFace : boostButton.image;
                if (plate != null) plate.sprite = theme.GetSprite(_boostReady ? SpriteSlot.SkyButtonCoral : SpriteSlot.SkyButtonOff);
            }

            if (comboText != null && (m.Multiplier != _multiplier || m.Combo != _combo))
            {
                bool grew = m.Multiplier > _multiplier && _multiplier >= 0;
                _multiplier = m.Multiplier; _combo = m.Combo;
                if (m.Combo >= 10 || m.Multiplier > 1) comboText.SetText("x{0}  COMBO {1}", m.Multiplier, m.Combo); else comboText.SetText(string.Empty);
                if (grew) UIAnim.Punch(comboText.transform, 0.3f);
            }
            if (powerText != null && m.PowerText != _power) { _power = m.PowerText; powerText.SetText(_power); }
            if (gemsText != null && m.Gems + m.SessionGems != _gems) { _gems = m.Gems + m.SessionGems; gemsText.SetText("{0}", _gems); }

            if (toastText != null && m.ToastId != _toastId)
            {
                _toastId = m.ToastId;
                KillToast();
                toastText.SetText(m.Toast);
                toastText.alpha = 1f;
                toastText.transform.localScale = Vector3.one * 0.7f;
                var seq = DOTween.Sequence().SetUpdate(true);
                seq.Append(toastText.transform.DOScale(1f, 0.22f).SetEase(Ease.OutBack));
                seq.AppendInterval(0.9f);
                seq.Append(toastText.DOFade(0f, 0.35f));
                _toastTween = seq;
            }
        }
    }
}
