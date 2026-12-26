using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI
{
    /// <summary>The gem shop: paints, stickers and trims as pictures with a price. The car beside it wears what is picked at once.</summary>
    public class ShopScreen : AnimatedScreen
    {
        [Serializable]
        public class Cell
        {
            public Button button;
            public Image swatch;
            public Image kind;
            public GameObject frame;
            public GameObject price;
            public TMP_Text priceText;
            public GameObject tick;
        }

        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text gemsText;
        [SerializeField] private Cell[] cells = new Cell[16];

        [SerializeField] private RectTransform shelf;

        private const int PerRow = 4;
        private float _fullHeight;
        private int _lastGems = -1;

        private void Awake()
        {
            backButton.onClick.AddListener(GoHome);
            for (int i = 0; i < cells.Length; i++) { int index = i; cells[i].button.onClick.AddListener(() => Use(index)); }
        }

        public override void OnBackPressed() { GoHome(); }

        private static void GoHome() { ScreenNav.Go(() => GameServices.Actions?.GoHome()); }

        public override void OnShow(object args)
        {
            _lastGems = -1;
            GameServices.Model.Changed += Refresh;
            Refresh();
        }

        public override void OnHide() { GameServices.Model.Changed -= Refresh; }

        protected override void OnDisable()
        {
            base.OnDisable();
            GameServices.Model.Changed -= Refresh;
        }

        private void Use(int index)
        {
            var shop = GameServices.Model.Shop;
            if (index >= shop.Count) return;
            bool done = GameServices.Actions != null && GameServices.Actions.UseShopItem(shop[index].id);
            UIAnim.Punch(done ? cells[index].swatch.transform : gemsText.transform.parent, 0.2f);      // too dear: the gem counter answers
        }

        // The shelf is only as tall as the rows on it.
        private void FitShelf(int items)
        {
            if (_fullHeight <= 0f) _fullHeight = shelf.sizeDelta.y;
            int all = (cells.Length + PerRow - 1) / PerRow, used = Mathf.Clamp((items + PerRow - 1) / PerRow, 1, all);
            float row = -(((RectTransform)cells[PerRow].button.transform).anchoredPosition.y - ((RectTransform)cells[0].button.transform).anchoredPosition.y);
            shelf.sizeDelta = new Vector2(shelf.sizeDelta.x, _fullHeight - row * (all - used));
        }

        private void Refresh()
        {
            var m = GameServices.Model; var theme = UIThemeManager.Current;
            gemsText.SetText("{0}", m.Gems);
            if (_lastGems >= 0 && _lastGems != m.Gems) UIAnim.Punch(gemsText.transform.parent, 0.12f);
            _lastGems = m.Gems;
            FitShelf(m.Shop.Count);
            for (int i = 0; i < cells.Length; i++)
            {
                var cell = cells[i]; bool has = i < m.Shop.Count;
                cell.button.gameObject.SetActive(has);
                if (!has) continue;
                var item = m.Shop[i];
                cell.swatch.color = item.color;
                cell.kind.sprite = theme.GetSprite(item.kind == CosmeticKind.Colour ? SpriteSlot.SkyIconPaint : item.kind == CosmeticKind.Sticker ? SpriteSlot.SkyIconStar : SpriteSlot.SkyIconWrench);
                cell.frame.SetActive(item.equipped);
                cell.tick.SetActive(item.owned);
                cell.price.SetActive(!item.owned);
                cell.priceText.SetText("{0}", item.gems);
                cell.priceText.color = theme.GetColor(item.affordable ? ColorToken.TextPrimary : ColorToken.Danger);
            }
        }
    }
}
