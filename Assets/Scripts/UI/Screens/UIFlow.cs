using System;
using UnityEngine;

namespace RoadBuilderGame.UI
{
    /// <summary>
    /// Connects game state to screens: when the model's screen changes, the matching screen prefab becomes the
    /// root of the stack. Also routes the button-press event to the click sound.
    /// </summary>
    public class UIFlow : MonoBehaviour
    {
        [SerializeField] private ScreenStack stack;

        /// <summary>Raised once per loaded game scene, when its first screen is up (the splash leaves then).</summary>
        public static event Action FirstScreenShown;

        private ScreenState? _applied;
        // The game may announce the start before or after it switches to the HUD; what comes early waits here for the HUD to open.
        private float _readySeconds = -1f;
        private bool _goWaits;

        private void OnEnable()
        {
            GameServices.Model.ScreenChanged += Apply;
            GameServices.Model.PausedChanged += ApplyPause;
            GameServices.Model.RunReady += OnRunReady;
            GameServices.Model.RunGo += OnRunGo;
            PressFeedback.Pressed += PlayClick;
        }

        private void OnDisable()
        {
            GameServices.Model.ScreenChanged -= Apply;
            GameServices.Model.PausedChanged -= ApplyPause;
            GameServices.Model.RunReady -= OnRunReady;
            GameServices.Model.RunGo -= OnRunGo;
            PressFeedback.Pressed -= PlayClick;
        }

        // Start runs after every Awake, so the game has already published its first screen.
        private void Start() { Apply(); FirstScreenShown?.Invoke(); }

        private void Apply()
        {
            var state = GameServices.Model.Screen;
            if (_applied == state && stack.Depth > 0) return;
            _applied = state;
            if (state != ScreenState.Playing) { _readySeconds = -1f; _goWaits = false; }

            switch (state)
            {
                case ScreenState.HomeDashboard: stack.Reset<HomeScreen>(); break;
                case ScreenState.StageSelect: stack.Reset<WorldsScreen>(); break;
                case ScreenState.GarageMenu: stack.Reset<GarageScreen>(); break;
                case ScreenState.Playing: OpenHud(); break;
                case ScreenState.GameOver: stack.Reset<ResultScreen>(); break;
                case ScreenState.Calendar: stack.Reset<CalendarScreen>(); break;
                case ScreenState.Shop: stack.Reset<ShopScreen>(); break;
            }
        }

        private void OpenHud()
        {
            var hud = stack.Reset<HudScreen>();
            if (hud == null) return;
            if (_readySeconds >= 0f) hud.ShowReady(_readySeconds);
            if (_goWaits) hud.ShowGo();
            _readySeconds = -1f; _goWaits = false;
        }

        private HudScreen OpenedHud => _applied == ScreenState.Playing ? stack.Top as HudScreen : null;

        private void OnRunReady(float seconds)
        {
            var hud = OpenedHud;
            if (hud != null) hud.ShowReady(seconds); else _readySeconds = seconds;
        }

        private void OnRunGo()
        {
            var hud = OpenedHud;
            if (hud != null) hud.ShowGo(); else _goWaits = true;
        }

        // The pause popup sits on top of the HUD (the HUD stays visible under the dim). Closing it any other way is the game's job: it resumes.
        private void ApplyPause()
        {
            var m = GameServices.Model;
            if (m.Paused)
            {
                if (m.Screen == ScreenState.Playing && !(stack.Top is PauseScreen)) stack.Push<PauseScreen>();
            }
            else if (stack.Top is PauseScreen) stack.Pop();
        }

        private static void PlayClick()
        {
            if (SoundManager.Instance) SoundManager.Instance.PlayClick();
        }
    }
}
