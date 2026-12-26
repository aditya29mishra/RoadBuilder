using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// Shows where the next stroke starts: a soft pulsing dot on the end of the drawn road. It flashes when a stroke is accepted, and when ink runs low a bar shows
    /// how many metres the tank can still draw. Looks only: it reads the road and never changes it. Lives in the scene under Road.
    /// </summary>
    public class RoadTipMarker : MonoBehaviour
    {
        [SerializeField] private RoadBuilder road;
        [SerializeField] private SpriteRenderer dot, halo, reachBar;
        [SerializeField] private Color normal = new Color(1f, 1f, 1f, 0.95f), low = new Color(1f, 0.42f, 0.2f, 1f);
        [SerializeField, Tooltip("Metres across.")] private float dotSize = 0.42f, haloSize = 1.15f, barHeight = 0.13f;
        [SerializeField, Tooltip("Below this share of the tank the reach bar shows.")] private float lowInk01 = 0.25f;
        [SerializeField] private float flashSeconds = 0.12f;

        [Header("First-run lesson: a brush shows the drawing move, no words")]
        [SerializeField] private SpriteRenderer lessonBrush, lessonLine;
        [SerializeField] private float lessonSeconds = 1.7f, lessonMetres = 2.4f, lessonRise = 0.5f, lessonLineHeight = 0.3f;
        private float _lessonTime;

        /// <summary>Show the drawing lesson. The game turns it off for good once the player has drawn some road.</summary>
        public bool Lesson { get; set; }

        private float _flash, _lastTip = float.MinValue; private bool _shown = true;

        /// <summary>Call every frame while racing.</summary>
        public void Tick(float ink01, float reachMetres, bool drawing)
        {
            float x = road.FrontierMaxX;
            if (!road.TryGetRoadYAtX(x - 0.05f, out float y)) { Hide(); return; }
            Show();
            if (drawing && x > _lastTip + 0.01f && _flash <= 0f && _lastTip > float.MinValue) _flash = flashSeconds;
            _lastTip = x;
            _flash = Mathf.Max(0f, _flash - Time.unscaledDeltaTime);
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5f), f = _flash / flashSeconds;
            TickLesson(Lesson && !drawing);
            bool isLow = ink01 < lowInk01;
            Color c = isLow ? Color.Lerp(low, normal, pulse * 0.35f) : normal;
            transform.position = new Vector3(x, y, 0f);
            Size(dot, dotSize * (1f + 0.12f * pulse + 0.35f * f)); dot.color = c;
            Size(halo, haloSize * (0.85f + 0.3f * pulse + 0.5f * f)); c.a = Mathf.Lerp(0.22f, 0.45f, pulse) + 0.35f * f; halo.color = c;
            reachBar.enabled = isLow;
            if (!isLow) return;
            float m = Mathf.Max(0.05f, reachMetres); var b = reachBar.sprite.bounds.size;
            reachBar.transform.localPosition = new Vector3(m * 0.5f, 0.35f, 0f);
            reachBar.transform.localScale = new Vector3(m / b.x, barHeight / b.y, 1f);
            c.a = 0.55f + 0.3f * pulse; reachBar.color = c;
        }

        /// <summary>The brush slides from the end of the road along a small hill, leaving a line of light, fades, and starts again.</summary>
        private void TickLesson(bool on)
        {
            if (lessonBrush == null || lessonLine == null) return;
            if (lessonBrush.enabled != on) { lessonBrush.enabled = lessonLine.enabled = on; _lessonTime = 0f; }
            if (!on) return;
            _lessonTime = Mathf.Repeat(_lessonTime + Time.unscaledDeltaTime, lessonSeconds);
            float p = _lessonTime / lessonSeconds, u = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.12f, 0.75f, p)), a = Mathf.Min(Mathf.InverseLerp(0f, 0.12f, p), Mathf.InverseLerp(1f, 0.85f, p));
            var tip = new Vector2(0.1f + lessonMetres * u, lessonRise * u);
            lessonBrush.transform.localPosition = tip; lessonBrush.color = new Color(1f, 1f, 1f, a);
            var b = lessonLine.sprite.bounds.size;
            lessonLine.transform.localPosition = tip * 0.5f; lessonLine.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(tip.y, tip.x) * Mathf.Rad2Deg);
            lessonLine.transform.localScale = new Vector3(tip.magnitude / b.x, lessonLineHeight / b.y, 1f); lessonLine.color = new Color(1f, 1f, 1f, 0.75f * a);
        }

        public void Hide() { if (!_shown) return; TickLesson(false); _shown = false; _lastTip = float.MinValue; dot.enabled = halo.enabled = reachBar.enabled = false; }
        private void Show() { if (_shown) return; _shown = true; dot.enabled = halo.enabled = true; }
        private static void Size(SpriteRenderer r, float metres) { r.transform.localScale = Vector3.one * (metres / Mathf.Max(0.01f, r.sprite.bounds.size.x)); }
    }
}
