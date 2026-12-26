using UnityEngine;

namespace RoadBuilderGame
{
    public class Collectible : MonoBehaviour
    {
        public enum Type { Coin, Heart, Ink, Gem, Shield, Magnet, Double, SlowMo, Ghost, Ring, CoinGate }

        /// <summary>Raised when the car touches this pickup, once per pickup. Game code subscribes; this class knows nothing about it.</summary>
        public static event System.Action<Collectible> Collected;

        /// <summary>While set, coins fly towards this point when inside MagnetRadius (set by the game while a magnet is active).</summary>
        public static Transform MagnetTarget;
        /// <summary>Road-Eater: pickups left of this world x lie over eaten road and vanish (gap list B). Reset to negative infinity at run start.</summary>
        public static float EatenBeforeX = float.NegativeInfinity;
        /// <summary>World position of the Road-Eater's throat: swallowed pickups fly there.</summary>
        public static Vector3 EaterMouth;
        private const float SwallowSeconds = 0.28f; private float _swallow = -1f; private Vector3 _swallowFrom, _swallowScale;
        public static float MagnetRadius = 5f;
        /// <summary>While set (Coin Vacuum), coins inside <see cref="RepelRadius"/> drift away from this point, at most <see cref="RepelMaxDriftM"/> from where they were placed.</summary>
        public static Transform RepelTarget;
        public static float RepelRadius = 7f, RepelSpeed = 4.5f, RepelMaxDriftM = 6f;
        private Vector3 _origin;

        public Type itemType;
        public int value = 1;

        [Header("Prefab parts")]
        [SerializeField] private SpriteRenderer _sr;
        [SerializeField] private SpriteRenderer _glow;
        [SerializeField] private CircleCollider2D _touch;

        private enum Phase { Free, Live, Pop }
        private Phase _phase = Phase.Free;
        private Vector3 _startPos, _scale = Vector3.one;
        private float _pop, _popSeconds = 0.18f, _phase01;
        private Color _glowColor;

        /// <summary>True once the pickup has finished (taken, eaten or released): its owner puts it back in the pool.</summary>
        public bool IsFree => _phase == Phase.Free;
        public bool IsLive => _phase == Phase.Live && _swallow < 0f;
        public Color Tint { set { if (_sr != null) _sr.color = value; } }

        /// <summary>Moves the pickup (its bobbing is relative to a base position, so move that).</summary>
        public void MoveTo(Vector3 position) { _startPos = position; _origin = position; transform.position = position; }

        /// <summary>Starts (or restarts, when pooled) this pickup at <paramref name="position"/> with the look of its type.</summary>
        public void Init(Type type, Sprite sprite, in PickupSetSO.Entry look, Vector3 position, float popSeconds)
        {
            itemType = type; _phase = Phase.Live; _swallow = -1f; _pop = 0f; _popSeconds = Mathf.Max(0.05f, popSeconds);
            transform.SetPositionAndRotation(position, Quaternion.identity);
            _startPos = position; _origin = position; _phase01 = Mathf.Repeat(position.x * 0.37f, 1f);
            _sr.sprite = sprite; _sr.color = Color.white;
            _touch.enabled = true;
            float size = look.worldSize > 0f ? look.worldSize : 1f;
            Vector2 b = sprite != null ? (Vector2)sprite.bounds.size : Vector2.one;
            _scale = new Vector3(size / Mathf.Max(0.01f, b.x), size / Mathf.Max(0.01f, b.y), 1f);
            transform.localScale = _scale;
            _glowColor = look.glow;
            if (_glow != null)
            {
                _glow.enabled = look.glow.a > 0f; _glow.color = look.glow;
                float g = _glow.sprite != null ? _glow.sprite.bounds.size.x : 1f;
                _glow.transform.localScale = new Vector3(b.x * 1.7f / g, b.y * 1.7f / g, 1f);
            }
            gameObject.SetActive(true);
        }

        /// <summary>Takes the pickup out of the world at once (run reset, left behind).</summary>
        public void Release() { _phase = Phase.Free; gameObject.SetActive(false); }

