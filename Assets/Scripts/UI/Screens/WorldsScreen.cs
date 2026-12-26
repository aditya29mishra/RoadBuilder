using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI
{
    /// <summary>
    /// World select: the live world with the showcase car fills the screen, one rail of small cards runs along the bottom and two round
    /// buttons switch it between worlds and roads. A tap on an owned card puts it on at once. A tap on a locked one turns the main button into its price.
    /// Views only.
    /// </summary>
    public class WorldsScreen : AnimatedScreen
    {
        [SerializeField] private CardRail rail;
        [SerializeField] private Button worldTab;
        [SerializeField] private Button roadTab;
        [SerializeField] private Image worldTabImage;
        [SerializeField] private Image roadTabImage;
        [SerializeField] private Button raceButton;
        [SerializeField] private Image raceImage;
        [SerializeField] private GameObject raceFace;
        [SerializeField] private GameObject priceFace;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private Button backButton;
        [Header("Road strengths: five dots each (roads only)")]
        [SerializeField] private GameObject traits;
        [SerializeField] private Image[] gripDots = new Image[5];
        [SerializeField] private Image[] speedDots = new Image[5];
        [SerializeField] private Image[] coinDots = new Image[5];

        private CatalogKind _tab = CatalogKind.World;
        private CatalogEntry _wanted;           // a locked card the player is looking at; null = the main button races
        private int _lastCoins = -1;

        private void Awake()
        {
            worldTab.onClick.AddListener(() => SetTab(CatalogKind.World));
            roadTab.onClick.AddListener(() => SetTab(CatalogKind.Surface));
            raceButton.onClick.AddListener(OnMainPressed);
            backButton.onClick.AddListener(GoHome);
        }

        public override void OnBackPressed() { GoHome(); }

        private static void GoHome() { ScreenNav.Go(() => GameServices.Actions?.GoHome()); }

        public override void OnShow(object args)
        {
            GameServices.Model.Changed += Refresh;
            _lastCoins = -1;
            OpenTab(CatalogKind.World);
        }

        public override void OnHide() { GameServices.Model.Changed -= Refresh; }

        protected override void OnDisable()
        {
            base.OnDisable();
            GameServices.Model.Changed -= Refresh;
        }

        private void SetTab(CatalogKind kind) { if (kind != _tab) OpenTab(kind); }

        private void OpenTab(CatalogKind kind)
        {
            _tab = kind; _wanted = null;
            rail.Populate(_tab, OnTapped);
            Refresh();
            rail.Reveal(GameServices.Model.SelectedId(_tab));
        }

        private void OnTapped(CatalogEntry e)
        {
            if (!e.playable || GameServices.Model.IsSoon(e)) { rail.ShakeLocked(e.id); return; }
            if (GameServices.Model.IsLocked(e))
            {
                _wanted = e;
                Refresh();
                UIAnim.Punch(raceButton.transform, 0.08f);
                return;
            }
            _wanted = null;
            GameServices.Actions?.SelectCatalogItem(_tab, e.id);
            Refresh();
        }

        private void OnMainPressed()
        {
            if (_wanted == null) { ScreenNav.Go(() => GameServices.Actions?.StartRace()); return; }
            var m = GameServices.Model; string id = _wanted.id;
            if (m.Coins < m.PriceOf(id))
            {
                rail.ShakeLocked(id);
                UIAnim.Punch(coinsText.transform.parent, 0.2f);      // not enough yet: look at the coins
                return;
            }
            GameServices.Actions?.SelectCatalogItem(_tab, id);
            if (!m.IsLocked(_wanted)) _wanted = null;
            Refresh();
            UIAnim.Punch(raceButton.transform, 0.12f);
        }

        private void Refresh()
        {
            var m = GameServices.Model; var theme = UIThemeManager.Current;
            coinsText.SetText("{0}", m.Coins);
            if (_lastCoins >= 0 && _lastCoins != m.Coins) UIAnim.Punch(coinsText.transform.parent, 0.12f);
            _lastCoins = m.Coins;

            rail.Refresh(m.SelectedId(_tab), _wanted);
            bool worlds = _tab == CatalogKind.World;
            worldTabImage.sprite = theme.GetSprite(worlds ? SpriteSlot.SkyRoundCoral : SpriteSlot.SkyRound);
            roadTabImage.sprite = theme.GetSprite(worlds ? SpriteSlot.SkyRound : SpriteSlot.SkyRoundCoral);

            bool buying = _wanted != null; int price = buying ? m.PriceOf(_wanted.id) : 0; bool rich = m.Coins >= price;
            raceFace.SetActive(!buying); priceFace.SetActive(buying);
            priceText.SetText("{0}", price);
            priceText.color = theme.GetColor(rich ? ColorToken.TextOnAccent : ColorToken.TextPrimary);
            raceImage.sprite = theme.GetSprite(rich ? SpriteSlot.SkyButtonCoral : SpriteSlot.SkyButtonOff);

            var road = worlds ? null : _wanted ?? AssetCatalog.Load()?.Find(m.SelectedSurfaceId);
            traits.SetActive(road != null);
            if (road == null) return;
            Dots(gripDots, road.GripDots, theme); Dots(speedDots, road.SpeedDots, theme); Dots(coinDots, road.CoinDots, theme);
        }

        private static void Dots(Image[] dots, int on, UITheme theme)
        {
            for (int i = 0; i < dots.Length; i++) dots[i].sprite = theme.GetSprite(i < on ? SpriteSlot.SkyPipOn : SpriteSlot.SkyPipOff);
        }
    }
}
