using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI
{
    /// <summary>
    /// The calendar: thirty days of gifts with the day streak, and beside it what today holds: the challenge, three missions and the week's stamps.
    /// Days to come show a closed gift and nothing else.
    /// </summary>
    public class CalendarScreen : AnimatedScreen
    {
        [Serializable]
        public class DayCell
        {
            public Button button;
            public Image plate;
            public Image icon;
            public GameObject frame;
            public GameObject tick;
            public TMP_Text day;
        }

        [Serializable]
        public class MissionRow
        {
            public GameObject root;
            public Image icon;
            public RectTransform fill;
            public TMP_Text count;
            public Button claim;
            public Image claimImage;
            public TMP_Text reward;
            public GameObject rewardGroup;
            public GameObject tick;
        }

        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text streakText;
        [SerializeField] private DayCell[] days = new DayCell[10];
        [Header("Today")]
        [SerializeField] private GameObject challengeCard;
        [SerializeField] private Image challengeWorld;
        [SerializeField] private Image challengeVehicle;
        [SerializeField] private TMP_Text challengeCoins;
        [SerializeField] private GameObject challengeTick;
        [SerializeField] private Button challengeButton;
        [SerializeField] private MissionRow[] missions = new MissionRow[3];
        [Header("This week")]
        [SerializeField] private Image[] stamps = new Image[5];

        private const float FutureAlpha = 0.5f, TakenAlpha = 0.45f;

        private void Awake()
        {
            backButton.onClick.AddListener(GoHome);
            challengeButton.onClick.AddListener(() => ScreenNav.Go(() => GameServices.Actions?.StartDaily()));
            for (int i = 0; i < days.Length; i++) { int index = i; days[i].button.onClick.AddListener(() => OpenDay(index)); }
            for (int i = 0; i < missions.Length; i++) { int index = i; missions[i].claim.onClick.AddListener(() => GameServices.Actions?.ClaimMission(index)); }
        }

        public override void OnBackPressed() { GoHome(); }

        private static void GoHome() { ScreenNav.Go(() => GameServices.Actions?.GoHome()); }

        public override void OnShow(object args)
        {
            GameServices.Model.Changed += Refresh;
            Refresh();
        }

        public override void OnHide() { GameServices.Model.Changed -= Refresh; StopPulses(); }

        protected override void OnDisable()
        {
            base.OnDisable();
            GameServices.Model.Changed -= Refresh;
            StopPulses();
        }

        private void StopPulses() { foreach (var d in days) UIAnim.StopPulse(d.icon.transform); }

        private void OpenDay(int index)
        {
            var calendar = GameServices.Model.Calendar;
            if (_page + index >= calendar.Count) return;
            var day = calendar[_page + index];
            if (day.state != CalendarDayState.Ready) { UIAnim.Punch(days[index].icon.transform, 0.1f); return; }
            var m = GameServices.Model; int coins = m.Coins, gems = m.Gems;
            if (GameServices.Actions == null || !GameServices.Actions.OpenCalendarDay(day.day)) return;
            // What the wallet gained, so the streak bonus of the day is in the picture too.
            Stack?.Push<RewardPopup>(new RewardPopup.Gift { coins = m.Coins - coins, gems = m.Gems - gems, paint = day.cosmeticId.Length > 0, paintColor = day.cosmeticColor });
        }

        private int _page;      // first day of the ten on show

        private void Refresh()
        {
            var m = GameServices.Model; var theme = UIThemeManager.Current;
            streakText.SetText("{0}", m.Streak);

            _page = AlbumService.PageStart(m.Calendar, days.Length);
            for (int i = 0; i < days.Length; i++)
            {
                var cell = days[i]; bool has = _page + i < m.Calendar.Count;
                cell.button.gameObject.SetActive(has);
                if (!has) continue;
                var d = m.Calendar[_page + i];
                bool ready = d.state == CalendarDayState.Ready, taken = d.state == CalendarDayState.Taken;
                cell.day.SetText("{0}", i + 1);
                cell.frame.SetActive(d.today);
                cell.tick.SetActive(taken);
                cell.icon.sprite = theme.GetSprite(ready ? SpriteSlot.SkyIconGiftOpen : !taken ? SpriteSlot.SkyIconGiftClosed
                    : d.cosmeticId.Length > 0 ? SpriteSlot.SkyIconPaint : d.gems > 0 ? SpriteSlot.SkyIconGem : SpriteSlot.SkyIconCoin);
                cell.icon.color = new Color(1f, 1f, 1f, ready ? 1f : taken ? TakenAlpha : FutureAlpha);
                if (ready) UIAnim.StartPulse(cell.icon.transform); else UIAnim.StopPulse(cell.icon.transform);
            }

            challengeCard.SetActive(m.DailyChallengeOn);
            var cat = AssetCatalog.Load(); var world = cat?.Find(m.DailyChallengeWorldId); var vehicle = cat?.Find(m.DailyChallengeVehicleId);
            challengeWorld.sprite = world?.PreviewFor(ThemeArtStyles.For(m.World)); challengeWorld.enabled = challengeWorld.sprite != null;
            challengeVehicle.sprite = vehicle?.PreviewFor(ThemeArtStyles.For(m.World)); challengeVehicle.enabled = challengeVehicle.sprite != null;
            challengeCoins.SetText("+{0}", m.DailyChallengeCoins);
            challengeCoins.transform.parent.gameObject.SetActive(!m.DailyChallengeClaimed);
            challengeTick.SetActive(m.DailyChallengeClaimed);

            for (int i = 0; i < missions.Length; i++)
            {
                var row = missions[i]; bool has = i < m.Missions.Length;
                row.root.SetActive(has);
                if (!has) continue;
                var v = m.Missions[i]; bool claimable = v.Complete && !v.claimed;
                row.icon.sprite = theme.GetSprite(IconFor(v.kind));
                float share = v.target > 0 ? Mathf.Clamp01(v.progress / (float)v.target) : 1f;
                row.fill.anchorMax = new Vector2(share, 1f); row.fill.gameObject.SetActive(share > 0.03f);
                row.count.SetText("{0} / {1}", Mathf.Min(v.progress, v.target), v.target);
                row.reward.SetText("+{0}", v.rewardCoins);
                row.rewardGroup.SetActive(!v.claimed); row.tick.SetActive(v.claimed);
                row.claim.interactable = claimable;
                row.claimImage.sprite = theme.GetSprite(claimable ? SpriteSlot.SkyButtonCoral : SpriteSlot.SkyButtonCalm);
                row.reward.color = theme.GetColor(claimable ? ColorToken.TextOnAccent : ColorToken.TextPrimary);
            }

            for (int i = 0; i < stamps.Length; i++) stamps[i].sprite = theme.GetSprite(i < m.WeeklyStamps ? SpriteSlot.SkyIconStar : SpriteSlot.SkyIconStarOff);
        }

        /// <summary>The picture that stands for a mission.</summary>
        public static SpriteSlot IconFor(MissionKind kind)
        {
            switch (kind)
            {
                case MissionKind.Coins: return SpriteSlot.SkyIconCoin;
                case MissionKind.Flips: return SpriteSlot.SkyIconAgain;
                case MissionKind.AirTime: return SpriteSlot.SkyIconSpring;
                case MissionKind.Boosts: return SpriteSlot.SkyIconBoost;
                case MissionKind.Gems: return SpriteSlot.SkyIconGem;
                case MissionKind.Chests: return SpriteSlot.SkyIconGiftClosed;
                default: return SpriteSlot.SkyIconFlag;
            }
        }
    }
}
