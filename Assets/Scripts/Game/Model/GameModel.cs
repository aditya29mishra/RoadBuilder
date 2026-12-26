using System;

namespace RoadBuilderGame
{
    public enum ScreenState
    {
        HomeDashboard,
        StageSelect,
        GarageMenu,
        Playing,
        GameOver,
        Calendar,
        Shop
    }

    /// <summary>Outcome of the last run, shown on the result screen.</summary>
    public struct RunResult
    {
        public string reason;
        public float distance;
        public int coinsWon;
        public int totalCoins;
        public bool newBest;
        public int gems;
        public int bonusCoins;
        /// <summary>One line per bonus earned in the run (flips, air time, chests...), for the result screen.</summary>
        public string bonusLines;
        /// <summary>The best distance before this run: where the flag stands on the result screen.</summary>
        public float bestBefore;
        /// <summary>1 to 3: one for driving, two from half of the best distance, three for a new best or a finished track.</summary>
        public int stars;

        public static int StarsFor(float distance, float bestBefore, bool finished)
        {
            if (finished || distance > bestBefore) return 3;
            return distance >= bestBefore * 0.5f ? 2 : 1;
        }
    }

    /// <summary>One mission of the day as the calendar shows it: a picture for the kind, a bar and the reward.</summary>
    public sealed class MissionView
    {
        public MissionKind kind;
        public int progress, target, rewardCoins, rewardGems;
        public bool claimed;
        public bool Complete => progress >= target;
    }

    /// <summary>
    /// Read-only snapshot of game state for the UI. The game (RoadGameManager) writes it and raises events;
    /// screens only read it and react. Keeps UI free of gameplay logic and the game free of UI types.
    /// </summary>
    public sealed class GameModel
    {
        public ScreenState Screen { get; private set; } = ScreenState.HomeDashboard;

        // Progress (persistent)
        public int Coins;
        public float BestDistance;
        public int EngineLevel, SuspensionLevel, InkTankLevel;   // upgrade levels owned 0..5 for the selected vehicle
        public VehicleType Vehicle;
        public EnvironmentTheme World;
        public RoadStyle RoadStyle;
        public bool SportUnlocked, TruckUnlocked;
        public bool SoundEnabled = true;
        /// <summary>Settings opt-in: ease a stage the player keeps failing (visible indicator in Settings and on the HUD banner).</summary>
        public bool AdaptiveChallenge;

        // Catalogue picks (manifest ids). Saved with the profile; applying them to the track is a later step.
        public string SelectedVehicleId = "";
        public readonly System.Collections.Generic.HashSet<string> UnlockedVehicleIds = new System.Collections.Generic.HashSet<string>();
        public bool IsVehicleUnlocked(CatalogEntry e) => e != null && (e.cost <= 0 && !IsSoon(e) || UnlockedVehicleIds.Contains(e.id));
        public string SelectedSurfaceId = "";
        public string SelectedWorldId = "";

        public string SelectedId(CatalogKind kind)
        {
            return kind == CatalogKind.Vehicle ? SelectedVehicleId : (kind == CatalogKind.Surface ? SelectedSurfaceId : SelectedWorldId);
        }

        // Run (changes every frame while playing)
        public float Distance;
        public float SpeedKmh;
        public int SessionCoins;
        public int Lives, MaxLives = 3;
        public float Ink01 = 1f;
        public float Boost01;                 // free boost meter, 0 to 1
        public int BoostCost;                 // coins the next boost charges (0 = free)
        public bool BoostReady;               // can boost right now
        public int Combo, Multiplier = 1;
        public int SessionGems;
        public string PowerText = "";         // active power-ups, e.g. "SHIELD  MAGNET 8"
        public string Toast = "";             // short event text; ToastId changes for every new one
        public int ToastId;
        /// <summary>Why the last catalogue pick was refused (requirement text); NoticeId changes for every refusal so screens can show it once.</summary>
        public string Notice = "";
        public int NoticeId;

        // Stage events (written by StageWarningPresenter; the HUD only displays them). Tint fields hold a UITheme colour token name.
        public string StageBanner = "";       // S1 banner text; StageBannerId changes for every new banner
        public int StageBannerId;
        public string StageBannerTint = "";
        /// <summary>Surface tutorial icon id (a sprite name under Resources/Stage/SurfaceIcons) shown with the banner; empty for none.</summary>
        public string StageBannerIcon = "";
        public bool StageSignOn;              // S2 sign visible (from S2 until the effect ends)
        public bool StageSignActive;          // the effect is running (the sign counts metres left); false while it counts metres to the start
        public string StageSignName = "";
        public int StageSignMetres;
        public string StageSignTint = "";
        public int StageFlashId;              // S3 edge flash; changes for every flash
        public string StageFlashTint = "";
        // Road-Eater and RO-B0 (written by the manager; a HUD can display them). Gap in metres, band 0 calm 1 edge 2 danger 3 snap, escape and Overload 0..1.
        public bool EaterOn;
        public float EaterGapM, EaterEscape01;
        public int EaterBand;
        public bool BossOn;
        public float BossOverload01;
        public int BossPhase;
        // Hazards HUD (gap list B): boss tier, hits, counter points and the announcer subtitle (written by the manager, displayed by HazardHudView). Counter meter = BossOverload01.
        public string BossTier = "";
        public int BossHits, BossMaxHits = 3;
        public string EaterVariant = "";
        public int EaterPhase;
        public string Subtitle = "";          // announcer subtitle; SubtitleId changes for every new line
        public int SubtitleId;
        public float SubtitleSeconds;

