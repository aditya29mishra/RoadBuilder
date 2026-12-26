using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// Follows the car with look-ahead and keeps the parallax background in step.
    /// The car stands at a fixed share of the screen, the view opens a little with speed and air, and it leans down when the car falls. All numbers are in GameplayTuning.
    /// </summary>
    public sealed class GameCameraRig
    {
        private readonly Camera _cam;
        private readonly BackgroundDirector _background;
        private Vector3 _shakeOffset;
        private float _shakeAmp, _shakeLeft, _shakeTotal;
        private float _followX;      // view centre without the event framing; only ever moves forward in a run
        private float _frameShift, _frameZoom = 1f, _shift, _zoom = 1f, _setSize = -1f, _baseSize; private const float FrameSmooth = 1.6f;

        /// <summary>Framing for a threat behind the car: look <paramref name="shiftBack"/> metres further back at <paramref name="zoom"/> times the size. Eases in and out; (0, 1) is the normal view.</summary>
        public void Frame(float shiftBack, float zoom) { _frameShift = shiftBack; _frameZoom = Mathf.Max(0.5f, zoom); }

        private void TickFrame(bool following)
        {
            if (_cam == null) return;
            if (!Mathf.Approximately(_cam.orthographicSize, _setSize)) _baseSize = _cam.orthographicSize;      // someone chose a new size (screen shape, menu): that is the base from now on
            if (!following) { _close = 1f; _closeT = 1f; _feel = 1f; _shift = 0f; _zoom = 1f; _setSize = -1f; _frameShift = 0f; _frameZoom = 1f; return; }
            float k = 1f - Mathf.Exp(-FrameSmooth * Time.deltaTime); _shift = Mathf.Lerp(_shift, _frameShift, k); _zoom = Mathf.Lerp(_zoom, _frameZoom, k);
            if (Mathf.Abs(_zoom - _frameZoom) < 0.001f) _zoom = _frameZoom;
            if (_closeT < 1f) { _closeT = Mathf.Min(1f, _closeT + Mathf.Min(Time.deltaTime, MaxStep) / _closeSeconds); _close = Mathf.Lerp(_t.startZoom, 1f, Mathf.SmoothStep(0f, 1f, _closeT)); }
            _setSize = _baseSize * _zoom * _feel * _close; _cam.orthographicSize = _setSize;
        }

        // ---- Race start (close on the car, opens during the hold) and game over (closes in a little, real time).
        private const float MaxStep = 1f / 15f;      // a loading hitch does not jump the move
        private float _close = 1f, _closeT = 1f, _closeSeconds = 1f, _overT, _overFromSize; private bool _over; private Vector3 _overFrom, _overTo;

        /// <summary>A run begins: start close and open over <paramref name="holdSeconds"/>. Call when the camera has its normal size, before <see cref="Snap"/>. 0 = no move.</summary>
        public void BeginRun(float holdSeconds)
        {
            if (_cam == null) return;
            _baseSize = _cam.orthographicSize; _feel = 1f; _zoom = 1f; _shift = 0f;
            bool move = holdSeconds > 0f;
            _closeT = move ? 0f : 1f; _close = move ? _t.startZoom : 1f; _closeSeconds = Mathf.Max(0.05f, holdSeconds, _t.startZoomMinSeconds);
            _setSize = _baseSize * _close; _cam.orthographicSize = _setSize;
        }

        /// <summary>The run ended: ease in on the car from whatever was on screen. Call when the camera already has its normal size again.</summary>
        public void BeginGameOver(RoadCar car)
        {
            if (_cam == null || car == null || car.Body == null) return;
            _baseSize = _cam.orthographicSize;
            _overFromSize = _setSize > 0f ? _setSize : _baseSize; _overFrom = _cam.transform.position - _shakeOffset;
            _overTo = Target(car.Body.position, LookAhead(_baseSize) * _t.gameOverZoom, _baseSize * _t.gameOverZoom);
            _over = true; _overT = 0f; _close = 1f; _closeT = 1f;
            _setSize = _overFromSize; _cam.orthographicSize = _setSize;
        }

        /// <summary>Another screen takes over the camera.</summary>
        public void EndGameOver() { if (!_over) return; _over = false; _setSize = -1f; }

        private void TickOver()
        {
            if (_cam == null) return;
            if (!Mathf.Approximately(_cam.orthographicSize, _setSize)) _baseSize = _cam.orthographicSize;      // the screen was turned or resized
            _shift = 0f; _zoom = 1f; _frameShift = 0f; _frameZoom = 1f;
            _overT = Mathf.Min(1f, _overT + Mathf.Min(Time.unscaledDeltaTime, MaxStep) / Mathf.Max(0.05f, _t.gameOverZoomSeconds));
            float k = Mathf.SmoothStep(0f, 1f, _overT);
            _setSize = Mathf.Lerp(_overFromSize, _baseSize * _t.gameOverZoom, k); _cam.orthographicSize = _setSize;
            _cam.transform.position = Vector3.Lerp(_overFrom, _overTo, k);
        }

        private const float LowestY = 1.1f, HighestY = 8.5f;
        private Vector3 Target(Vector2 car, float ahead, float size) => new Vector3(car.x + ahead, ViewY(car.y, size), -10f);

        /// <summary>The view follows the car up, but it never shows anything below the painted ground.</summary>
        private float ViewY(float carY, float size)
        {
            float lowest = LowestY; if (_background != null) lowest = Mathf.Max(lowest, _background.GroundBottomY(_baseSize) + size);
            return Mathf.Clamp(carY + 1.1f, lowest, Mathf.Max(lowest, HighestY));
        }

        private readonly GameplayTuning _t;
        private float _feel = 1f;

        public GameCameraRig(Camera cam, BackgroundDirector background, GameplayTuning tuning)
        {
            _t = tuning;
            _cam = cam;
            _background = background;
        }

        /// <summary>Call from LateUpdate. When <paramref name="following"/> is false only the background is updated.</summary>
        /// <summary>Shakes the camera: amplitude in world units, fading out over the duration (real time, so it also works in slow motion).</summary>
        public void Shake(float amplitude, float seconds)
        {
            if (amplitude < _shakeAmp * (_shakeLeft / Mathf.Max(0.01f, _shakeTotal))) return;   // never replace a bigger shake that is still running
            _shakeAmp = amplitude; _shakeLeft = _shakeTotal = Mathf.Max(0.05f, seconds);
        }

        public void Tick(RoadCar car, bool following)
        {
            if (_cam != null) _cam.transform.position -= _shakeOffset;   // remove last frame's shake so smoothing follows the true position
            _shakeOffset = Vector3.zero;
            if (_shakeLeft > 0f)
            {
                _shakeLeft -= Time.unscaledDeltaTime;
                float k = Mathf.Max(0f, _shakeLeft / _shakeTotal);
                _shakeOffset = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0f) * (_shakeAmp * k);
            }
            TickFeel(car, following);
            if (_over && !following) TickOver(); else TickFrame(following);
            TickFollow(car, following);
            if (_cam != null) _cam.transform.position += _shakeOffset;
        }

        /// <summary>Speed and height open the view a little, slowly in and slowly out, so fast feels fast and a jump keeps the ground in sight.</summary>
        private void TickFeel(RoadCar car, bool following)
        {
            if (!following || car == null || car.Body == null) { _feel = 1f; return; }
            float speed01 = Mathf.InverseLerp(_t.startSpeed, _t.maxSpeed + _t.boostSpeedBonus, car.Body.linearVelocity.x);
            float air01 = car.IsGrounded ? 0f : Mathf.InverseLerp(1f, 6f, Mathf.Abs(car.Body.linearVelocity.y) * 0.5f + 1f);
            float want = 1f + _t.speedZoom * speed01 + _t.airZoom * air01;
            _feel = Mathf.Lerp(_feel, want, 1f - Mathf.Exp(-(want > _feel ? 2.2f : 1.1f) * Time.deltaTime));
        }

        /// <summary>How far the view centre is ahead of the car: the car stands at carScreenX, but never with less than minLookAheadSeconds of road in sight.</summary>
        private float LookAhead() => LookAhead(_cam.orthographicSize / _close) * _close;      // close up, the car keeps its place on the screen

        private float LookAhead(float size)
        {
            float half = size * _cam.aspect;
            float byScreen = half * (1f - 2f * _t.carScreenX);
            float byTime = _t.maxSpeed * _t.minLookAheadSeconds - half;
            return Mathf.Min(Mathf.Max(byScreen, byTime), half * 0.75f);
        }

        private const float CarEdge = 0.84f;      // share of the half width: the car is then 8 percent in from the left edge

        private void TickFollow(RoadCar car, bool following)
        {
            if (_background != null) _background.BaseHalfHeight = following || _over ? _baseSize : 0f;
            if (following && car != null && _cam != null)
            {
                Vector3 currentCam = _cam.transform.position;
                Vector3 carPos = car.Body.position;

                // Camera X follows car smoothly with forward look-ahead
                float ahead = LookAhead(), targetX = carPos.x + ahead;
                // Camera Y is stabilized: follows road or car gently, clamped so the background never whips during a fall
                float size = _cam.orthographicSize, targetY = ViewY(carPos.y, size);

                // The view waits when the car is put back or slows down: the scenery must not run backwards. It gives way only before the car would leave the screen on the left.
                float eased = Mathf.Lerp(_followX, targetX, 7.5f * Time.deltaTime);
                float furthest = carPos.x + Mathf.Max(ahead, _cam.orthographicSize * _cam.aspect * CarEdge);
                _followX = Mathf.Min(Mathf.Max(eased, _followX), Mathf.Max(eased, furthest));
                if (_followX > furthest) _followX = Mathf.Lerp(_followX, furthest, 7.5f * Time.deltaTime);
                float newX = _followX - _shift;
                float newY = Mathf.Lerp(currentCam.y, targetY, 3.5f * Time.deltaTime);
                if (_background != null) newY = Mathf.Max(newY, _background.GroundBottomY(_baseSize) + size);      // also while the view opens faster than it climbs

                _cam.transform.position = new Vector3(newX, newY, -10f);
                _background.Follow(_cam);
            }
            else if (_background != null && _cam != null)
            {
                _followX = _cam.transform.position.x;
                _background.Follow(_cam);
            }
        }

        /// <summary>Jump straight to the car (session start) with no smoothing.</summary>
        public void Snap(RoadCar car)
        {
            if (car == null || _cam == null) return;
            Vector3 pos = car.Body.position;
            pos.z = -10f;
            pos.y = ViewY(pos.y, _cam.orthographicSize);
            pos.x += LookAhead(); _followX = pos.x;
            _cam.transform.position = pos;
        }
    }
}
