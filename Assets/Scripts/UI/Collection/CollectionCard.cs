using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI
{
    /// <summary>
    /// One item in a card rail or grid. Its look depends on what it shows: worlds fill the
    /// picture, cars and roads keep their whole shape. The selected card lifts and gets a coral frame; locked ones carry a padlock.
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
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text badgeText;
        [SerializeField] private Image frame;
        [SerializeField] private Image lockTag;
        [SerializeField] private Button button;

        private const float Lift = 14f;
        private Tween _lift, _shake;
        private bool _selected;

        public CatalogEntry Entry { get; private set; }
        /// <summary>The player's current pick. Shown as EQUIPPED.</summary>
        public bool Equipped { get; set; }

        // Card size and the boxes inside it, in card pixels from the top-left: picture, name, badge.
        private struct Layout { public Vector2 size; public Vector4 picture, name, badge; }

        private static Layout LayoutFor(CatalogKind kind)
        {
            switch (kind)
            {
                case CatalogKind.World:
                    return new Layout { size = new Vector2(340, 252), picture = new Vector4(12, 12, 328, 172), name = new Vector4(18, 175, 322, 213), badge = new Vector4(18, 211, 322, 239) };
                case CatalogKind.Surface:
                    return new Layout { size = new Vector2(300, 224), picture = new Vector4(18, 16, 282, 140), name = new Vector4(18, 147, 282, 185), badge = new Vector4(18, 183, 282, 211) };
                default:
                    return new Layout { size = new Vector2(300, 224), picture = new Vector4(18, 14, 282, 144), name = new Vector4(18, 147, 282, 185), badge = new Vector4(18, 183, 282, 211) };
            }
        }

        /// <summary>Card size for a kind (the grid and rails use it for cell sizes).</summary>
        public static Vector2 SizeFor(CatalogKind kind) { return LayoutFor(kind).size; }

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
            var theme = UIThemeManager.Current;
            var l = LayoutFor(entry.kind);

            ((RectTransform)transform).sizeDelta = l.size;
            visual.sizeDelta = l.size;
            Box(picture != null ? picture : preview.rectTransform, l.picture);
            Box(nameText.rectTransform, l.name);
            Box(badgeText.rectTransform, l.badge);

            preview.sprite = entry.PreviewFor(ThemeArtStyles.For(GameServices.Model.World));
            FitPicture(entry, l);
            nameText.SetText(entry.displayName);
            nameText.color = theme.GetColor(ColorToken.TextPrimary);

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
                var box = new Vector2(l.picture.z - l.picture.x, l.picture.w - l.picture.y);
                var sr = preview.sprite.rect;
                float k = Mathf.Max(box.x / sr.width, box.y / sr.height);
                rt.sizeDelta = new Vector2(sr.width * k, sr.height * k);
                preview.preserveAspect = false;
            }
            else
            {
                if (picture != null) rt.sizeDelta = new Vector2(l.picture.z - l.picture.x, l.picture.w - l.picture.y);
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
            bool usable = entry.playable || entry.kind == CatalogKind.World;
            preview.color = usable ? Color.white : new Color(1f, 1f, 1f, 0.4f);

            string gate = GameServices.Model.LockLine(entry.id);
            bool locked = (entry.kind == CatalogKind.Vehicle && usable && !GameServices.Model.IsVehicleUnlocked(entry)) || ((entry.kind == CatalogKind.World || entry.kind == CatalogKind.Surface) && gate.Length > 0);
            lockTag.gameObject.SetActive(locked);

            if (!usable) Badge("COMING SOON", ColorToken.Danger);
            else if (Equipped) Badge("EQUIPPED", ColorToken.Success);
            else if (locked && gate.Length > 0) { badgeText.SetText(gate); badgeText.color = theme.GetColor(ColorToken.Danger); }
            else if (locked) { badgeText.SetText("{0} COINS", entry.cost); badgeText.color = theme.GetColor(ColorToken.Coin); }
            else if (entry.Placeholder) Badge("PLACEHOLDER", ColorToken.Danger);
            else if (!entry.Reviewed) Badge("UNREVIEWED", ColorToken.Secondary);
            else Badge(string.Empty, ColorToken.Secondary);
            // Without a second line the name moves down to the middle of the free strip.
            var box = LayoutFor(entry.kind).name; float drop = badgeText.text.Length == 0 ? 14f : 0f;
            Box(nameText.rectTransform, new Vector4(box.x, box.y + drop, box.z, box.w + drop));
        }

        private void Badge(string text, ColorToken token)
        {
            badgeText.SetText(text);
            badgeText.color = UIThemeManager.Current.GetColor(token);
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
