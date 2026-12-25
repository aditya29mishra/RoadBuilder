using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>Small own-made pictures for hazards that have no art file, drawn once in code (no download, no licence question): the hot pepper, a flame ball and a landing target.</summary>
    public static class HazardShapes
    {
        private static Sprite _pepper, _fire, _target, _glow;

        private static Sprite Make(string name, int w, int h, float ppu, System.Func<float, float, Color> f)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = name }; var px = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) px[y * w + x] = f((x + 0.5f) / w * 2f - 1f, (y + 0.5f) / h * 2f - 1f);
            tex.SetPixels32(px); tex.Apply(false, true); return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
        }

        private static Color Over(Color under, Color top) { float a = top.a + under.a * (1f - top.a); if (a <= 0f) return Color.clear; var c = (top * top.a + under * (under.a * (1f - top.a))) / a; c.a = a; return c; }

        /// <summary>A curved red chilli with a green cap and a dark outline, about 1.3 m long.</summary>
        public static Sprite Pepper()
        {
            if (_pepper != null) return _pepper;
            return _pepper = Make("HotPepper", 160, 160, 120f, (x, y) =>
            {
                float best = 9f, at = 0f; const int n = 26;                                    // distance to a tapered curve
                for (int i = 0; i <= n; i++) { float t = i / (float)n, cx = Mathf.Lerp(-0.62f, 0.72f, t), cy = 0.32f - 1.15f * t * t + 0.42f * t, r = Mathf.Lerp(0.3f, 0.035f, t * t * 0.8f + t * 0.2f); float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r; if (d < best) { best = d; at = t; } }
                float outline = Mathf.Clamp01((0.075f - best) * 45f), body = Mathf.Clamp01(-best * 45f);
                float hx = x + 0.28f, hy = y - 0.36f, shine = Mathf.Clamp01(1f - Mathf.Sqrt(hx * hx * 1.2f + hy * hy * 14f) * 2.6f);
                var red = Color.Lerp(new Color(0.95f, 0.13f, 0.1f), new Color(0.72f, 0.03f, 0.07f), Mathf.Clamp01(at * 0.6f + (-y) * 0.5f)); red = Color.Lerp(red, Color.white, shine * 0.75f); red.a = body;
                var col = Over(new Color(0.16f, 0.05f, 0.1f, outline), red);
                float gx = x + 0.7f, gy = y - 0.4f, cap = Mathf.Sqrt(gx * gx * 1.5f + gy * gy) - 0.25f, stemX = x + 0.84f + (y - 0.4f) * 0.35f, stem = Mathf.Max(Mathf.Abs(stemX) - 0.055f, Mathf.Abs(y - 0.7f) - 0.24f), g = Mathf.Min(cap, stem);
                col = Over(col, new Color(0.08f, 0.2f, 0.08f, Mathf.Clamp01((0.06f - g) * 45f))); return Over(col, new Color(0.3f, 0.72f, 0.22f, Mathf.Clamp01(-g * 45f)));
            });
        }

        /// <summary>A burning ball: white-hot core, orange body, ragged red rim. 1 m across.</summary>
        public static Sprite FireBall()
        {
            if (_fire != null) return _fire;
            return _fire = Make("FireBall", 128, 128, 128f, (x, y) =>
            {
                float a = Mathf.Atan2(y, x), d = Mathf.Sqrt(x * x + y * y), rim = 0.86f + 0.07f * Mathf.Sin(a * 7f) + 0.05f * Mathf.Sin(a * 11f + 1f);
                float k = d / rim; var c = k < 0.35f ? Color.Lerp(new Color(1f, 1f, 0.88f), new Color(1f, 0.9f, 0.35f), k / 0.35f) : k < 0.72f ? Color.Lerp(new Color(1f, 0.9f, 0.35f), new Color(1f, 0.5f, 0.08f), (k - 0.35f) / 0.37f) : Color.Lerp(new Color(1f, 0.5f, 0.08f), new Color(0.82f, 0.14f, 0.05f), (k - 0.72f) / 0.28f);
                c.a = Mathf.Clamp01((1f - k) * 14f); return c;
            });
        }

        /// <summary>Soft round glow, white (tint it). 1 m across: overlapping puffs melt into one flame.</summary>
        public static Sprite Glow()
        {
            if (_glow != null) return _glow;
            return _glow = Make("SoftGlow", 64, 64, 64f, (x, y) => { float k = Mathf.Clamp01(1f - Mathf.Sqrt(x * x + y * y)); return new Color(1f, 1f, 1f, k * k * (3f - 2f * k)); });
        }

        /// <summary>Landing target: a ring with a dot and four ticks, white (tint it). 1 m across.</summary>
        public static Sprite Target()
        {
            if (_target != null) return _target;
            return _target = Make("LandingTarget", 160, 160, 160f, (x, y) =>
            {
                float d = Mathf.Sqrt(x * x + y * y), ring = 0.08f - Mathf.Abs(d - 0.8f), dot = 0.2f - d, tick = Mathf.Min(0.055f - Mathf.Min(Mathf.Abs(x), Mathf.Abs(y)), 0.22f - Mathf.Abs(d - 0.52f));
                float m = Mathf.Max(ring, Mathf.Max(dot, tick)); return new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Clamp01(m * 30f) + (d < 0.8f ? 0.22f : 0f)));
            });
        }
    }
}
