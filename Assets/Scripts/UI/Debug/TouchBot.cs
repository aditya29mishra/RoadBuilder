#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using Pointer = UnityEngine.InputSystem.Pointer;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace RoadBuilderGame.UI
{
    /// <summary>
    /// Plays the game through a virtual touchscreen (Editor and development builds only): it taps the real Play, Boost and Retry buttons and draws the road
    /// with a held finger, so touch, UI blocking, brush smoothing and ink all behave as on a phone. Ends with a short text summary and one contact sheet of
    /// pictures. Started by tools/bot/play.sh through TouchBotRunner. Picking the vehicle, world and road is done by the game's own select call, not by touch.
    /// </summary>
    public sealed class TouchBot : MonoBehaviour
    {
        [Serializable]
        public class Plan
        {
            public string vehicle = "", world = "", surface = "";      // catalogue ids; empty = what the player has selected; several vehicles: comma-separated
            public float seconds = 40f;                                // longest time per run
            public int runs = 1, shots = 6;
            public float hills = 1f;                                   // 0 = flat road, 1 = rolling hills
            public float low;                                          // metres the whole road lies lower than the start road (tests drawing over the ground)
            public float ramps;                                        // draws like a child: flat, a sudden climb with this slope, a gap, flat again (tests jumps, flips and tipping over); 0 = off
            public bool gaps = true;                                   // false = the climb comes straight down again and the road never stops
            public bool balance = true;                                // false = the car without its anti-tip help, to compare
            public float stopDrawing;                                  // lift the finger for good after this many seconds (tests losing and Retry); 0 = never
            public string hazard = "";                                 // after 5 s start "eater", "boss" (the world's own) or an event id such as EVT-METEOR
            public bool film;                                          // film the splash, the wipes, start, results and retry instead of playing
            public bool god, ink, boost = true;                        // god and ink use the cheat panel's switches
            public string outDir = "Temp/bot";
        }

        public static bool Done { get; private set; }
        public static string Summary { get; private set; } = "";

        private const float RampEvery = 24f, RampFrom = 10f, RampTo = 14f, RampGap = 2.5f;      // metres
        private const float LookAhead = 9f, FingerSpeed = 16f, MaxSlope = 0.5f, EdgeMargin = 0.06f;
        private const int DrawFinger = 1, TapFinger = 2;

        private Plan _plan; private RoadGameManager _m;
        private Touchscreen _screen; private readonly Vector2[] _last = new Vector2[3];
        private readonly StringBuilder _out = new StringBuilder();
        private readonly List<Texture2D> _shots = new List<Texture2D>();
        private readonly List<string> _errors = new List<string>(); private int _errorCount; private string _lastHit = ""; private int _hits;
        private InputSettings.BackgroundBehavior _oldBackground; private InputSettings.EditorInputBehaviorInPlayMode _oldEditorInput; private readonly List<InputDevice> _disabled = new List<InputDevice>();
        private bool _cameraShots, _oldGod, _oldInk, _settingsChanged;

        // finger that draws the road
        private bool _pressed; private Vector2 _tip; private float _pressAge, _wait; private int _strokes, _refused;
        private Collectible[] _items; private float _itemsAge;

        public static TouchBot Play(Plan plan)
        {
            Done = false; Summary = "";
            var go = new GameObject("TouchBot"); DontDestroyOnLoad(go);
            var b = go.AddComponent<TouchBot>(); b._plan = plan ?? new Plan();
            b.StartCoroutine(b._plan.film ? b.FilmRoutine() : b.Routine());
            return b;
        }

        // ---------------------------------------------------------------- virtual touchscreen
        private void BeginInput()
        {
            var s = InputSystem.settings;
            _oldBackground = s.backgroundBehavior; _oldEditorInput = s.editorInputBehaviorInPlayMode; _settingsChanged = true;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;                                       // the Editor may be behind other windows
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            foreach (var d in InputSystem.devices) if (d is Pointer && d.enabled) _disabled.Add(d);                    // the real mouse must not fight the bot
            foreach (var d in _disabled) InputSystem.DisableDevice(d);
            _screen = InputSystem.AddDevice<Touchscreen>("TouchBotScreen");
            Application.logMessageReceived += OnLog;
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= OnLog;
            if (_settingsChanged) { InputSystem.settings.backgroundBehavior = _oldBackground; InputSystem.settings.editorInputBehaviorInPlayMode = _oldEditorInput; }
            foreach (var d in _disabled) if (d.added) InputSystem.EnableDevice(d);
            if (_screen != null && _screen.added) InputSystem.RemoveDevice(_screen);
            if (_m != null) { _m.CheatGod = _oldGod; _m.CheatInfInk = _oldInk; }
            foreach (var t in _shots) Destroy(t);
        }

        private void Touch(int finger, TouchPhase phase, Vector2 pos)
        {
            if (phase == TouchPhase.Began) _last[finger] = pos;
            InputSystem.QueueStateEvent(_screen, new TouchState { touchId = finger, phase = phase, position = pos, delta = pos - _last[finger], pressure = 1f });
            _last[finger] = pos;
        }

        private void OnLog(string text, string stack, LogType type)
        {
            if (text.StartsWith("[Hit] ")) { int i = text.IndexOf(" iframes=", StringComparison.Ordinal); _lastHit = i > 6 ? text.Substring(6, i - 6) : text; _hits++; return; }
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            _errorCount++;
            string line = text.Split('\n')[0]; if (line.Length > 160) line = line.Substring(0, 160);
            if (_errors.Count < 5 && !_errors.Contains(line)) _errors.Add(line);
        }

        // ---------------------------------------------------------------- buttons
        private static Button Find<T>(string field) where T : MonoBehaviour
        {
            var s = FindFirstObjectByType<T>();
            return s == null ? null : typeof(T).GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(s) as Button;
        }

        private static Vector2 ScreenCentre(Button b)
        {
            var canvas = b.GetComponentInParent<Canvas>().rootCanvas; var rt = (RectTransform)b.transform;
            return RectTransformUtility.WorldToScreenPoint(canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera, rt.TransformPoint(rt.rect.center));
        }

        /// <summary>Taps a button with the finger until the condition holds. Reports what covered it when it never reacts.</summary>
        private IEnumerator Tap<T>(string field, Func<bool> worked) where T : MonoBehaviour
        {
            float end = Time.realtimeSinceStartup + 8f; string why = "not on screen";
            while (Time.realtimeSinceStartup < end)
            {
                var b = Find<T>(field);
                if (b != null && b.isActiveAndEnabled && b.IsInteractable())
                {
                    Vector2 p = ScreenCentre(b); why = Cover(b, p);
                    Touch(TapFinger, TouchPhase.Began, p); yield return new WaitForSecondsRealtime(0.08f);
                    Touch(TapFinger, TouchPhase.Ended, p);
                    // Play changes the screen behind the 0.22 s wipe (longer in a slow Editor), and a second tap meanwhile would hit the cover: give it time.
                    for (float until = Time.realtimeSinceStartup + 1.2f; !worked() && Time.realtimeSinceStartup < until;) yield return null;
                    if (worked()) { yield return new WaitForSecondsRealtime(0.3f); yield break; }
                }
                else yield return new WaitForSecondsRealtime(0.1f);
            }
            _out.Append("TAP FAILED: ").Append(field).Append(" (").Append(why).Append(")\n");
        }

        private static string Cover(Button b, Vector2 p)
        {
            var hits = new List<RaycastResult>(); if (EventSystem.current == null) return "no EventSystem";
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = p }, hits);
            if (hits.Count == 0) return "nothing at its position";
            return hits[0].gameObject.transform.IsChildOf(b.transform) ? "reached, no reaction" : "covered by " + hits[0].gameObject.name;
        }

        // ---------------------------------------------------------------- the runs
        private IEnumerator Routine()
        {
            float end = Time.realtimeSinceStartup + 25f;
            while ((RoadGameManager.Instance == null || RoadGameManager.Instance.DebugState != ScreenState.HomeDashboard || Find<HomeScreen>("playButton") == null) && Time.realtimeSinceStartup < end) yield return null;
            _m = RoadGameManager.Instance;
            if (_m == null || _m.DebugState != ScreenState.HomeDashboard) { Finish("FAILED: the home screen did not open"); yield break; }
            _oldGod = _m.CheatGod; _oldInk = _m.CheatInfInk;
            BeginInput();
            if (_plan.world.Length > 0) { _m.SelectCatalogItem(CatalogKind.World, _plan.world); if (_m.CheatWorldId != _plan.world) _out.Append("NOTE: world not selected: ").Append(_plan.world).Append('\n'); }
            if (_plan.surface.Length > 0) { _m.SelectCatalogItem(CatalogKind.Surface, _plan.surface); if (_m.CheatSurfaceId != _plan.surface) _out.Append("NOTE: road not selected: ").Append(_plan.surface).Append('\n'); }
            _m.CheatGod = _plan.god; _m.CheatInfInk = _plan.ink;
            yield return new WaitForSecondsRealtime(0.8f);

            foreach (string vehicle in _plan.vehicle.Split(','))
            {
            if (_m.DebugState != ScreenState.HomeDashboard) { _m.GoHome(); yield return new WaitForSecondsRealtime(0.8f); }
            if (vehicle.Length > 0)
            {
                _m.CheatUnlock(CatalogKind.Vehicle, vehicle); _m.SelectCatalogItem(CatalogKind.Vehicle, vehicle);      // the save is put back afterwards
                if (_m.CheatVehicleId != vehicle) { _out.Append("NOTE: vehicle not selected: ").Append(vehicle).Append('\n'); continue; }
                _out.Append(vehicle).Append(' '); yield return new WaitForSecondsRealtime(0.3f);
            }
            for (int run = 1; run <= Mathf.Max(1, _plan.runs); run++)
            {
                if (run == 1) yield return Tap<HomeScreen>("playButton", () => _m.DebugState == ScreenState.Playing);
                else yield return Tap<ResultScreen>("retryButton", () => _m.DebugState == ScreenState.Playing);
                if (_m.DebugState != ScreenState.Playing) { Finish("FAILED: the run did not start by touch"); yield break; }
                yield return Run(run);
                if (_m.DebugState != ScreenState.GameOver) break;          // time was up: there is no result screen to retry from
                yield return new WaitForSecondsRealtime(1.5f);
            }
            }
            Finish("");
        }

        private IEnumerator Run(int run)
        {
            float t0 = Time.realtimeSinceStartup, nextShot = _plan.shots == 1 ? _plan.seconds * 0.6f : 1.5f, shotGap = _plan.seconds / Mathf.Max(1, _plan.shots), top = 0f, air = 0f, longestAir = 0f, nextBoost = 3f; bool hazardStarted = false; int boosts = 0, frames = 0, shots = 0; float worst = 0f, worstAt = 0f, worstM = 0f;
            RoadCar.BalanceOff = !_plan.balance;
            var ms = new List<float>(4096); float dist = 0f; int coins = 0, lives = _m.DebugLives; _strokes = _refused = 0; _hits = 0; _lastHit = ""; _pressed = false; _wait = 0.3f;
            while (_m.DebugState == ScreenState.Playing && Time.realtimeSinceStartup - t0 < _plan.seconds)
            {
                float t = Time.realtimeSinceStartup - t0; var car = _m.DebugCar;
                if (!hazardStarted && t > 5f && !string.IsNullOrEmpty(_plan.hazard)) { hazardStarted = true; StartHazard(_plan.hazard); }
                if (car != null && car.Body != null)
                {
                    if (frames++ > 30) { float f = Time.unscaledDeltaTime * 1000f; if (f > worst) { worst = f; worstAt = t; worstM = dist; } ms.Add(f); }
                    top = Mathf.Max(top, car.Body.linearVelocity.x); dist = GameServices.Model.Distance; coins = _m.sessionCoins; lives = _m.DebugLives;
                    air = car.IsGrounded ? 0f : air + Time.deltaTime; longestAir = Mathf.Max(longestAir, air);
                    if (_plan.stopDrawing > 0f && t > _plan.stopDrawing) Lift(); else Draw(car);
                    if (_plan.boost && t > nextBoost && GameServices.Model.BoostReady)      // free or paid; the save is put back afterwards
                    {
                        nextBoost = t + 8f; boosts++; var b = Find<HudScreen>("boostButton");
                        if (b != null) StartCoroutine(QuickTap(ScreenCentre(b)));
                    }
                }
                if (t > nextShot && shots < Mathf.Max(0, _plan.shots)) { nextShot += shotGap; shots++; yield return new WaitForEndOfFrame(); Shoot(); }
                yield return null;
            }
            Lift();
            bool over = _m.DebugState == ScreenState.GameOver;
            if (over && _plan.shots > 0) { yield return new WaitForSecondsRealtime(0.8f); yield return new WaitForEndOfFrame(); Shoot(); }
            ms.Sort(); float sum = 0f; foreach (var v in ms) sum += v;
            float P(float q) => ms.Count == 0 ? 0f : ms[Mathf.Min(ms.Count - 1, (int)(ms.Count * q))];
            _out.AppendFormat(System.Globalization.CultureInfo.InvariantCulture, "run {0}: {1} | {2:0} m in {3:0} s | top {4:0.0} m/s | coins {5} ({16}) | lives {6} | hits {7}{8} | strokes {9} (refused {10}) | boosts {11} | longest air {12:0.0} s | frame ms avg {13:0.0} p99 {14:0.0} max {15:0} (at {17:0} s, {18:0} m)\n",
                run, over ? "ended" : "time up", dist, Time.realtimeSinceStartup - t0, top, coins, over ? 0 : lives, _hits, _lastHit.Length > 0 ? " (last: " + _lastHit + ")" : "", _strokes, _refused, boosts, longestAir, ms.Count > 0 ? sum / ms.Count : 0f, P(0.99f), P(1f), _m.DebugCoinSplit, worstAt, worstM);
        }

        private void StartHazard(string id)
        {
            if (id == "eater") { _m.CheatEater(_m.CheatWorldId); return; }
            if (id == "boss") { var tiers = BossTierSO.LoadAll(); if (tiers.Length > 0) _m.CheatBoss(tiers[0]); return; }
            foreach (var d in Resources.LoadAll<StageEventDefinition>("Stage")) if (d.id == id) { _m.CheatStartEvent(d); return; }
            Debug.LogError("[TouchBot] no hazard called " + id);
        }

        private IEnumerator QuickTap(Vector2 p)
        {
            Touch(TapFinger, TouchPhase.Began, p); yield return new WaitForSecondsRealtime(0.07f); Touch(TapFinger, TouchPhase.Ended, p);
        }

        private void Lift() { if (_pressed) Touch(DrawFinger, TouchPhase.Ended, _last[DrawFinger]); _pressed = false; }

        /// <summary>One frame of drawing: press at the end of the road, drag ahead of the car over gentle hills and towards ink, lift when the brush stops.</summary>
        private void Draw(RoadCar car)
        {
            var road = _m.DebugRoad; var brush = _m.DebugBrush; var cam = Camera.main; float dt = Time.deltaTime;
            if (road == null || brush == null || cam == null || dt <= 0f) return;
            float z = -cam.transform.position.z, right = cam.ViewportToWorldPoint(new Vector3(1f - EdgeMargin, 0.5f, z)).x;
            float limit = Mathf.Min(car.Body.position.x + LookAhead, right);
            _wait -= dt;
            if (!_pressed)
            {
                float fx = road.FrontierMaxX;
                if (_wait > 0f || _m.currentInk < 8f || fx + 0.4f > limit) return;                 // let ink refill; the end of the road must be on screen
                if (!road.TryGetRoadYAtX(fx - 0.2f, out float fy)) fy = Mathf.Clamp(car.Body.position.y - 0.5f, -3f, 3f);
                _tip = _plan.ramps > 0f && _plan.gaps ? new Vector2(fx + RampGap, -_plan.low) : new Vector2(fx + 0.1f, fy); _pressed = true; _pressAge = 0f; _strokes++;
                Touch(DrawFinger, TouchPhase.Began, ToScreen(cam, brush, z)); return;
            }
            _pressAge += dt;
            if (!brush.IsDrawing && _pressAge > 0.12f) { if (_pressAge < 0.3f) _refused++; Lift(); _wait = 0.15f; return; }      // out of ink, a hit, or a start the game refused
            float step = Mathf.Min(FingerSpeed * dt, Mathf.Max(0f, limit - _tip.x));
            if (step > 0f)
            {
                float x = _tip.x + step, y = -_plan.low + _plan.hills * (0.8f * Mathf.Sin(x * 0.18f) + 0.4f * Mathf.Sin(x * 0.07f));
                var ink = NearestInk(x, dt); if (ink != null) y = ink.transform.position.y - 0.4f;
                float steep = MaxSlope;
                if (_plan.ramps > 0f)
                {
                    float at = Mathf.Repeat(x, RampEvery);
                    if (_plan.gaps && at >= RampTo && _tip.y > -_plan.low + 0.5f) { Lift(); _wait = 0.05f; return; }
                    y = -_plan.low + (at > RampFrom && at < RampTo ? (at - RampFrom) * _plan.ramps : !_plan.gaps && at >= RampTo ? Mathf.Max(0f, (RampTo * 2f - RampFrom - at) * _plan.ramps) : 0f); steep = Mathf.Max(MaxSlope, _plan.ramps);
                }
                _tip = new Vector2(x, Mathf.Clamp(y, _tip.y - steep * step, _tip.y + steep * step));
            }
            Touch(DrawFinger, TouchPhase.Moved, ToScreen(cam, brush, z));                             // the camera moves, so the finger does too
        }

        private Vector2 ToScreen(Camera cam, BrushController brush, float z)
        {
            Vector2 w = brush.PointerMap != null ? brush.PointerMap(_tip) : _tip;                     // Mirror Road: its own inverse
            Vector3 s = cam.WorldToScreenPoint(new Vector3(w.x, w.y, 0f));
            return new Vector2(Mathf.Clamp(s.x, 1f, cam.pixelWidth - 1f), Mathf.Clamp(s.y, 1f, cam.pixelHeight - 1f));
        }

        private Collectible NearestInk(float x, float dt)
        {
            _itemsAge -= dt; if (_items == null || _itemsAge <= 0f) { _items = FindObjectsByType<Collectible>(FindObjectsSortMode.None); _itemsAge = 0.25f; }
            Collectible best = null;
            foreach (var c in _items) if (c != null && c.itemType == Collectible.Type.Ink && c.transform.position.x > x - 0.5f && c.transform.position.x < x + 14f && (best == null || c.transform.position.x < best.transform.position.x)) best = c;
            return best;
        }

        // ---------------------------------------------------------------- pictures and summary
        private void Shoot()
        {
            var full = ScreenCapture.CaptureScreenshotAsTexture(); if (full == null) return;
            int w = 480, h = Mathf.Max(1, w * full.height / Mathf.Max(1, full.width));
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);      // the capture already holds display colours Graphics.Blit(full, rt);
            var t = Read(rt, w, h); RenderTexture.ReleaseTemporary(rt); Destroy(full);
            if (IsBlack(t) && Camera.main != null) { Destroy(t); _cameraShots = true; t = CameraShot(w, h); }       // the Editor window is hidden
            _shots.Add(t);
        }

        /// <summary>The game camera with the overlay UI drawn on top: works while the Editor window is hidden. The canvases are lent to the camera for this one picture.</summary>
        private static Texture2D CameraShot(int w, int h)
        {
            var cam = Camera.main; var old = cam.targetTexture; var lent = new List<Canvas>(); int top = SortingLayer.layers[SortingLayer.layers.Length - 1].id;
            var full = RenderTexture.GetTemporary(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            cam.targetTexture = full;
            foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay && c.isActiveAndEnabled) { lent.Add(c); c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = 1f; c.sortingLayerID = top; c.sortingOrder += 20000; }
            Canvas.ForceUpdateCanvases(); cam.Render(); cam.targetTexture = old;
            foreach (var c in lent) { c.sortingOrder -= 20000; c.sortingLayerID = 0; c.worldCamera = null; c.renderMode = RenderMode.ScreenSpaceOverlay; }
            var small = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Graphics.Blit(full, small);
            var t = Read(small, w, h); RenderTexture.ReleaseTemporary(small); RenderTexture.ReleaseTemporary(full); return t;
        }

        // ---------------------------------------------------------------- the film: splash, intro, wipes, start, results, retry
        private IEnumerator Film(string name, float seconds, float gap = 0.12f)
        {
            float t0 = Time.realtimeSinceStartup, next = 0f; var times = new StringBuilder();
            while (_shots.Count < 40)
            {
                float t = Time.realtimeSinceStartup - t0; if (t > seconds) break;
                if (t >= next) { next = t + gap; yield return new WaitForEndOfFrame(); if (Camera.main != null) { _shots.Add(CameraShot(400, 400 * Screen.height / Mathf.Max(1, Screen.width))); times.Append(t.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)); var car = RoadGameManager.Instance != null ? RoadGameManager.Instance.DebugCar : null; if (car != null && car.Body != null) times.AppendFormat(System.Globalization.CultureInfo.InvariantCulture, "[{0:0.0},{1:0.00} v {2:0.0},{3:0.0} t {4:0.00}]", car.Body.position.x, car.Body.position.y, car.Body.linearVelocity.x, car.Body.linearVelocity.y, Time.time); times.Append(' '); } }
                yield return null;
            }
            Directory.CreateDirectory(_plan.outDir); SaveSheet(Path.Combine(_plan.outDir, "film-" + name + ".jpg"), 5);
            _out.Append("film ").Append(name).Append(": ").Append(times).Append('\n');
            foreach (var s in _shots) Destroy(s); _shots.Clear();
        }

        private void SetBest(float metres) { typeof(RoadGameManager).GetField("_bestScore", BindingFlags.NonPublic | BindingFlags.Instance)?.SetValue(_m, metres); }

        private IEnumerator FilmRoutine()
        {
            Application.logMessageReceived += OnLog;
            yield return Film("1-splash-intro", 4.2f, 0.14f);
            while (RoadGameManager.Instance == null || Find<HomeScreen>("playButton") == null) yield return null;
            _m = RoadGameManager.Instance; _oldGod = _m.CheatGod; _oldInk = _m.CheatInfInk; Application.logMessageReceived -= OnLog; BeginInput(); yield return null;
            StartCoroutine(Tap<HomeScreen>("garageButton", () => _m.DebugState == ScreenState.GarageMenu)); yield return Film("2-home-to-garage", 1.3f, 0.06f);
            StartCoroutine(Tap<GarageScreen>("backButton", () => _m.DebugState == ScreenState.HomeDashboard)); yield return Film("3-garage-to-home", 1.3f, 0.06f);
            yield return new WaitForSecondsRealtime(0.5f);
            StartCoroutine(Tap<HomeScreen>("playButton", () => _m.DebugState == ScreenState.Playing)); yield return Film("4-start", 2.6f, 0.12f);
            SetBest(0f); yield return UntilOver(); yield return Film("5-new-record", 2.4f, 0.12f);
            StartCoroutine(Tap<ResultScreen>("retryButton", () => _m.DebugState == ScreenState.Playing)); yield return Film("6-retry", 1.3f, 0.08f);
            SetBest(99999f); yield return UntilOver(); yield return Film("7-game-over", 2.0f, 0.12f);
            Finish("");
        }

        private IEnumerator UntilOver() { for (float end = Time.realtimeSinceStartup + 60f; _m.DebugState == ScreenState.Playing && Time.realtimeSinceStartup < end;) yield return null; }

        private void SaveSheet(string path, int cols)
        {
            if (_shots.Count == 0) return;
            cols = Mathf.Min(cols, _shots.Count); int rows = (_shots.Count + cols - 1) / cols, w = _shots[0].width, h = _shots[0].height;
            var sheet = new Texture2D(cols * w, rows * h, TextureFormat.RGB24, false); sheet.SetPixels32(new Color32[cols * w * rows * h]);
            for (int i = 0; i < _shots.Count; i++) if (_shots[i].width == w && _shots[i].height == h) sheet.SetPixels32((i % cols) * w, (rows - 1 - i / cols) * h, w, h, _shots[i].GetPixels32());
            File.WriteAllBytes(path, sheet.EncodeToJPG(85)); Destroy(sheet);
        }

        private static Texture2D Read(RenderTexture rt, int w, int h)
        {
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply();
            RenderTexture.active = prev; return t;
        }

        private static bool IsBlack(Texture2D t)
        {
            var px = t.GetPixels32(); for (int i = 0; i < px.Length; i += 97) if (px[i].r + px[i].g + px[i].b > 24) return false; return true;
        }

        private void Finish(string problem)
        {
            if (problem.Length > 0) _out.Append(problem).Append('\n');
            _out.Append("vehicle ").Append(_m != null ? _m.CheatVehicleId : "?").Append(", world ").Append(_m != null ? _m.CheatWorldId : "?").Append(_plan.god ? ", god mode" : "").Append(_plan.ink ? ", endless ink" : "").Append('\n');
            _out.Append("errors: ").Append(_errorCount); foreach (var e in _errors) _out.Append("\n  ").Append(e); _out.Append('\n');
            Directory.CreateDirectory(_plan.outDir);
            if (_shots.Count > 0)
            {
                string path = Path.Combine(_plan.outDir, "shots.jpg"); SaveSheet(path, _shots.Count > 12 ? 4 : 3);
                _out.Append("pictures: ").Append(path).Append(_cameraShots ? " (game window was hidden: drawn by the camera)\n" : "\n");
            }
            Summary = _out.ToString(); Done = true; Destroy(gameObject);
        }
    }
}
#endif
