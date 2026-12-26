using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI
{
    /// <summary>
    /// A gift that opens by itself: the box drops in, the lid flies off, the coins jump out and fly to the coin counter, and the popup closes. Nothing has to be collected.
    /// While it is open a film can pay the coins once more (2x). Pushed without arguments it hands over everything finished runs have earned; with a
    /// <see cref="Gift"/> it shows something that was paid already (a day of the calendar).
    /// </summary>
    public class RewardPopup : AnimatedScreen
    {
        /// <summary>A gift that was already paid out and is only shown.</summary>
        public sealed class Gift { public int coins, gems; public bool paint; public Color paintColor = Color.white; }

        [SerializeField] private RectTransform box;
        [SerializeField] private RectTransform lid;
        [SerializeField] private CanvasGroup lidGroup;
        [SerializeField] private CanvasGroup burst;
        [SerializeField] private RectTransform mouth;
        [SerializeField] private Image[] flyers = new Image[0];
        [Header("What is in it")]
        [SerializeField] private GameObject coinBubble;
        [SerializeField] private TMP_Text coinText;
        [SerializeField] private GameObject gemBubble;
        [SerializeField] private TMP_Text gemText;
        [SerializeField] private GameObject paintBubble;
        [SerializeField] private Image paintSwatch;
        [SerializeField] private Button doubleButton;
        [Header("The coin counter, at the same place as on Home")]
        [SerializeField] private GameObject counter;
        [SerializeField] private RectTransform counterIcon;
        [SerializeField] private TMP_Text counterText;
        [SerializeField] private Button tapToClose;

        private static readonly SpriteSlot[] Turns = { SpriteSlot.SkyCoinTurn0, SpriteSlot.SkyCoinTurn1, SpriteSlot.SkyCoinTurn2, SpriteSlot.SkyCoinTurn3, SpriteSlot.SkyCoinTurn4, SpriteSlot.SkyCoinTurn5 };
        private readonly Sprite[] _turns = new Sprite[Turns.Length];

        private bool _closing, _offer, _doubled, _landed, _waiting, _wantFilm;
        private int _coins, _wallet, _flying;
        private Vector2 _boxRest, _lidRest;
        private bool _restKnown;
        private Sequence _show;
        private Tween _close;

        public override bool IsPopup => true;

        private void Awake()
        {
            tapToClose.onClick.AddListener(() => { if (_landed && !_waiting) Close(); });
            doubleButton.onClick.AddListener(WatchFilm);
        }

        public override void OnBackPressed() { Close(); }

        public override void OnShow(object args)
        {
            _closing = _doubled = _landed = _waiting = _wantFilm = false;
            var shown = args as Gift; int gems;
            if (shown != null) { _coins = shown.coins; gems = shown.gems; }
            else { var got = GameServices.Actions != null ? GameServices.Actions.TakeRewards() : GameServices.Model.Rewards; _coins = got.coins; gems = got.gems; }
            var m = GameServices.Model;
            _wallet = m.Coins - _coins;                          // the counter still shows the old sum; the flying coins bring the new one
            _offer = _coins > 0 && m.OfferGift;
            coinBubble.SetActive(_coins > 0); coinText.SetText("+{0}", _coins);
            gemBubble.SetActive(gems > 0); gemText.SetText("+{0}", gems);
            paintBubble.SetActive(shown != null && shown.paint);
            if (shown != null) paintSwatch.color = shown.paintColor;
            doubleButton.gameObject.SetActive(_offer);
            counter.SetActive(_coins > 0); counterText.SetText("{0}", _wallet);
            var theme = UIThemeManager.Current;
            for (int i = 0; i < _turns.Length; i++) _turns[i] = theme.GetSprite(Turns[i]);
            m.Changed += OnModelChanged;
            Open();
        }

        public override void OnHide() { Settle(); }
        protected override void OnDisable() { base.OnDisable(); Settle(); }

        private void Close()
        {
            if (_closing) return;
            _closing = true;
            Stack?.Pop();
        }

        // ---------------------------------------------------------------- the box opens
        private void Open()
        {
            KillTweens();
            var motion = UIMotionSO.Load();
            if (!_restKnown) { _boxRest = box.anchoredPosition; _lidRest = lid.anchoredPosition; _restKnown = true; }
            box.localScale = Vector3.one; box.localRotation = Quaternion.identity; box.anchoredPosition = _boxRest + new Vector2(0f, motion.giftDropFrom);
            lid.anchoredPosition = _lidRest; lid.localRotation = Quaternion.identity; lidGroup.alpha = 1f;
            burst.alpha = 0f; burst.transform.localScale = Vector3.one * 0.25f; burst.transform.localRotation = Quaternion.identity;
            HideFlyers();

            _show = DOTween.Sequence().Own(gameObject);
            _show.Append(box.DOAnchorPos(_boxRest, motion.giftDrop).SetEase(Ease.InQuad));
            _show.Append(box.DOScale(new Vector3(1.14f, 0.84f, 1f), 0.07f).SetEase(Ease.OutQuad));
            _show.Append(box.DOScale(1f, 0.2f).SetEase(Ease.OutBack));
            _show.Append(box.DOShakeRotation(motion.giftShake, new Vector3(0f, 0f, 9f), 16, 90f, false));
            float open = _show.Duration();
            _show.InsertCallback(open, () => { if (SoundManager.Instance) SoundManager.Instance.PlaySfx("chest"); });
            _show.Insert(open, box.DOPunchScale(new Vector3(-0.08f, 0.16f, 0f), 0.3f, 6, 0.6f));
            _show.Insert(open, lid.DOAnchorPos(_lidRest + motion.giftLidFly, motion.giftLidTime).SetEase(Ease.OutQuad));
            _show.Insert(open, lid.DOLocalRotate(new Vector3(0f, 0f, -115f), motion.giftLidTime, RotateMode.FastBeyond360).SetEase(Ease.OutQuad));
            _show.Insert(open + motion.giftLidTime * 0.55f, lidGroup.DOFade(0f, motion.giftLidTime * 0.45f));
            // Confetti flies outwards and is gone; nothing keeps shining behind the box.
            _show.Insert(open, burst.DOFade(1f, 0.08f));
            _show.Insert(open, burst.transform.DOScale(1.15f, motion.giftBurstTime).SetEase(Ease.OutCubic));
            _show.Insert(open, burst.transform.DOLocalRotate(new Vector3(0f, 0f, 24f), motion.giftBurstTime).SetEase(Ease.OutCubic));
            _show.Insert(open + motion.giftBurstTime * 0.6f, burst.DOFade(0f, motion.giftBurstTime * 0.4f));

            float at = open + 0.12f;
            foreach (var part in new[] { coinBubble, gemBubble, paintBubble, doubleButton.gameObject })
            {
                if (!part.activeSelf) continue;
                part.transform.localScale = Vector3.zero;
                _show.Insert(at, part.transform.DOScale(1f, motion.giftBubbleTime).SetEase(Ease.OutBack));
                at += motion.giftBubbleGap;
            }
            if (_coins > 0) _show.InsertCallback(open + 0.05f, () => Fly(_coins));
            else _show.AppendCallback(Landed);
        }

        // ---------------------------------------------------------------- coins jump out of the box and fly to the counter
        private void Fly(int coins)
        {
            var motion = UIMotionSO.Load();
            _landed = false;
            int n = Mathf.Min(flyers.Length, coins), from = _wallet; _wallet += coins; _flying = n;
            for (int i = 0; i < n; i++)
            {
                var coin = flyers[i]; var rt = coin.rectTransform; int index = i;
                coin.gameObject.SetActive(true); rt.position = mouth.position; rt.localScale = Vector3.one * 0.4f;
                float side = n > 1 ? i / (float)(n - 1) * 2f - 1f : 0f;
                var top = mouth.anchoredPosition + new Vector2(side * motion.giftSpread.x + Random.Range(-40f, 40f), motion.giftSpread.y * (1f - 0.45f * side * side) + Random.Range(-30f, 50f));
                float start = i * motion.giftCoinGap;
                var s = DOTween.Sequence().Own(coin.gameObject).SetTarget(coin.gameObject);
                s.Insert(start, rt.DOAnchorPos(top, motion.giftCoinUp).SetEase(Ease.OutQuad));
                s.Insert(start, rt.DOScale(1f, motion.giftCoinUp).SetEase(Ease.OutBack));
                float go = start + motion.giftCoinUp + motion.giftCoinHang;
                s.Insert(go, rt.DOMove(counterIcon.position, motion.giftCoinFly).SetEase(Ease.InQuad));
                s.Insert(go, rt.DOScale(0.7f, motion.giftCoinFly).SetEase(Ease.InQuad));
                s.OnComplete(() =>
                {
                    coin.gameObject.SetActive(false);
                    counterText.SetText("{0}", from + Mathf.RoundToInt(coins * ((index + 1f) / n)));
                    counterIcon.DOKill(true); counterIcon.DOPunchScale(Vector3.one * 0.22f, 0.16f, 4, 0.5f).SetUpdate(true).SetLink(gameObject);
                    if (SoundManager.Instance) SoundManager.Instance.PlayCoin();
                    if (--_flying == 0) Landed();
                });
            }
        }

        private void Update()
        {
            if (_flying <= 0) return;
            int turn = (int)(Time.unscaledTime * UIMotionSO.Load().giftCoinTurns);
            for (int i = 0; i < flyers.Length; i++) if (flyers[i].gameObject.activeSelf) flyers[i].sprite = _turns[(turn + i * 2) % _turns.Length];
        }

        /// <summary>Everything is in the wallet. The popup closes by itself; with a 2x offer it stays a little longer.</summary>
        private void Landed()
        {
            _landed = true;
            if (_waiting) return;
            var motion = UIMotionSO.Load();
            bool choice = _offer && !_doubled;
            if (choice && _wantFilm) { WatchFilm(); return; }
            if (choice) UIAnim.StartPulse(doubleButton.transform);
            _close?.Kill(); _close = DOVirtual.DelayedCall(choice ? motion.giftOfferStay : motion.giftStay, Close, true).SetLink(gameObject);
        }

        // ---------------------------------------------------------------- 2x for a film
        private void WatchFilm()
        {
            if (_closing || _doubled || _waiting) return;
            if (!_landed) { _wantFilm = true; return; }         // tapped while the coins still fly: the film starts right after
            _close?.Kill(); _waiting = true;
            UIAnim.StopPulse(doubleButton.transform);
            GameServices.Actions?.WatchOffer(AdPlacement.DoubleGift);
            if (_waiting && !GameServices.Model.GiftAdBusy) FilmOver();
        }

        private void OnModelChanged() { if (_waiting && !GameServices.Model.GiftAdBusy) FilmOver(); }

        private void FilmOver()
        {
            _waiting = false; int extra = GameServices.Model.GiftExtra;
            if (extra <= 0) { Landed(); return; }                 // no film, or stopped early: the gift itself is safe
            _doubled = true;
            var motion = UIMotionSO.Load();
            doubleButton.interactable = false;
            doubleButton.transform.DOScale(0f, 0.18f).SetEase(Ease.InBack).SetUpdate(true).SetLink(gameObject);
            coinText.SetText("+{0}", _coins + extra);
            UIAnim.Punch(coinBubble.transform, 0.3f);
            box.DOPunchScale(new Vector3(-0.08f, 0.16f, 0f), 0.3f, 6, 0.6f).SetUpdate(true).SetLink(gameObject);
            if (SoundManager.Instance) SoundManager.Instance.PlaySfx("x2");
            DOVirtual.DelayedCall(motion.giftBubbleTime, () => Fly(extra), true).SetTarget(gameObject).SetLink(gameObject);
        }

        // ---------------------------------------------------------------- tidy
        private void HideFlyers() { _flying = 0; foreach (var f in flyers) { DOTween.Kill(f.gameObject); f.gameObject.SetActive(false); } }

        private void KillTweens()
        {
            _show?.Kill(); _show = null; _close?.Kill(); _close = null;
            box.DOKill(); lid.DOKill(); burst.DOKill(); counterIcon.DOKill(); doubleButton.transform.DOKill(); coinBubble.transform.DOKill();
            UIAnim.StopPulse(doubleButton.transform);
            DOTween.Kill(gameObject);
            doubleButton.interactable = true;
        }

        private void Settle()
        {
            GameServices.Model.Changed -= OnModelChanged;
            KillTweens(); HideFlyers();
            if (_restKnown) { box.anchoredPosition = _boxRest; lid.anchoredPosition = _lidRest; }
            box.localScale = counterIcon.localScale = coinBubble.transform.localScale = gemBubble.transform.localScale = paintBubble.transform.localScale = Vector3.one;
            if (!_doubled) doubleButton.transform.localScale = Vector3.one;          // used up: it must not flash back while the popup fades
        }
    }
}
