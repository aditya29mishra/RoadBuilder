using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>Own pictures of the hidden items, drawn once in code: a golden cog and a striped balloon with a gift box.</summary>
    public static class SecretShapes
    {
        private static Sprite _cog, _balloon;
        private static Color Over(Color u, Color t) { float a = t.a + u.a * (1f - t.a); if (a <= 0f) return Color.clear; var c = (t * t.a + u * (u.a * (1f - t.a))) / a; c.a = a; return c; }
        private static float Cov(float signedInside) { return Mathf.Clamp01(signedInside + 0.5f); }

        private static Sprite Make(string name, int w, int h, float ppu, System.Func<float, float, Color> f)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = name }; var px = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) px[y * w + x] = f(x + 0.5f - w * 0.5f, y + 0.5f - h * 0.5f);
            tex.SetPixels32(px); tex.Apply(false, true); return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
        }

        public static Sprite Cog()
        {
            if (_cog != null) return _cog;
            return _cog = Make("GoldenCog", 144, 144, 110f, (x, y) =>
            {
                float d = Mathf.Sqrt(x * x + y * y), a = Mathf.Atan2(y, x), tooth = Mathf.Clamp01(Mathf.Cos(a * 8f) * 3f + 0.5f), r = Mathf.Lerp(48f, 63f, tooth);
                var c = new Color(0.36f, 0.2f, 0.05f, Cov(r + 5f - d));
                var gold = Color.Lerp(new Color(0.9f, 0.58f, 0.1f), new Color(1f, 0.9f, 0.4f), Mathf.Clamp01(0.5f + (y - x) / 110f)); if (d > 30f && d < 35f) gold *= 0.82f; gold.a = Cov(r - d);
                c = Over(c, gold); c = Over(c, new Color(0.36f, 0.2f, 0.05f, Cov(21f - d))); if (d < 18f) c = Color.Lerp(c, Color.clear, Cov(16f - d));
                float hx = x + 26f, hy = y - 28f; c = Over(c, new Color(1f, 1f, 0.92f, 0.75f * Mathf.Clamp01(1f - Mathf.Sqrt(hx * hx * 0.5f + hy * hy * 2f) / 13f) * gold.a)); return c;
            });
        }

        public static Sprite Balloon()
        {
            if (_balloon != null) return _balloon;
            return _balloon = Make("GiftBalloon", 128, 256, 110f, (x, y) =>
            {
                float by = y - 62f, d = Mathf.Sqrt(x * x + by * by * 0.78f), inside = 52f - d; Color ink = new Color(0.25f, 0.08f, 0.16f, 1f), c = Color.clear;
                float rope = 1.6f - Mathf.Abs(x - 3f * Mathf.Sin(y * 0.09f)); if (y < 6f && y > -72f) c = Over(c, new Color(0.35f, 0.25f, 0.25f, Cov(rope)));
                c = Over(c, new Color(ink.r, ink.g, ink.b, Cov(inside + 4f))); float stripe = Mathf.Sin(x * Mathf.Lerp(0.115f, 0.2f, Mathf.Abs(by) / 60f)); var skin = stripe > 0f ? new Color(1f, 0.32f, 0.38f) : new Color(1f, 0.95f, 0.88f); skin *= Mathf.Lerp(0.8f, 1f, Mathf.Clamp01((by - x + 60f) / 90f)); skin.a = Cov(inside); c = Over(c, skin);
                float hx = x + 20f, hy = by - 22f; c = Over(c, new Color(1f, 1f, 1f, 0.7f * Mathf.Clamp01(1f - Mathf.Sqrt(hx * hx * 1.6f + hy * hy) / 13f)));
                float gx = Mathf.Abs(x), gy = Mathf.Abs(y + 92f); c = Over(c, new Color(0.12f, 0.12f, 0.3f, Cov(Mathf.Min(28f - gx, 24f - gy)))); c = Over(c, new Color(0.3f, 0.55f, 1f, Cov(Mathf.Min(24.5f - gx, 20.5f - gy))));
                c = Over(c, new Color(1f, 0.85f, 0.25f, Cov(Mathf.Min(Mathf.Max(5f - gx, 5f - gy), Mathf.Min(24.5f - gx, 20.5f - gy))))); return c;
            });
        }
    }
}
