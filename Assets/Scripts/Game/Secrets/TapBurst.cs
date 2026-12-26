using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>The little things that jump out of the finger in the menu: shells at the beach, leaves in autumn, bubbles only under water (<see cref="TapEffects"/>). A fixed pool, no allocations per tap. Looks only.</summary>
    public sealed class TapBurst
    {
        private struct Bit { public SpriteRenderer sr; public Transform t; public Vector2 pos, vel; public float age, life, size, phase, angle, spin; public TapMotion m; public bool on; }

        private const int Size = 30, Order = 60; private const float PopTime = 0.14f, GrowTime = 0.16f, FadeShare = 0.28f;
        private readonly TapEffects _set = TapEffects.Load();
        private readonly Bit[] _b = new Bit[Size];
        private readonly Sprite[] _things = new Sprite[TapEffects.Pictures], _bubbles = new Sprite[4];
        private string _worldId; private TapWorld _world; private bool _known;
        private int _next, _look;

        public TapBurst()
        {
            var root = RuntimeParts.Group("TapBurst");
            for (int i = 0; i < Size; i++)
            {
                var sr = SpriteFactory.CreateSprite("Tap" + i, root, null, Color.white, Order); sr.enabled = false;
                _b[i] = new Bit { sr = sr, t = sr.transform };
            }
        }

        private void Use(string worldId)
        {
            if (_worldId == worldId) return;
            Clear(); _worldId = worldId; _known = _set.TryWorld(worldId, out _world);
            for (int i = 0; i < _things.Length; i++) _things[i] = _known ? Resources.Load<Sprite>(TapEffects.Picture(worldId, i)) : null;
            if (_known && _world.bubbles && _bubbles[0] == null) for (int i = 0; i < _bubbles.Length; i++) _bubbles[i] = Resources.Load<Sprite>("RoadBuilder/Bubbles/bubble_" + i);
        }

        public void Burst(string worldId, Vector2 at, bool onCar)
        {
            Use(worldId); if (!_known) return;
            int count = onCar ? _set.onCar : _set.elsewhere;
            for (int n = 0; n < count; n++)
            {
                bool bubble = _world.bubbles && n % 2 == 0;
                var look = bubble ? _bubbles[Random.Range(0, 3)] : _things[_look++ % _things.Length]; if (look == null) continue;
                ref var b = ref _b[_next]; _next = (_next + 1) % Size;
                b.m = _set.Motion(bubble ? TapMotionKind.Bubble : _world.motion);
                b.size = Random.Range(b.m.size.x, b.m.size.y); b.life = Random.Range(b.m.life.x, b.m.life.y); b.age = -0.025f * n; b.phase = Random.value * 6.28f; b.on = true;
                b.angle = Random.Range(-14f, 14f); b.spin = Random.Range(-b.m.spin, b.m.spin);
                // Fanned out evenly, so a tap is a full burst and never a clump.
                float a = (((n + Random.value) / count) * 2f - 1f) * b.m.spread * Mathf.Deg2Rad;
                b.vel = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * Random.Range(b.m.speed.x, b.m.speed.y); b.pos = at + Random.insideUnitCircle * 0.2f;
                b.sr.sprite = look; b.sr.enabled = false;
            }
        }

        public void Tick(float dt)
        {
            for (int i = 0; i < Size; i++)
            {
                ref var b = ref _b[i]; if (!b.on) continue;
                b.age += dt; if (b.age < 0f) continue;
                bool bubble = b.m.kind == TapMotionKind.Bubble, pop = bubble && b.age >= b.life;
                if (b.age >= b.life + (bubble ? PopTime : 0f)) { b.on = false; b.sr.enabled = false; continue; }
                b.sr.enabled = true;
                float grow = Mathf.Clamp01(b.age / GrowTime), k = grow * (1f + 0.25f * Mathf.Sin(grow * Mathf.PI)), alpha = 1f, wobble = 0f;
                if (pop) { b.sr.sprite = _bubbles[3]; float p = (b.age - b.life) / PopTime; k = 1.1f + 0.5f * p; alpha = 1f - p; }
                else
                {
                    b.vel *= Mathf.Max(0f, 1f - b.m.drag * dt); b.vel.y -= b.m.gravity * dt; b.pos += b.vel * dt; b.angle += b.spin * dt;
                    if (bubble) wobble = 0.06f * Mathf.Sin(b.age * 9f + b.phase);
                    else { float left = Mathf.Clamp01((1f - b.age / b.life) / FadeShare); k *= 0.4f + 0.6f * left; alpha = left; }
                    if (b.m.beat > 0f) k *= 1f + b.m.beat * Mathf.Sin(b.age * 18f);
                }
                float swing = b.age * b.m.swayRate * 6.28f + b.phase;
                b.t.position = b.pos + new Vector2(b.m.sway * grow * Mathf.Sin(swing), 0f);
                b.t.rotation = Quaternion.Euler(0f, 0f, b.angle + (b.m.sway > 0.1f ? 14f * Mathf.Cos(swing) : 0f));
                b.t.localScale = new Vector3(b.size * k * (1f + wobble), b.size * k * (1f - wobble), 1f);
                b.sr.color = new Color(1f, 1f, 1f, alpha);
            }
        }

        public void Clear() { for (int i = 0; i < Size; i++) { _b[i].on = false; if (_b[i].sr != null) _b[i].sr.enabled = false; } }
    }
}