        // Rewards and progress
        public int Gems, BoostLevel;
        public int ShieldLevel;               // fifth upgrade branch for the selected vehicle
        public int[] UpgradeCosts = new int[5];   // coins for the next level of each branch for the selected vehicle; -1 = maxed
        /// <summary>Text for what still blocks a world or vehicle (catalogue id to requirement). Absent or empty = nothing blocks it.</summary>
        public readonly System.Collections.Generic.Dictionary<string, string> LockText = new System.Collections.Generic.Dictionary<string, string>();
        public string LockLine(string id) { return id != null && LockText.TryGetValue(id, out var t) ? t : string.Empty; }
        /// <summary>Coin price per catalogue id (0 = free).</summary>
        public readonly System.Collections.Generic.Dictionary<string, int> Prices = new System.Collections.Generic.Dictionary<string, int>();
        public int PriceOf(string id) { return id != null && Prices.TryGetValue(id, out int p) ? p : 0; }
        /// <summary>Cars and worlds the player does not own and cannot buy right now. Absent = on sale or owned.</summary>
        public readonly System.Collections.Generic.Dictionary<string, Launch> Launches = new System.Collections.Generic.Dictionary<string, Launch>();
        public bool IsHidden(CatalogEntry e) { return e != null && Launches.TryGetValue(e.id, out var l) && l == Launch.Hidden; }
        /// <summary>Not on sale yet: shown as "coming soon", or not at all when <see cref="IsHidden"/>.</summary>
        public bool IsSoon(CatalogEntry e) { return e != null && Launches.ContainsKey(e.id); }
        public bool IsLocked(CatalogEntry e) { return e != null && (e.kind == CatalogKind.Vehicle ? !IsVehicleUnlocked(e) : LockLine(e.id).Length > 0); }
        /// <summary>One line per catalogue vehicle: tier, strength and weakness (blueprint D2). Filled by the game for the garage.</summary>
        public readonly System.Collections.Generic.Dictionary<string, string> VehicleLines = new System.Collections.Generic.Dictionary<string, string>();
        public string VehicleLine(string id) { return id != null && VehicleLines.TryGetValue(id, out var t) ? t : string.Empty; }
        /// <summary>What finished runs have earned and nobody has taken yet; Home hands it over in one popup.</summary>
        public RewardBundle Rewards;
        // The level bar on Home: lifetime metres from the start of this level to the start of the next, and the gift that waits there.
        public int Level = 1, LevelFrom, LevelTo = 1, LevelMetres, LevelGiftCoins, LevelGiftGems;
        public float Level01 => LevelTo > LevelFrom ? UnityEngine.Mathf.Clamp01((LevelMetres - LevelFrom) / (float)(LevelTo - LevelFrom)) : 0f;
        // Calendar and shop
        public readonly System.Collections.Generic.List<CalendarDay> Calendar = new System.Collections.Generic.List<CalendarDay>();
        public readonly System.Collections.Generic.List<ShopItem> Shop = new System.Collections.Generic.List<ShopItem>();
        public int Streak, WeeklyStamps, WeeklyStampsNeeded = 5;
        // Daily challenge (the home entry)
        public bool DailyChallengeOn;
        public string DailyChallengeWorldId = "", DailyChallengeVehicleId = "";
        public int DailyChallengeBest, DailyChallengeCoins;
        public bool DailyChallengeClaimable, DailyChallengeClaimed;
        // Optional rewarded offers on the result screen (never mid-run); *Left is what the daily or run limit still allows
        public bool OfferDouble, OfferRevive, OfferExtraDaily;
        public int OfferDoubleLeft, OfferExtraDailyLeft;
        // The gift that was just handed over: whether a film may double its coins, whether that film runs now, and the coins it brought (0 = none)
        public bool OfferGift, GiftAdBusy;
        public int GiftExtra;
        public bool CalendarWaiting;          // a day gift or a finished mission waits
        public bool DailyAvailable;
        public int DailyDay = 1, DailyCoins, DailyGems;
        public MissionView[] Missions = new MissionView[0];
        public int MasteryLevel = 1, MasteryXp, MasteryNext = 100;

