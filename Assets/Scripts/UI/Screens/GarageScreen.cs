using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI
{
    /// <summary>Garage: swipe through every vehicle, equip or unlock one, and upgrade engine, suspension and ink tank.</summary>
    public class GarageScreen : AnimatedScreen
    {
        [Serializable]
        public class UpgradeRow
        {
            public TMP_Text title;
            public TMP_Text cost;
            public GameObject costIcon;
            public GameObject maxTick;
            public Button button;
            public Image buttonImage;
            public Image[] pips;
            [NonSerialized] public int shownLevel = -1;
        }

        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private TMP_Text carNameText;
        [SerializeField] private TMP_Text actionLabel;
        [SerializeField] private Image actionImage;
        [SerializeField] private Button actionButton;
        [SerializeField] private Button backButton;
        [SerializeField] private GameObject priceIcon;
        [SerializeField] private CardRail rail;
        [SerializeField] private UpgradeRow[] rows = new UpgradeRow[5];

        private int _lastCoins = -1;
        private CatalogEntry _focus;
        private bool _actionable;

        private void Awake()
        {
            actionButton.onClick.AddListener(OnActionPressed);
            backButton.onClick.AddListener(GoHome);
            for (int i = 0; i < rows.Length; i++)
            {
                int stat = i;
                rows[i].button.onClick.AddListener(() => GameServices.Actions?.UpgradeStat(stat));
            }
        }

        public override void OnBackPressed() { GoHome(); }

        private static void GoHome() { ScreenNav.Go(() => GameServices.Actions?.GoHome()); }

        public override void OnShow(object args)
        {
            _lastCoins = -1;
            foreach (var r in rows) r.shownLevel = -1;
            var m = GameServices.Model;
            _focus = AssetCatalog.Load()?.Find(m.SelectedVehicleId);
            rail.Populate(CatalogKind.Vehicle, OnCardTapped);
            GameServices.Model.Changed += Refresh;
            Refresh();
            rail.Reveal(m.SelectedVehicleId);
        }

        public override void OnHide() { GameServices.Model.Changed -= Refresh; }

        protected override void OnDisable()
        {
            base.OnDisable();
            GameServices.Model.Changed -= Refresh;
        }

        private void OnCardTapped(CatalogEntry e)
        {
            _focus = e;
            var m = GameServices.Model;
            // Owned and playable: equip at once. Locked: only look, and the button offers the unlock.
            if (e.playable && m.IsVehicleUnlocked(e)) GameServices.Actions?.SelectCatalogItem(CatalogKind.Vehicle, e.id);
            else Refresh();
        }

        private void OnActionPressed()
        {
            if (_focus != null && _actionable) GameServices.Actions?.SelectCatalogItem(CatalogKind.Vehicle, _focus.id);
        }

        private void Refresh()
        {
            var theme = UIThemeManager.Current;
            var m = GameServices.Model;

            coinsText.SetText("{0}", m.Coins);
            if (_lastCoins >= 0 && m.Coins != _lastCoins) UIAnim.Punch(coinsText.transform.parent, 0.1f);
            _lastCoins = m.Coins;

            rail.Refresh(m.SelectedVehicleId, _focus);

            bool pricing = false;
            if (_focus == null)
            {
                carNameText.SetText(string.Empty);
                actionLabel.SetText("PICK A VEHICLE");
                _actionable = false;
                actionButton.interactable = false;
                actionImage.sprite = theme.GetSprite(SpriteSlot.SkyButtonOff);
                actionLabel.color = theme.GetColor(ColorToken.TextPrimary);
            }
            else
            {
                carNameText.SetText(_focus.displayName.ToUpperInvariant());
                bool equipped = m.SelectedVehicleId == _focus.id;
                bool enabled = true; string label;
                if (!_focus.playable || m.IsSoon(_focus)) { label = "COMING SOON"; enabled = false; }
                else if (equipped) { label = "EQUIPPED"; enabled = false; }
                else if (!m.IsVehicleUnlocked(_focus)) { label = _focus.cost.ToString(); enabled = m.Coins >= _focus.cost; pricing = true; }
                else label = "EQUIP";
                actionLabel.SetText(label);
                // Actionable: coral. Equipped: calm cream. Blocked: grey.
                // The button has no sprite swap of its own (a swap would paint the orange normal sprite back over a disabled look),
                // so the sprite set here is what shows, and the button is only interactable when the tap does something.
                actionImage.sprite = theme.GetSprite(enabled ? SpriteSlot.SkyButtonCoral : (equipped ? SpriteSlot.SkyButtonCalm : SpriteSlot.SkyButtonOff));
                actionLabel.color = theme.GetColor(enabled ? ColorToken.TextOnAccent : ColorToken.TextPrimary);
                _actionable = enabled;
                actionButton.interactable = enabled;
            }

            priceIcon.SetActive(pricing);

            for (int i = 0; i < rows.Length; i++)
            {
                var r = rows[i];
                int level = m.LevelOf(i);
                r.title.SetText(GameCatalog.UpgradeName(i));

                bool maxed = level >= GameCatalog.MaxUpgradeLevel;
                int cost = i < m.UpgradeCosts.Length ? m.UpgradeCosts[i] : GameCatalog.UpgradeCost(level);
                bool affordable = !maxed && m.Coins >= cost;
                if (maxed) r.cost.SetText(string.Empty); else r.cost.SetText("{0}", cost);
                if (r.costIcon != null) r.costIcon.SetActive(!maxed);
                r.cost.color = theme.GetColor(affordable ? ColorToken.TextOnAccent : ColorToken.Danger);
                r.maxTick.SetActive(maxed);
                r.button.interactable = affordable;
                r.buttonImage.sprite = theme.GetSprite(affordable ? SpriteSlot.SkyButtonCoral : SpriteSlot.SkyButtonOff);

                for (int p = 0; p < r.pips.Length; p++)
                    r.pips[p].sprite = theme.GetSprite(p < level ? SpriteSlot.SkyPipOn : SpriteSlot.SkyPipOff);

                if (r.shownLevel >= 0 && level != r.shownLevel) UIAnim.Punch(r.pips[Mathf.Clamp(level - 1, 0, r.pips.Length - 1)].transform, 0.5f);
                r.shownLevel = level;
            }
        }
    }
}
