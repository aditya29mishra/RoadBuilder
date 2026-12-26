using System.Collections.Generic;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// Small star bursts for pickups, crashes and drawing. Particles are pooled (no GameObject is created or destroyed while
    /// playing once the pool has warmed up) and the number alive is capped, so effects never cost frames or memory.
    /// </summary>
    public class ParticleManager : MonoBehaviour
    {
        public static ParticleManager Instance { get; private set; }

        private const int MaxAlive = 120;
        [SerializeField] private SimpleParticle particlePrefab;
        [SerializeField, Tooltip("Soft round puff (dust, smoke, flame).")] private Sprite puffSprite;

        private Sprite _starSprite;
        private readonly Stack<SimpleParticle> _free = new Stack<SimpleParticle>(MaxAlive);
        private int _alive;

        public void Init()
        {
            Instance = this;
            _pixelStar = Resources.Load<Sprite>("RoadBuilder/Star");
            SetArt(ArtStyle.Pixel);
            while (_free.Count < MaxAlive) _free.Push(CreateParticle());      // the whole pool up front: no hitch at the first crash
        }

        private Sprite _pixelStar;

        /// <summary>Smooth worlds burst with the neutral white smooth star (tinted per burst); pixel worlds keep the pixel star.</summary>
        public void SetArt(ArtStyle art)
        {
            var smooth = art == ArtStyle.Smooth ? SmoothSliceArt.Load() : null;
            _starSprite = smooth != null && smooth.starWhite != null ? smooth.starWhite : _pixelStar;
        }

        public void SpawnBurst(Vector2 position, Color color, int count = 10)
        {
            for (int i = 0; i < count && _alive < MaxAlive; i++)
            {
                var p = _free.Count > 0 ? _free.Pop() : CreateParticle();
                p.Launch(position, color, Random.Range(0.2f, 0.45f), _starSprite != null ? _starSprite : SpriteFactory.Circle);
                float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
                float speed = Random.Range(2.5f, 7f);
                p.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
                p.gravity = -9.8f;
                p.life = Random.Range(0.4f, 0.8f); p.grow = 0f; p.drag = 0f;
                p.rotSpeed = Random.Range(-300f, 300f);
                _alive++;
            }
        }

        /// <summary>One soft puff that grows, slows down and fades (dust, smoke, flame).</summary>
        public void SpawnPuff(Vector2 position, Vector2 velocity, Color color, float size, float seconds)
        {
            if (_alive >= MaxAlive - 20) return;                       // bursts always keep room
            var p = _free.Count > 0 ? _free.Pop() : CreateParticle();
            p.Launch(position, color, size, puffSprite != null ? puffSprite : SpriteFactory.Circle);
            p.velocity = velocity; p.gravity = 0.4f; p.life = seconds; p.rotSpeed = 0f; p.grow = 1.4f; p.drag = 3.2f;
            _alive++;
        }

        private SimpleParticle CreateParticle()
        {
            var p = Instantiate(particlePrefab, transform);
            p.Bind(this);
            return p;
        }

        internal void Recycle(SimpleParticle p)
        {
            _alive = Mathf.Max(0, _alive - 1);
            _free.Push(p);
        }
    }
}
