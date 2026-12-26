using UnityEngine;

namespace RoadBuilderGame.UI
{
    /// <summary>The plain arithmetic behind the UI motion: no Unity objects, no tweens, so it can be tested on its own.</summary>
    public static class MotionMath
    {
        /// <summary>When entry number <paramref name="index"/> of a staggered list starts.</summary>
        public static float StaggerAt(float first, float gap, int index) { return first + gap * Mathf.Max(0, index); }

        /// <summary>How long a number counts up: longer for bigger amounts, always inside the limits, nothing for nothing.</summary>
        public static float CountTime(int amount, float perSecond, float min, float max)
        {
            if (amount <= 0) return 0f;
            return Mathf.Clamp(amount / Mathf.Max(1f, perSecond), min, max);
        }

        public static int LineCount(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            int n = 1;
            for (int i = 0; i < text.Length; i++) if (text[i] == '\n') n++;
            return n;
        }

        /// <summary>Unity reports 0 to 0.9 while a scene loads; the last tenth is its activation.</summary>
        public static float LoadFraction(float progress, bool ready) { return ready ? 1f : Mathf.Clamp01(progress / 0.9f); }

        /// <summary>Where a burst piece is at <paramref name="t"/> (0 to 1): thrown out in its own direction, slowed by air, pulled down.</summary>
        public static Vector2 BurstOffset(int index, int count, float t, float reach, float fall)
        {
            float angle = (index + 0.5f) / Mathf.Max(1, count) * Mathf.PI * 2f;
            float strength = 0.65f + 0.35f * ((index * 7) % 5) / 4f;
            float outward = 1f - (1f - t) * (1f - t) * (1f - t);
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (reach * strength * outward) + Vector2.down * (fall * t * t);
        }

        /// <summary>
        /// Size of the wipe stroke so that its solid part (shares of the picture) covers the whole view with some overscan.
        /// The painted shape may be squeezed sideways up to <paramref name="maxSqueeze"/>, never so far that a gap opens.
        /// </summary>
        public static Vector2 StrokeSize(Vector2 view, Rect solid, float aspect, float overscan, float maxSqueeze)
        {
            float grow = 1f + 2f * overscan;
            float h = view.y * grow / Mathf.Max(0.05f, solid.height);
            float w = Mathf.Max(view.x * grow / Mathf.Max(0.05f, solid.width), h * aspect / Mathf.Max(1f, maxSqueeze));
            return new Vector2(w, h);
        }
    }
}
