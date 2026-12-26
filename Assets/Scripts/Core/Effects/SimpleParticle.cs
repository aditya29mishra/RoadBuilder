using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>One pooled particle of <see cref="ParticleManager"/> (prefab: Assets/Prefabs/Gameplay/Particle).</summary>
    public class SimpleParticle : MonoBehaviour
    {
        public Vector2 velocity;
        public float gravity = -9.8f;
        public float life = 0.6f;
        public float rotSpeed = 0f;
        [HideInInspector] public float grow, drag;

        [SerializeField] private SpriteRenderer _sr;
        private float _age, _unit = 1f;
        private ParticleManager _owner;
        private float _size;
        private Color _color; private float _alpha = 1f;

        internal void Bind(ParticleManager owner) { _owner = owner; gameObject.SetActive(false); }

        internal void Launch(Vector2 position, Color color, float size, Sprite sprite)
        {
            _sr.sprite = sprite;
            transform.position = position;
            transform.rotation = Quaternion.identity;
            _size = size; _color = color; _age = 0f;
            _unit = 1f / Mathf.Max(0.01f, sprite.bounds.size.x);         // size is metres across for every sprite
            transform.localScale = Vector3.one * (size * _unit);
            _sr.color = color; _alpha = color.a;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            _age += Time.deltaTime;
            if (_age >= life)
            {
                gameObject.SetActive(false);
                _owner.Recycle(this);
                return;
            }

            velocity.y += gravity * Time.deltaTime;
            if (drag > 0f) velocity *= Mathf.Max(0f, 1f - drag * Time.deltaTime);
            transform.position += (Vector3)velocity * Time.deltaTime;
            transform.Rotate(0, 0, rotSpeed * Time.deltaTime);

            float t = 1f - (_age / life);
            transform.localScale = Vector3.one * (_size * _unit * (grow > 0f ? 1f + grow * (1f - t) : t));
            _color.a = _alpha * t;
            _sr.color = _color;
        }
    }
}
