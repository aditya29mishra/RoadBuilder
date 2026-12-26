using System;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// Runs the Easter eggs and hidden items of <see cref="SecretTuning"/>: remembers what was found (profile counters), hides a golden cog in every world, flies a gift balloon now and then,
    /// watches odd distances, long jumps and dodges, and lets the player tickle the car on the home screen. Plain class owned by the manager; effects go out through delegates.
    /// </summary>
    public sealed class SecretHunt
    {
        private const string Key = "secret:", CogKey = "secret:cog:";
        private readonly SecretTuning _t; private readonly RoadBuilder _road; private readonly Func<PlayerProfile> _profile; private readonly int _worlds;
        private string _world = ""; private float _startX, _cogX, _balloonX, _air, _lastM, _time; private int _dodges, _tickle; private float _tickleLeft; private bool _cogOn, _balloonOn, _cogDone, _balloonDone, _airPaid;
        private Transform _cog, _balloon; private RoB0Fx _fx; private float _spark; private uint _rs = 99u;

        /// <summary>Label, coins, gems, first time. The manager pays, saves and shows it.</summary>
        public Action<string, int, int, bool> Reward = (l, c, g, f) => { };
        public Action<string> Say = s => { };
        public Action<Vector2> Pop = p => { };

        public SecretHunt(SecretTuning t, RoadBuilder road, Func<PlayerProfile> profile, int worlds) { _t = t; _road = road; _profile = profile; _worlds = worlds; }

        public int Total => _t.secrets.Count + _worlds;
        public int FoundCount
        {
            get
            {
                var p = _profile(); if (p == null || p.counters == null) return 0;
                int n = 0; for (int i = 0; i < p.counters.Count; i++) if (p.counters[i].count > 0 && p.counters[i].id != null && p.counters[i].id.StartsWith(Key, StringComparison.Ordinal)) n++; return n;
            }
        }
        public bool Has(string id) { return _profile().Counter(Key + id) > 0; }

        /// <summary>A secret was triggered. Pays and announces it the first time only.</summary>
        public bool Find(string id)
        {
            var d = _t.Find(id); if (d == null || Has(id)) return false;
            _profile().AddCounter(Key + id, 1); Announce(d.title, d.coins, d.gems); return true;
        }

        private void Announce(string title, int coins, int gems) { Reward("SECRET " + FoundCount + "/" + Total + ": " + title, coins, gems, true); }

        // ------------------------------------------------------------------ a run
        public void BeginRun(string worldId, float startX, uint seed)
        {
            Stop(); _world = worldId ?? ""; _startX = startX; _cogX = startX + _t.CogAt(_world); _cogDone = _profile().Counter(CogKey + _world) > 0; _rs = seed | 1u;
            _balloonDone = Rand() >= _t.balloonChance; _balloonX = startX + _t.balloonMinM + Rand() * _t.balloonSpanM;
        }

        public void Stop()
        {
            _cogOn = _balloonOn = _airPaid = false; _cogDone = _balloonDone = true; _air = _lastM = 0f; _dodges = 0;
            if (_cog != null) _cog.gameObject.SetActive(false); if (_balloon != null) _balloon.gameObject.SetActive(false); _fx?.Clear();
        }

        /// <summary>A checkpoint or revive moved the car: nothing it jumped over counts as passed.</summary>
        public void OnJumped(float distanceM) { _lastM = distanceM; _air = 0f; }
        public void OnChaseStart() { _dodges = 0; }
        public void OnDodged() { if (++_dodges >= _t.matadorDodges) Find(SecretTuning.Matador); }

        public void Tick(float dt, Vector2 car, float distanceM, bool grounded, bool falling)
        {
            _time += dt; _fx?.Tick(dt);
            // odd distances
            for (int i = 0; i < _t.secrets.Count; i++)
            {
                var d = _t.secrets[i]; if (d.atMetres <= 0 || _lastM >= d.atMetres || distanceM < d.atMetres) continue;
                if (!Find(d.id) && d.line.Length > 0) Say(d.line);
            }
            _lastM = Mathf.Max(_lastM, distanceM);
            // a really long jump (landing on the road counts it, so a fall into the chasm does not)
            if (!grounded && !falling) _air += dt; else { if (grounded && _air >= _t.bigAirSeconds && !_airPaid) { _airPaid = true; Find(SecretTuning.BigAir); } _air = 0f; }

            if (!_cogDone) TickCog(dt, car);
            if (!_balloonDone) TickBalloon(dt, car);
        }

        private void TickCog(float dt, Vector2 car)
        {
            if (!_cogOn)
            {
                if (car.x < _cogX - _t.cogShowAheadM) return;
                if (car.x > _cogX) { _cogDone = true; return; }
                if (_cog == null) { _cog = SpriteFactory.CreateSprite("GoldenCog", null, SecretShapes.Cog(), Color.white, 9).transform; Fx(); }
                _cogOn = true; _cog.position = new Vector3(_cogX, _t.cogHeight, 0f); _cog.gameObject.SetActive(true);
            }
            float ground = _road.TryGetRoadYAtX(_cogX, out float ry) ? ry : _cog.position.y - _t.cogHeight; Vector2 p = _cog.position;
            if (car.x < _cogX - 12f) p.y = Mathf.Lerp(p.y, ground + _t.cogHeight, 2f * dt);                   // settles above the road early, then stays put so a drawn ramp can reach it
            _cog.position = p; _cog.Rotate(0f, 0f, 70f * dt); _cog.localScale = Vector3.one * (1f + 0.07f * Mathf.Sin(_time * 4f));
            if ((_spark -= dt) <= 0f) { _spark = 0.16f; float a = Rand() * 6.2832f; _fx.Emit(p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 0.7f, new Vector2(0f, 0.5f), 0.6f, 0.22f, 0.02f, new Color(1f, 0.95f, 0.6f, 0.95f)); }
            if (Vector2.Distance(car, p) <= _t.cogReach)
            {
                _cogDone = true; _cogOn = false; _cog.gameObject.SetActive(false); Pop(p); _profile().AddCounter(CogKey + _world, 1); Announce("GOLDEN COG", _t.cogCoins, _t.cogGems);
            }
            else if (car.x > _cogX + 14f) { _cogDone = true; _cogOn = false; _cog.gameObject.SetActive(false); }
        }

        private void TickBalloon(float dt, Vector2 car)
        {
            if (!_balloonOn)
            {
                if (car.x < _balloonX - 26f) return;
                if (car.x > _balloonX) { _balloonDone = true; return; }
                if (_balloon == null) { _balloon = SpriteFactory.CreateSprite("GiftBalloon", null, SecretShapes.Balloon(), Color.white, 9).transform; Fx(); }
                _balloonOn = true; _balloon.position = new Vector3(_balloonX, car.y + _t.balloonHeight, 0f); _balloon.gameObject.SetActive(true);
            }
            Vector2 p = _balloon.position; p.x -= 0.8f * dt; p.y += 0.5f * Mathf.Cos(_time * 1.6f) * dt; _balloon.position = p; _balloon.localRotation = Quaternion.Euler(0f, 0f, 6f * Mathf.Sin(_time * 1.9f));
            if (Vector2.Distance(car, p) <= _t.balloonReach)
            {
                _balloonDone = true; _balloonOn = false; _balloon.gameObject.SetActive(false); Pop(p);
                for (int i = 0; i < 26; i++) { float a = Rand() * 6.2832f, v = 2f + 5f * Rand(); _fx.Emit(p, new Vector2(Mathf.Cos(a) * v, Mathf.Sin(a) * v + 2f), 1.1f, 0.24f, 0.12f, Color.HSVToRGB(Rand(), 0.75f, 1f), 7f); }
                if (!Find(SecretTuning.Balloon)) Reward("BALLOON GIFT", _t.balloonCoins, 0, false);
            }
            else if (car.x > p.x + 16f) { _balloonDone = true; _balloonOn = false; _balloon.gameObject.SetActive(false); }
        }

        // ------------------------------------------------------------------ home screen: tickle the car
        private TapBurst _taps;
        public void LeaveHome() { _taps?.Clear(); }
        /// <summary>Call every frame on the home screen. Returns the hop speed when the tap at <paramref name="world"/> tickled the car, else 0.</summary>
        public float TickHome(float dt, bool tapped, Vector2 world, Vector2 car, string worldId)
        {
            _fx?.Tick(dt); _taps?.Tick(dt); if (_tickleLeft > 0f) { _tickleLeft -= dt; if (_tickleLeft <= 0f) _tickle = 0; }
            if (!tapped) return 0f;
            if (_taps == null) _taps = new TapBurst();
            bool onCar = Vector2.Distance(world, car) <= _t.tickleReach; _taps.Burst(worldId, world, onCar);
            if (!onCar) return 0f;
            _tickle++; _tickleLeft = _t.tickleWindow; Fx();
            if (_tickle < _t.tickles) return _t.tickleHop;
            _tickle = 0; Pop(car); Find(SecretTuning.Tickle); return _t.tickleHop * 1.9f;
        }

        private void Fx() { if (_fx == null) _fx = new RoB0Fx(SpriteFactory.Circle); }
        private float Rand() { _rs = _rs * 1664525u + 1013904223u; return ((_rs >> 8) & 0xFFFF) / 65536f; }
    }
}
