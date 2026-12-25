using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// Meteor storm hazard. After a start distance, every few seconds a strike is aimed at where the car will be:
    /// a pulsing red marker on the ground warns, then a rock falls and explodes. Inside the blast radius the car is hit
    /// (the manager treats it like any crash, so a shield absorbs it); inside the near-miss radius the player earns a bonus.
    /// Plain class owned by the manager; creates only a few small sprites and reuses nothing else.
    /// </summary>
    public sealed class MeteorSpawner
    {
        private sealed class Strike
        {
            public Transform marker, rock; public SpriteRenderer rockSr; public bool falling, landed; public float after;
            public SpriteRenderer markerSr;
            public Vector2 target;
            public float age, warn;
        }

        private const float FallSeconds = 0.4f;                              // the last part of the fall after the warning; the strike time did not change
        private const float SeenSeconds = 1.05f, DropHeight = 15f, DropSide = 8f, ScorchSeconds = 1.8f, BallSize = 1.7f;      // the fireball is visible this long, comes in from the upper right, and leaves a burning spot
        private readonly Stack<Strike> _free = new Stack<Strike>(4); private RoB0Fx _fx; private uint _rs = 77u; private float _puff;
        /// <summary>Raised when the fireball comes into view (its falling sound).</summary>
        public event Action Falling;

        private readonly GameplayTuning _t;
        private readonly RoadBuilder _road;
        private readonly List<Strike> _live = new List<Strike>(4);
        private float _nextIn;

        // Stage-driven mode (GameplayTuning.stageEvents): strikes happen only inside the EVT-METEOR window, at the event's interval and count, from a seeded generator.
        // Off (default for the old game): the legacy distance start and UnityEngine.Random are used and nothing below runs.
        private bool _windowOn;
        private float _winMin, _winMax;
        private int _winLeft;
        private Pcg32 _rng;
        /// <summary>True while the stage director owns the spawner.</summary>
        public bool StageDriven;
        /// <summary>Asked before every strike in stage mode (the director's CanSpawnHazard plus the respawn rules).</summary>
        public Func<bool> CanStrike;

        /// <summary>Raised when a marker appears (play the warning).</summary>
        public event Action Warned;
        /// <summary>Raised on impact with the blast centre; <c>hit</c> is true when the car is inside the blast.</summary>
        public event Action<Vector2, bool> Impacted;
        /// <summary>Raised when a strike landed close to the car but missed it.</summary>
        public event Action NearMissed;
        /// <summary>Raised with the centre distance of a near miss (stage mode uses it for the perfect test).</summary>
        public event Action<float> NearMissedAt;

        public MeteorSpawner(RoadBuilder road, GameplayTuning tuning) { _road = road; _t = tuning; }

        public void Reset()
        {
            foreach (var s in _live) Recycle(s);
            _live.Clear(); _fx?.Clear();
            _nextIn = 3f;
            _windowOn = false; _winLeft = 0;
        }

        /// <summary>Stage mode: the meteor window opened. The first strike comes one interval after the effect starts (never before the warning signals finished).</summary>
        public void BeginWindow(float intervalMin, float intervalMax, int maxStrikes, uint seed)
        {
            _windowOn = true; _winMin = intervalMin; _winMax = Mathf.Max(intervalMin, intervalMax); _winLeft = maxStrikes;
            _rng = new Pcg32(seed);
            _nextIn = NextInterval();
        }

        public void EndWindow() { _windowOn = false; }
        public bool WindowOpen => _windowOn;
        public int StrikesLeft => _winLeft;

        /// <summary>The car respawned: markers in the air are cleared and the next strike waits one full interval.</summary>
        public void OnRespawn()
        {
            _clearLive = true;      // applied at the start of the next Tick: a strike that hits the car raises this from inside Tick's own loop over the live list
            if (_windowOn) _nextIn = _winMax;
        }
        private bool _clearLive;

        private float NextInterval() { return _winMin + (_winMax - _winMin) * _rng.NextFloat01(); }
        private float Jitter() { return StageDriven ? (_rng.NextFloat01() * 2f - 1f) * 2.5f : UnityEngine.Random.Range(-2.5f, 2.5f); }

        private void Recycle(Strike s) { s.marker.gameObject.SetActive(false); s.rock.gameObject.SetActive(false); _free.Push(s); }

        public void Tick(float dt, RoadCar car, float distance)
        {
            if (car == null || car.Body == null) return;
            if (_clearLive) { foreach (var c in _live) Recycle(c); _live.Clear(); _clearLive = false; }
            if (StageDriven)
            {
                if (_windowOn && _winLeft > 0 && (CanStrike == null || CanStrike()))
                {
                    _nextIn -= dt;
                    if (_nextIn <= 0f) { _nextIn = NextInterval(); _winLeft--; Spawn(car); }
                }
            }
            else if (distance >= _t.meteorStartDistance)
            {
                _nextIn -= dt;
                if (_nextIn <= 0f)
                {
                    _nextIn = UnityEngine.Random.Range(_t.meteorIntervalMin, _t.meteorIntervalMax);
                    Spawn(car);
                }
            }
            _fx?.Tick(dt); _puff -= dt; bool puff = _puff <= 0f; if (puff) _puff = 0.03f;
            for (int i = _live.Count - 1; i >= 0; i--)
            {
                var s = _live[i]; s.age += dt; float hitAt = s.warn + FallSeconds;
                if (s.landed)
                {   // the ground burns for a moment, harmless
                    s.after += dt; float left = 1f - s.after / ScorchSeconds; if (left <= 0f) { Recycle(s); _live.RemoveAt(i); continue; }
                    s.markerSr.color = new Color(0.12f, 0.07f, 0.05f, 0.7f * left);
                    if (puff && left > 0.25f) _fx.Emit(s.target + new Vector2((Rand() - 0.5f) * _t.meteorBlastRadius * 1.6f, 0.1f), new Vector2(0f, 1.6f + 1.4f * Rand()), 0.45f, 1f * left, 0.2f, new Color(1f, 0.45f + 0.35f * Rand(), 0.1f, 0.8f));
                    continue;
                }
                float w = Mathf.Clamp01(s.age / hitAt), pulse = 0.6f + 0.4f * Mathf.Sin(s.age * Mathf.Lerp(9f, 30f, w));                 // the target closes in and blinks faster until the impact
                s.markerSr.color = new Color(1f, Mathf.Lerp(0.55f, 0.15f, w), 0.12f, pulse); float size = _t.meteorBlastRadius * 2f * (1.9f - 0.9f * w); s.marker.localScale = new Vector3(size, size * 0.34f, 1f);
                float seen = Mathf.Min(SeenSeconds, hitAt * 0.8f); if (s.age < hitAt - seen) continue;
                if (!s.falling) { s.falling = true; s.rock.gameObject.SetActive(true); Falling?.Invoke(); }
                float k = Mathf.Clamp01((s.age - (hitAt - seen)) / seen), e = k * (0.35f + 0.65f * k); Vector2 from = s.target + new Vector2(DropSide, DropHeight), pos = Vector2.Lerp(from, s.target, e);
                s.rock.position = pos; s.rock.Rotate(0f, 0f, 420f * dt); s.rock.localScale = Vector3.one * (BallSize * (1f + 0.08f * Mathf.Sin(s.age * 40f)));
                if (puff)
                {
                    Vector2 back = (from - s.target).normalized;
                    for (int j = 0; j < 2; j++) _fx.Emit(pos + back * (0.35f + 0.45f * j), back * 3f, 0.38f, 2.3f, 0.5f, new Color(1f, 0.42f + 0.35f * Rand(), 0.1f, 1f));
                    _fx.Emit(pos + back * 1.3f, back * 1.5f + Vector2.up, 0.6f, 1f, 2.2f, new Color(0.2f, 0.16f, 0.16f, 0.4f));
                }
                if (k >= 1f) Land(s, car);
            }
        }

        private float Rand() { _rs = _rs * 1664525u + 1013904223u; return ((_rs >> 8) & 0xFFFF) / 65535f; }

        private void Spawn(RoadCar car)
        {
            float lead = _t.meteorWarnSeconds + FallSeconds;
            float vx = Mathf.Max(4f, car.Body.linearVelocity.x);
            float x = car.Body.position.x + vx * lead + Jitter();
            float y = _road.TryGetRoadYAtX(x, out float roadY) ? roadY : car.Body.position.y - 0.5f;

            if (_fx == null) _fx = new RoB0Fx(HazardShapes.Glow());
            var s = _free.Count > 0 ? _free.Pop() : null;
            if (s == null)
            {
                s = new Strike(); s.markerSr = SpriteFactory.CreateSprite("MeteorMarker", null, HazardShapes.Target(), Color.white, 12); s.marker = s.markerSr.transform;
                s.rockSr = SpriteFactory.CreateSprite("Fireball", null, HazardShapes.FireBall(), Color.white, 29); s.rock = s.rockSr.transform;
            }
            s.target = new Vector2(x, y); s.warn = _t.meteorWarnSeconds; s.age = s.after = 0f; s.falling = s.landed = false;
            s.markerSr.sprite = HazardShapes.Target(); s.markerSr.color = Color.clear; s.marker.position = new Vector3(x, y + 0.05f, 0f); s.marker.gameObject.SetActive(true); s.rock.gameObject.SetActive(false);
            _live.Add(s);
            Warned?.Invoke();
        }

        private void Land(Strike s, RoadCar car)
        {
            s.landed = true; s.rock.gameObject.SetActive(false); s.markerSr.sprite = SpriteFactory.Circle; s.marker.localScale = new Vector3(_t.meteorBlastRadius * 2f, 0.4f, 1f);
            _fx.Emit(s.target + Vector2.up * 0.4f, Vector2.zero, 0.22f, 1f, _t.meteorBlastRadius * 4f, new Color(1f, 0.93f, 0.65f, 1f)); _fx.Burst(s.target + Vector2.up * 0.4f, 14, 8f, 0.6f, 1.6f, 0.2f, new Color(1f, 0.55f, 0.1f, 0.95f), 9f, ref _rs);
            float d = Vector2.Distance(car.Body.position, s.target);
            bool hit = d <= _t.meteorBlastRadius;
            Impacted?.Invoke(s.target, hit);
            if (!hit && d <= _t.nearMissRadius) { NearMissedAt?.Invoke(d); NearMissed?.Invoke(); }
        }
    }
}