        public RunResult LastRun;

        /// <summary>The visible screen should change.</summary>
        public event Action ScreenChanged;
        /// <summary>Persistent or menu-level data changed (coins, levels, selection).</summary>
        public event Action Changed;
        /// <summary>Run data changed (distance, ink, lives). Raised often while playing.</summary>
        public event Action HudChanged;

        /// <summary>True while a run is paused (written by the game; the UI shows the pause popup and freezes its warning tweens).</summary>
        public bool Paused { get; private set; }
        /// <summary>Raised after <see cref="Paused"/> changes.</summary>
        public event Action PausedChanged;

        public void SetPaused(bool paused)
        {
            if (Paused == paused) return;
            Paused = paused;
            PausedChanged?.Invoke();
        }

        public void SetScreen(ScreenState s)
        {
            Screen = s;
            ScreenChanged?.Invoke();
        }

        public void RaiseChanged() { Changed?.Invoke(); }
        public void RaiseHud() { HudChanged?.Invoke(); }

        /// <summary>A held start of this many seconds began (READY). Raised after the screen changed to Playing; not raised for a retry or a revive.</summary>
        public event Action<float> RunReady;
        /// <summary>The car was released (GO). Raised once in every run that gets that far.</summary>
        public event Action RunGo;
        public void RaiseRunReady(float seconds) { RunReady?.Invoke(seconds); }
        public void RaiseRunGo() { RunGo?.Invoke(); }

        /// <summary>True from launch until the first Home entrance has been shown, skipped or left. The UI ends it through <see cref="IGameActions.HomeIntroSeen"/>.</summary>
        public bool FirstHome { get; private set; } = true;
        public void EndFirstHome() { FirstHome = false; }

        public bool IsUnlocked(VehicleType v)
        {
            if (v == VehicleType.ClassicRed) return true;
            if (v == VehicleType.SportCyan) return SportUnlocked;
            if (v == VehicleType.MonsterTruck) return TruckUnlocked;
            return false;
        }

        public int LevelOf(int statIndex)
        {
            return statIndex == 0 ? EngineLevel : (statIndex == 1 ? SuspensionLevel : (statIndex == 2 ? InkTankLevel : (statIndex == 3 ? BoostLevel : ShieldLevel)));
        }
    }

    /// <summary>Everything a screen is allowed to ask the game to do.</summary>
    public interface IGameActions
    {
        void StartRace();
        void GoHome();
        void OpenGarage();
        void OpenWorlds();
        void Boost();
        /// <summary>Freezes the run (HUD pause button, Android Back, app in background). No effect outside a run.</summary>
        void PauseRun();
        /// <summary>Unfreezes a paused run; hazards stay out for the 0.5 s resume grace.</summary>
        void ResumeRun();
        /// <summary>Ends the paused run, banks what it earned and goes to the menu.</summary>
        void QuitRun();
        /// <summary>Saves and closes the app (Android Back twice on Home).</summary>
        void QuitApp();
        /// <summary>The first Home entrance ended or was skipped: the showcase car is put at its place at once. Safe to call at any time.</summary>
        void HomeIntroSeen();
        /// <summary>The first Home can be seen now (the splash card started to open): the car drives in.</summary>
        void HomeVisible();
        void OpenCalendar();
        void OpenShop();
        /// <summary>Hands over everything in <see cref="GameModel.Rewards"/> and returns what was paid.</summary>
        RewardBundle TakeRewards();
        /// <summary>Opens a day of the calendar that has been reached. False = nothing happened.</summary>
        bool OpenCalendarDay(int day);
        /// <summary>Buys a gem shop item, or puts an owned one on or off.</summary>
        bool UseShopItem(string id);
        void ClaimMission(int index);
        void UpgradeStat(int statIndex);
        void SetSoundEnabled(bool enabled);
        void SetAdaptiveChallenge(bool enabled);
        void SelectCatalogItem(CatalogKind kind, string id);
        /// <summary>Starts today's daily challenge run (fixed seed, vehicle and world).</summary>
        void StartDaily();
        /// <summary>An optional rewarded offer on the result screen or under a gift. Does nothing while a run is active or past its limit.</summary>
        void WatchOffer(AdPlacement placement);
        /// <summary>After a run: takes the played car out of the world and says where it stood on the screen, so the result can carry it on. False = no car to take.</summary>
        bool PickUpCar(out CarOnScreen at);
    }

    /// <summary>Where a car stands on the screen: its middle and width in shares of the screen, and its tilt in degrees.</summary>
    public struct CarOnScreen { public UnityEngine.Vector2 middle; public float width01, angle; }

    /// <summary>Where the UI finds the model and actions. Set up by the game when it starts.</summary>
    public static class GameServices
    {
        private static GameModel _model;

        public static GameModel Model => _model ?? (_model = new GameModel());
        public static IGameActions Actions { get; set; }
    }
}
