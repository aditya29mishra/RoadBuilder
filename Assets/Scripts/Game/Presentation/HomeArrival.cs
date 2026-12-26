using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// The first Home after launch: the showcase car drives in from the left, brakes, nods and its driver waves. Presentation only.
    /// The real car is moved (its suspension stays live), so it ends in the same place and pose as on every other visit. Call <see cref="Tick"/> from Update and <see cref="Step"/> from FixedUpdate.
    /// </summary>
    public sealed class HomeArrival
    {
        private enum Phase { Idle, Waiting, Driving, Settling }

        private const float MaxFrame = 1f / 30f;      // loading hitches do not use up the wait
        private readonly GameplayTuning _t; private readonly CarFeel _feel;
        private RoadCar _car; private Phase _phase; private float _time, _dust, _targetX; private bool _visible;

        /// <summary>It was started once in this session (it never plays twice).</summary>
        public bool Played { get; private set; }

        public HomeArrival(GameplayTuning tuning, CarFeel feel) { _t = tuning; _feel = feel; }

        /// <summary>Takes a car that stands at its normal place and lets it arrive there.</summary>
        public void Begin(RoadCar car)
        {
            Cancel();
            Played = true;
            if (car == null || car.Body == null || _t.homeArrivalSeconds <= 0f || _t.homeArrivalMetres <= 0f) return;
            _car = car; _targetX = car.Body.position.x; _time = _dust = 0f;
            car.ShiftX(-_t.homeArrivalMetres); car.Held = true;
            _phase = Phase.Waiting;
        }

        /// <summary>The splash is gone and Home can be seen: the car may start. Without this call it starts by itself after <c>homeArrivalMaxWait</c>.</summary>
        public void HomeVisible() { if (_visible) return; _visible = true; if (_phase == Phase.Waiting) _time = 0f; }

        public void Tick(float dt)
        {
            if (_phase != Phase.Waiting) return;
            if (_car == null) { _phase = Phase.Idle; return; }
            _time += Mathf.Min(dt, MaxFrame);
            if (_time < (_visible ? _t.homeArrivalDelay : _t.homeArrivalMaxWait)) return;
            _time = 0f; _car.Held = false; _phase = Phase.Driving;
        }

        public void Step(float dt)
        {
            if (_phase != Phase.Driving && _phase != Phase.Settling) return;
            if (_car == null || _car.Body == null) { _phase = Phase.Idle; return; }
            if (dt <= 0f) return;
            _time += dt;
            if (_phase == Phase.Settling) { if (_time >= _t.homeArrivalSettleSeconds) Place(); return; }
            float x = _car.Body.position.x;
            if (_time - dt >= _t.homeArrivalSeconds)
            {
                _phase = Phase.Settling; _time = 0f;
                _car.Held = true; _car.Body.angularVelocity -= _t.homeArrivalNod;      // the nose dips and the suspension brings it back
                Wave();
                return;
            }
            float u = _time / _t.homeArrivalSeconds, brake = _t.homeArrivalBrakeShare;
            _car.SetRollSpeed((_targetX - _t.homeArrivalMetres * (1f - Travel01(u, brake)) - x) / dt);      // steers to the curve, so no error is left at the end
            _dust -= dt;
            if (u > 1f - brake && _dust <= 0f) { _dust = _t.dustInterval; _feel.Kick(_car, 1, 1f); }
        }

        /// <summary>Puts the car at its place at once (a tap, or the intro is over). Safe at any time.</summary>
        public void Finish()
        {
            if (_phase == Phase.Idle) return;
            bool early = _phase != Phase.Settling;
            if (_car == null || _car.Body == null) { _phase = Phase.Idle; return; }
            if (early) _car.SetRollSpeed(0f);
            if (early) Wave();
            Place();
        }

        /// <summary>Forgets the car without moving it (it is about to be replaced).</summary>
        public void Cancel()
        {
            if (_phase != Phase.Idle && _car != null) _car.Held = false;
            _phase = Phase.Idle; _car = null;
        }

        private void Place() { _car.ShiftX(_targetX - _car.Body.position.x); Cancel(); }

        private void Wave() { if (_car != null && _car.Driver != null) _car.Driver.Wave(_t.driverWaveSeconds); }

        /// <summary>Share of the way covered at time share <paramref name="u"/>: steady speed, then even braking to a stop over the last <paramref name="brakeShare"/> of the time.</summary>
        public static float Travel01(float u, float brakeShare)
        {
            u = Mathf.Clamp01(u); float b = Mathf.Clamp(brakeShare, 0.05f, 1f), a = 1f - b, v = 1f / (a + b * 0.5f);
            if (u <= a) return v * u;
            float s = u - a; return v * (a + s - s * s / (2f * b));
        }
    }
}
