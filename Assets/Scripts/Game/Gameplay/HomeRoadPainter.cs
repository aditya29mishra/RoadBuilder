using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// The magic brush on Home: it hovers beside the end of the road and a line of light runs from the asphalt up to its tip ("you draw the road").
    /// Presentation only. Lives in the world so it stays with the road on every screen shape. No allocations per frame.
    /// </summary>
    public sealed class HomeRoadPainter : MonoBehaviour
    {
        public const string ResourcePath = "RoadBuilder/HomeRoadPainter";

        [SerializeField] private Transform brush;          // sprite pivot is the tip of the bristles
        [SerializeField] private Transform glow;
        [SerializeField] private LineRenderer line;
        [SerializeField] private SpriteRenderer[] sparkles;
        [Header("Feel")]
        [Tooltip("Where the tip rests, measured from the end of the road (world units).")]
        [SerializeField] private Vector2 tipOffset = new Vector2(1.15f, 0.62f);
        [SerializeField] private Vector2 sway = new Vector2(0.07f, 0.10f);
        [SerializeField] private float swaySeconds = 2.8f;
        [SerializeField] private float tiltDegrees = 3.5f;
        [Tooltip("How far back on the finished road the light starts.")]
        [SerializeField] private float startBack = 1.5f;

        private const int Points = 24;
        private readonly Vector3[] _pts = new Vector3[Points];
        private Vector2 _roadEnd;

        public void Show(Vector2 roadEnd)
        {
            _roadEnd = roadEnd;
            gameObject.SetActive(true);
            Tick();
        }

        public void Hide() { if (gameObject.activeSelf) gameObject.SetActive(false); }

        private void Update() { Tick(); }

        private void Tick()
        {
            float w = Time.unscaledTime * Mathf.PI * 2f / Mathf.Max(0.1f, swaySeconds);
            Vector2 tip = _roadEnd + tipOffset + new Vector2(Mathf.Sin(w) * sway.x, Mathf.Sin(w * 2f + 0.6f) * 0.5f * sway.y + Mathf.Sin(w) * 0.5f * sway.y);
            brush.position = tip;
            brush.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(w - 0.7f) * tiltDegrees);
            glow.position = tip;

            // Flat along the road first, then it curls up into the tip.
            Vector2 a = _roadEnd + new Vector2(-startBack, 0.05f), b = _roadEnd + new Vector2(0.25f, 0.05f), c = new Vector2(tip.x - 0.35f, _roadEnd.y + 0.10f);
            for (int i = 0; i < Points; i++)
            {
                float t = i / (Points - 1f), u = 1f - t;
                _pts[i] = u * u * u * a + 3f * u * u * t * b + 3f * u * t * t * c + t * t * t * tip;
            }
            line.positionCount = Points;
            line.SetPositions(_pts);

            for (int i = 0; i < sparkles.Length; i++)
            {
                // Each sparkle leaves the tip, drifts up and back, and fades; the phases are spread evenly.
                float p = Mathf.Repeat(Time.unscaledTime / 2.2f + i / (float)sparkles.Length, 1f);
                float side = Mathf.Sin(i * 2.4f);
                Vector3 from = _pts[Points - 1 - i * 3];
                sparkles[i].transform.position = from + new Vector3(side * 0.12f - 0.1f * p, 0.08f + 0.42f * p, 0f);
                float k = Mathf.Sin(p * Mathf.PI);
                sparkles[i].transform.localScale = Vector3.one * (k * (0.62f + 0.38f * side));
                sparkles[i].color = new Color(1f, 1f, 1f, k);
            }
        }
    }
}