        // Taken: it jumps up, swells and fades, so the reward is seen as well as heard.
        private void TickPop()
        {
            _pop += Time.deltaTime / _popSeconds;
            if (_pop >= 1f) { Release(); return; }
            float e = 1f - (1f - _pop) * (1f - _pop);
            transform.localScale = _scale * (1f + 0.55f * e);
            transform.position = _startPos + new Vector3(0f, 0.7f * e, 0f);
            var c = _sr.color; c.a = 1f - _pop * _pop; _sr.color = c;
            if (_glow != null) { var g = _glowColor; g.a *= 1f - _pop; _glow.color = g; }
        }

        private void Update()
        {
            if (_phase == Phase.Pop) { TickPop(); return; }
            if (_phase != Phase.Live) return;
            if (_swallow >= 0f || _startPos.x < EatenBeforeX)
            {   // sucked into the mouth, spinning and shrinking; it can no longer be collected
                if (_swallow < 0f) { _swallow = 0f; _swallowFrom = transform.position; _swallowScale = transform.localScale; _touch.enabled = false; }
                _swallow += Time.deltaTime; float k = _swallow / SwallowSeconds;
                if (k >= 1f || (_swallowFrom - EaterMouth).sqrMagnitude > 400f) { Release(); return; }
                transform.position = Vector3.Lerp(_swallowFrom, EaterMouth, k * k); transform.localScale = _swallowScale * (1f - 0.7f * k); transform.Rotate(0f, 0f, 900f * Time.deltaTime);
                return;
            }
            // Floating bounce + gentle spin/pulse
            if (MagnetTarget != null && (itemType == Type.Coin || itemType == Type.Gem))
            {
                Vector3 to = MagnetTarget.position - _startPos;
                if (to.sqrMagnitude < MagnetRadius * MagnetRadius)
                    _startPos += to.normalized * Mathf.Min(to.magnitude, (6f + 18f / Mathf.Max(0.5f, to.magnitude)) * Time.deltaTime);
            }
            if (RepelTarget != null && itemType == Type.Coin)
            {
                Vector3 away = _startPos - RepelTarget.position; away.z = 0f;
                float d = away.magnitude;
                if (d < RepelRadius && (_startPos - _origin).sqrMagnitude < RepelMaxDriftM * RepelMaxDriftM)
                    _startPos += (d > 0.05f ? away / d : Vector3.up) * (RepelSpeed * Time.deltaTime);
            }
            float t = Time.time;
            transform.position = _startPos + new Vector3(0f, Mathf.Sin(t * 4f + _startPos.x) * 0.15f, 0f);
            if (_glow != null && _glow.enabled) { var g = _glowColor; g.a *= 0.75f + 0.25f * Mathf.Sin(t * 5f + _phase01 * 6.283f); _glow.color = g; }

            if (itemType == Type.Coin)
            {   // a real coin turn: the face narrows and opens again, one after the other along a line
                float turn = Mathf.Abs(Mathf.Cos(t * 2.6f + _startPos.x * 0.55f));
                transform.localScale = new Vector3(_scale.x * Mathf.Lerp(0.35f, 1f, turn), _scale.y, 1f);
            }
            else if (itemType == Type.Ring || itemType == Type.CoinGate)
            {
                float s = 1f + 0.06f * Mathf.Sin(t * 6f);
                transform.localScale = _scale * s;
            }
            else if (itemType == Type.Heart)
            {
                float beat = Mathf.Repeat(t * 1.4f, 1f);
                transform.localScale = _scale * (1f + 0.14f * Mathf.Exp(-beat * 7f) + 0.08f * Mathf.Exp(-Mathf.Abs(beat - 0.22f) * 18f));
            }
            else transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 2.5f + _phase01 * 6.283f) * 7f);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!IsLive) return;                                   // body and wheels touch in the same step: one pickup is one reward
            if (collision.GetComponentInParent<RoadCar>() == null) return;
            _phase = Phase.Pop; _pop = 0f; _startPos = transform.position; _touch.enabled = false;
            Collected?.Invoke(this);
        }
    }
}

