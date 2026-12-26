using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI
{
    /// <summary>
    /// One item in a card rail or grid. Its look depends on what it shows: worlds fill the
    /// picture, cars and roads keep their whole shape. The selected card lifts and gets a coral frame; locked ones show a padlock and their price.
    /// Views only: it displays an entry and reports taps.
    /// </summary>
    public class CollectionCard : MonoBehaviour
    {
        [SerializeField] private RectTransform visual;
        [SerializeField] private Image preview;
        [Tooltip("Clips the picture (cover fit) so it never spills over the card art.")]
        [SerializeField] private RectTransform picture;
        [Tooltip("Rounds the corners of the picture; it lies on top of it.")]
        [SerializeField] private Image window;
        [SerializeField] private TMP_Text badgeText;
        [SerializeField] private Image frame;
        [SerializeField] private Image lockTag;
        [SerializeField] private Button button;
        [Tooltip("Coin and price on the lower edge while the item is locked.")]
        [SerializeField] private RectTransform price;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private Image tick;

        private const float Lift = 12f;
        private Tween _lift, _shake;
        private bool _selected;

        public CatalogEntry Entry { get; private set; }
        /// <summary>The player's current pick. Shown with a green tick.</summary>
        public bool Equipped { get; set; }

        /// <summary>Room under the picture for the price pill, which hangs over the lower edge.</summary>
        public const float PillRoom = 24f;

        // Size of the plate and the margin around the picture on it.
        private struct Layout { public Vector2 plate; public float margin; }

        private static Layout LayoutFor(CatalogKind kind)
        {
            switch (kind)
            {
                case CatalogKind.World: return new Layout { plate = new Vector2(232, 156), margin = 9f };
                case CatalogKind.Surface: return new Layout { plate = new Vector2(196, 140), margin = 16f };
                default: return new Layout { plate = new Vector2(210, 144), margin = 14f };
            }
        }

        /// <summary>Card size for a kind (the grid and rails use it for cell sizes).</summary>
        public static Vector2 SizeFor(CatalogKind kind) { return LayoutFor(kind).plate + new Vector2(0f, PillRoom); }

        private static void Box(RectTransform rt, Vector4 b)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(b.x, -b.y);
            rt.sizeDelta = new Vector2(b.z - b.x, b.w - b.y);
        }

        public void Bind(CatalogEntry entry, bool selected, Action<CollectionCard> onClick)
        {
            Entry = entry;
            var l = LayoutFor(entry.kind);

            ((RectTransform)transform).sizeDelta = SizeFor(entry.kind);
            visual.sizeDelta = l.plate;
            Box(picture != null ? picture : preview.rectTransform, new Vector4(l.margin, l.margin, l.plate.x - l.margin, l.plate.y - l.margin));

            preview.sprite = entry.PreviewFor(ThemeArtStyles.For(GameServices.Model.World));
            FitPicture(entry, l);

            Refresh();
            SetSelected(selected, false);
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick?.Invoke(this));
        }

        // Worlds fill the picture box (cover fit, the clip crops the overflow); cars and roads keep their whole shape.
        private void FitPicture(CatalogEntry entry, Layout l)
        {
            bool cover = entry.kind == CatalogKind.World && picture != null && preview.sprite != null;
            var rt = preview.rectTransform;
            if (picture != null)
            {
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
            }
            if (cover)
            {
                var box = l.plate - Vector2.one * (l.margin * 2f);
                var sr = preview.sprite.rect;
                float k = Mathf.Max(box.x / sr.width, box.y / sr.height);
                rt.sizeDelta = new Vector2(sr.width * k, sr.height * k);
                preview.preserveAspect = false;
            }
            else
            {
                if (picture != null) rt.sizeDelta = l.plate - Vector2.one * (l.margin * 2f);
                preview.preserveAspect = true;
            }

            if (window != null) window.enabled = cover;
        }

        /// <summary>A short sideways shake with a red flash on the frame: "this one is locked".</summary>
        public void ShakeLocked()
        {
            _shake?.Kill();
            _lift?.Kill();
            float rest = _selected ? Lift : 0f;
            visual.anchoredPosition = new Vector2(0f, rest);
            frame.gameObject.SetActive(true);
            var danger = UIThemeManager.Current.GetColor(ColorToken.Danger);
            frame.color = danger;
            _shake = DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
                .Append(visual.DOShakeAnchorPos(0.35f, new Vector2(16f, 0f), 24, 0f, false, true))
                .Append(frame.DOColor(Color.white, 0.25f))
                .OnComplete(() => { visual.anchoredPosition = new Vector2(0f, rest); frame.color = Color.white; frame.gameObject.SetActive(_selected); })
                .OnKill(() => { if (visual != null) visual.anchoredPosition = new Vector2(0f, _selected ? Lift : 0f); });
        }

        /// <summary>Badge, padlock tag and dimming from the entry's state.</summary>
        public void Refresh()
        {
            var entry = Entry;
            if (entry == null) return;
            var theme = UIThemeManager.Current;
            var m = GameServices.Model;
            bool usable = (entry.playable || entry.kind == CatalogKind.World) && !m.IsSoon(entry);
            preview.color = usable ? Color.white : new Color(1f, 1f, 1f, 0.4f);

            bool locked = usable && m.IsLocked(entry);
            lockTag.gameObject.SetActive(locked);
            tick.gameObject.SetActive(usable && Equipped);
            string note = !usable ? "COMING SOON" : entry.Placeholder ? "PLACEHOLDER" : !entry.Reviewed ? "UNREVIEWED" : string.Empty;      // the last two only ever show in development builds
            if (locked) note = string.Empty;
            badgeText.SetText(note);
            badgeText.color = theme.GetColor(ColorToken.Danger);
            price.gameObject.SetActive(locked);
            int coins = m.PriceOf(entry.id);
            if (locked) { priceText.SetText("{0}", coins); priceText.color = theme.GetColor(m.Coins >= coins ? ColorToken.TextPrimary : ColorToken.Danger); }
        }

        public void SetSelected(bool selected) { SetSelected(selected, true); }

        private void SetSelected(bool selected, bool animate)
        {
            _selected = selected;
            _shake?.Kill();
            frame.color = Color.white;
            frame.gameObject.SetActive(selected);
            _lift?.Kill();
            float y = selected ? Lift : 0f;
            if (animate && isActiveAndEnabled)
                _lift = visual.DOAnchorPosY(y, 0.22f).SetEase(Ease.OutBack).SetUpdate(true);
            else
                visual.anchoredPosition = new Vector2(0f, y);
        }

        private void OnDisable() { _lift?.Kill(); _shake?.Kill(); }
    }
}
