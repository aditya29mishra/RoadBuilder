using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// The small signs of life around the car: wheel dust, landing dust and shake, boost flames. It listens to the car and asks <see cref="ParticleManager"/> for puffs.
    /// No rules, no allocation. The manager creates one and binds it to each new car.
    /// </summary>
    public sealed class CarFeel
    {
        private static readonly Color Dust = new Color(0.96f, 0.92f, 0.83f, 0.62f), Flame = new Color(1f, 0.62f, 0.18f, 0.9f), Hot = new Color(1f, 0.93f, 0.55f, 0.95f);
        private readonly GameplayTuning _t; private readonly GameCameraRig _camera; private readonly AudioDirector _audio;
        private RoadCar _car; private float _next, _nextFlame;

        public CarFeel(GameplayTuning tuning, GameCameraRig camera, AudioDirector audio) { _t = tuning; _camera = camera; _audio = audio; }

        public void Bind(RoadCar car)
        {
            if (_car != null) _car.Landed -= OnLanded;
            _car = car; _next = _nextFlame = 0f;
            if (car == null) return;
            car.SpeedLimits = _t.speedLimits; car.SquashSeconds = _t.landingSquashSeconds; car.SquashAmount = _t.landingSquashAmount;
            car.Landed += OnLanded;
        }

        public void Tick(float dt, bool boosting)
        {
            var fx = ParticleManager.Instance;
            if (fx == null || _car == null || _car.Body == null) return;
            var v = _car.Body.linearVelocity; float speed01 = Mathf.Clamp01(v.x / Mathf.Max(1f, _t.maxSpeed));
            _next -= dt * speed01; _nextFlame -= dt;
            if (_next <= 0f && speed01 > 0.15f && _car.IsGrounded)
            {
                _next = _t.dustInterval;
                fx.SpawnPuff(_car.RearContact, new Vector2(v.x * 0.35f - Random.Range(0.6f, 1.6f), Random.Range(0.3f, 1.1f)), Dust, Random.Range(0.22f, 0.42f), 0.5f);
            }
            if (boosting && _nextFlame <= 0f)
            {
                _nextFlame = 0.03f;
                fx.SpawnPuff(_car.Exhaust, new Vector2(v.x * 0.5f - Random.Range(2f, 4f), Random.Range(-0.5f, 0.6f)), Random.value < 0.4f ? Hot : Flame, Random.Range(0.3f, 0.5f), 0.32f);
            }
        }

        /// <summary>A small cloud from the tyres of any car. <paramref name="direction"/> -1 = thrown back by the rear wheel (launch), +1 = pushed ahead by the front wheel (braking).</summary>
        public void Kick(RoadCar car, int puffs, float direction)
        {
            var fx = ParticleManager.Instance;
            if (fx == null || car == null || car.Body == null) return;
            Vector2 p = direction < 0f ? car.RearContact : car.FrontContact;
            for (int i = 0; i < puffs; i++)
                fx.SpawnPuff(p, new Vector2(direction * Random.Range(0.8f, 3.2f), Random.Range(0.3f, 1.4f)), Dust, Random.Range(0.28f, 0.55f), 0.55f);
        }

        private void OnLanded(float air, float hit)
        {
            _audio?.Land(hit);
            if (hit > 0.35f) _camera.Shake(0.10f * hit, 0.18f);
            var fx = ParticleManager.Instance; if (fx == null) return;
            int n = 3 + Mathf.RoundToInt(5f * hit); Vector2 p = _car.RearContact, q = _car.FrontContact; float vx = _car.Body.linearVelocity.x * 0.4f;
            for (int i = 0; i < n; i++)
            {
                fx.SpawnPuff(p, new Vector2(vx - Random.Range(1f, 3.5f) * hit, Random.Range(0.4f, 1.8f) * hit), Dust, Random.Range(0.3f, 0.6f), 0.55f);
                fx.SpawnPuff(q, new Vector2(vx + Random.Range(0.5f, 2.5f) * hit, Random.Range(0.4f, 1.6f) * hit), Dust, Random.Range(0.25f, 0.5f), 0.5f);
            }
        }
    }
}
