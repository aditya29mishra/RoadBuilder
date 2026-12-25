using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>What the chase looks like this frame. Filled by <see cref="RoadEaterController"/> from the model; the rig never asks the model itself.</summary>
    public struct EaterPose
    {
        public EaterState State; public EaterBand Band;
        /// <summary>Mouth position: the jaws close around this point, so it sits on the road surface.</summary>
        public Vector2 Mouth;
        /// <summary>Road slope under the mouth, degrees.</summary>
        public float Slope;
        /// <summary>0..1 towards the next bite while it runs and eats.</summary>
        public float Bite01;
        public float Crouch01, Lunge01, Recover01, Stamina01; public bool Real, Stunned, Hidden;
    }

    /// <summary>
    /// The Road-Eater's body: upper head and a hinged lower jaw, a chain of segments that follows the head, road chunks that fly into the mouth, a lump that travels down the body when it
    /// swallows, and flames when it ate something hot. The art faces left, so the root is mirrored. Renderers are created once; nothing is allocated per frame. View only: no rules.
    /// </summary>
    public sealed class EaterRig
    {
        // Art space (80 px per metre, facing left, origin = the point between the front teeth of the open mouth): measured from the separate upper head and lower jaw pictures.
        private static readonly Vector2 Hinge = new Vector2(3.44f, 0f), UpperOnHinge = new Vector2(-0.76f, 1.06f), JawOnHinge = new Vector2(-1.49f, -0.54f), Throat = new Vector2(2.1f, 0f), Neck = new Vector2(4.2f, 0.45f);
        private const float Size = 0.82f, JawShut = -21f, JawWide = 9f, UpperWide = -13f;
        private const int SegCount = 6, ChunkCount = 36, OrderSeg = 3, OrderJaw = 3, OrderHead = 4, OrderChunk = 7;
        private const float SegStep = 1.35f, SegSize = 0.8f, SegTaper = 0.09f, WaveAmp = 0.3f, WaveSpeed = 6f, WaveLag = 0.95f, SegShade = 0.3f;

        private sealed class Chunk { public Transform T; public SpriteRenderer Sr; public Vector2 Pos, Vel; public float Age, Life, Size, Spin; public bool On, Suck; }

        private readonly Transform _root, _upperPivot, _jawPivot;
        private readonly SpriteRenderer _upper, _jaw; private readonly RoB0Fx _fireFx = new RoB0Fx(HazardShapes.Glow()); private float _fireIn;
        private readonly SpriteRenderer[] _seg = new SpriteRenderer[SegCount]; private readonly Vector2[] _segPos = new Vector2[SegCount];
        private readonly Chunk[] _chunk = new Chunk[ChunkCount];
        private readonly HazardArtSet _art; private readonly Material _default; private Material _hue;
        private float _t, _open, _openVel, _chompHold, _squash, _gulp = -1f, _fire, _rot, _drop; private Vector2 _pos; private bool _placed;
        private Color _tint = Color.white; private uint _rs = 0x2F6E2B1u;

        public bool Visible => _root.gameObject.activeSelf;
        public Vector2 ThroatWorld => _root.TransformPoint(Throat);

        public EaterRig(HazardArtSet art)
        {
            _art = art;
            _root = new GameObject("RoadEater").transform; _root.localScale = new Vector3(-Size, Size, 1f);
            _jawPivot = Node("JawPivot"); _upperPivot = Node("HeadPivot");
            bool parts = art != null && art.eaterUpperHead != null && art.eaterLowerJaw != null;
            Sprite head = parts ? art.eaterUpperHead : art != null && art.eaterHeads != null && art.eaterHeads.Length > 0 ? art.eaterHeads[0] : SpriteFactory.Circle;
            _jaw = SpriteFactory.CreateSprite("LowerJaw", _jawPivot, parts ? art.eaterLowerJaw : null, Color.white, OrderJaw); _jaw.transform.localPosition = JawOnHinge;
            _upper = SpriteFactory.CreateSprite("UpperHead", _upperPivot, head, Color.white, OrderHead); _upper.transform.localPosition = UpperOnHinge;
            _default = _upper.sharedMaterial;
            for (int i = 0; i < SegCount; i++) _seg[i] = SpriteFactory.CreateSprite("Body" + i, null, art != null ? art.eaterBodySegment : null, Color.white, OrderSeg - 1 - i);
            for (int i = 0; i < SegCount; i++) { _seg[i].flipX = true; _seg[i].name = "RoadEaterBody" + i; }
            var holder = new GameObject("RoadEaterChunks").transform; _chunkRoot = holder;
            for (int i = 0; i < ChunkCount; i++)
            {
                var sr = SpriteFactory.CreateSprite("C" + i, holder, ChunkSprite(), Color.white, OrderChunk); sr.enabled = false; _chunk[i] = new Chunk { Sr = sr, T = sr.transform };
            }
            _barBack = SpriteFactory.CreateSprite("RoadEaterStaminaBack", null, SpriteFactory.Box(Color.white), new Color(0.08f, 0.1f, 0.16f, 0.75f), OrderBar); _barFill = SpriteFactory.CreateSprite("RoadEaterStamina", null, SpriteFactory.Box(Color.white), Color.green, OrderBar + 1);
            Show(false);
        }

        private SpriteRenderer _barBack, _barFill; private float _barShown = 1f, _barPunch; private const float BarWidth = 2.6f, BarHeight = 0.3f; private const int OrderBar = 24;
        private readonly Transform _chunkRoot;
        private Transform Node(string n) { var t = new GameObject(n).transform; t.SetParent(_root, false); t.localPosition = Hinge; return t; }

        private static Sprite _rubble;
        /// <summary>A small broken piece of road: an uneven five-sided stone with a lit top edge, tinted with the road's own colour.</summary>
        private static Sprite ChunkSprite()
        {
            if (_rubble != null) return _rubble;
            const int n = 48; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "RoadRubble" };
            var px = new Color32[n * n]; float[] r = { 0.95f, 0.74f, 0.9f, 0.68f, 0.86f };
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float dx = (x - 23.5f) / 23.5f, dy = (y - 23.5f) / 23.5f, a = Mathf.Repeat(Mathf.Atan2(dy, dx) / 6.2832f, 1f) * 5f; int i = (int)a % 5;
                float edge = Mathf.Lerp(r[i], r[(i + 1) % 5], a - (int)a), d = Mathf.Sqrt(dx * dx + dy * dy), al = Mathf.Clamp01((edge - d) * 14f), l = Mathf.Clamp01(0.78f + dy * 0.3f);
                px[y * n + x] = new Color32((byte)(l * 255f), (byte)(l * 255f), (byte)(l * 255f), (byte)(al * 255f));
            }
            tex.SetPixels32(px); tex.Apply(false, true);
            return _rubble = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        }

        // ------------------------------------------------------------------ look
        private const float ArtHueDeg = 14f;
        /// <summary>World colour as a hue turn that keeps the painted detail; without the shader a light tint.</summary>
        public void SetLook(bool on, Color tint, float sat, float val)
        {
            Material m = _default; _tint = Color.white;
            if (on && _art != null && _art.hueShader != null)
            {
                if (_hue == null) _hue = new Material(_art.hueShader) { name = "EaterHue" };
                Color.RGBToHSV(tint, out float h, out _, out _);
                _hue.SetFloat("_Hue", -Mathf.DeltaAngle(ArtHueDeg, h * 360f)); _hue.SetFloat("_Sat", sat); _hue.SetFloat("_Val", val); m = _hue;
            }
            else if (on) _tint = Color.Lerp(Color.white, tint, 0.25f);
            _upper.sharedMaterial = m; _jaw.sharedMaterial = m; for (int i = 0; i < SegCount; i++) _seg[i].sharedMaterial = m;
        }

        public void Show(bool on)
        {
            if (_root.gameObject.activeSelf != on) _root.gameObject.SetActive(on);
            for (int i = 0; i < SegCount; i++) _seg[i].enabled = on && _seg[i].sprite != null;
            if (on) return;
            _barBack.enabled = _barFill.enabled = false; _barShown = 1f;
            _placed = false; _gulp = -1f; _fire = 0f; _drop = 0f; _open = 0f; _openVel = 0f; _chompHold = 0f; _fireFx.Clear();
            for (int i = 0; i < ChunkCount; i++) { _chunk[i].On = false; _chunk[i].Sr.enabled = false; }
        }

        // ------------------------------------------------------------------ moments
        /// <summary>The jaws shut on a piece of road between <paramref name="from"/> and <paramref name="to"/>: pieces fly into the throat, crumbs spill.</summary>
        public void BiteRoad(Vector2 from, Vector2 to, Color road, bool big)
        {
            _chompHold = big ? 0.16f : 0.05f; _squash = big ? 1f : 0.45f;
            int suck = big ? 9 : 5, spill = big ? 7 : 2;
            for (int i = 0; i < suck + spill; i++)
            {
                var c = Free(); if (c == null) break;
                c.On = true; c.Suck = i < suck; c.Pos = Vector2.Lerp(from, to, R()) + new Vector2(0f, R() * 0.5f - 0.35f); c.Age = 0f; c.Life = c.Suck ? 0.26f + 0.16f * R() : 0.7f;
                c.Vel = c.Suck ? new Vector2(1f + 3f * R(), 2f + 4f * R()) : new Vector2(-3f + 9f * R(), 3f + 5f * R());
                c.Size = (big ? 0.42f : 0.3f) + 0.25f * R(); c.Spin = -500f + 1000f * R();
                float s = 0.8f + 0.4f * R(); c.Sr.color = new Color(road.r * s, road.g * s, road.b * s, 1f); c.Sr.enabled = true; c.T.position = c.Pos; c.T.localScale = Vector3.one * c.Size;
            }
            if (_gulp < 0f) _gulp = 0f;
        }

        public void Swallow() { _gulp = 0f; }
        /// <summary>It ate something hot: flames from the mouth for a while.</summary>
        public void Burn(float seconds) { _fire = seconds; }

        private Chunk Free() { for (int i = 0; i < ChunkCount; i++) if (!_chunk[i].On) return _chunk[i]; return null; }
        private float R() { _rs = _rs * 1664525u + 1013904223u; return ((_rs >> 8) & 0xFFFF) / 65535f; }

        // ------------------------------------------------------------------ per frame
        public void Tick(float dt, in EaterPose p)
        {
            if (!Visible) { TickChunks(dt); return; }
            _t += dt; if (_chompHold > 0f) _chompHold -= dt; _squash = Mathf.MoveTowards(_squash, 0f, 5f * dt); if (_fire > 0f) _fire -= dt;

            float open, rot = 0f, y = 0f, sx = 1f, sy = 1f, back = 0f;
            float run = Mathf.Abs(Mathf.Sin(_t * 8.5f));
            switch (p.State)
            {
                case EaterState.Surge: open = 1.15f; rot = -7f; sx = 1.12f; sy = 0.92f; break;                                                                   // stretched out
                case EaterState.Snap: open = 0.75f + 0.35f * Mathf.Sin(_t * 26f); rot = 2f * Mathf.Sin(_t * 40f); break;
                case EaterState.Recover:                                                                                                                            // choking: quick chewing, head swings
                    open = 0.22f + 0.22f * Mathf.Sin(_t * 24f); rot = 9f * Mathf.Sin(_t * 7f) * (1f - p.Recover01); y = -0.25f * (1f - p.Recover01); break;
                case EaterState.Pushback: open = 0.05f; rot = 5f * Mathf.Sin(_t * 5f); y = 0.1f; break;
                case EaterState.Escape: case EaterState.Retreat: open = 0.45f + 0.12f * Mathf.Sin(_t * 10f); rot = -14f; _drop += dt; y = -_drop * _drop * 0.9f; break;   // worn out: tongue-out panting, sinks away
                default:
                    if (p.Crouch01 > 0f)
                    {   // the tell: rears up and back, jaws open slowly, shivers more the closer the leap is
                        float k = p.Crouch01, e = 1f - (1f - k) * (1f - k); open = 0.25f + 0.85f * e; rot = 15f * e; y = 0.55f * e; sx = 1f - 0.1f * e; sy = 1f + 0.1f * e;
                        float sh = (p.Real ? 0.09f : 0.045f) * k; back = sh * Mathf.Sin(_t * 61f); y += sh * Mathf.Sin(_t * 47f);
                    }
                    else { open = 0.12f + 0.78f * p.Bite01 * p.Bite01; y = 0.14f * run; rot = 3f * Mathf.Sin(_t * 8.5f); }                                       // running and eating: jaws open towards the bite
                    break;
            }
            if (p.State != EaterState.Escape && p.State != EaterState.Retreat) _drop = 0f;
            if (_chompHold > 0f) open = 0f;
            if (p.Stunned) { open = 0.35f; rot = 8f * Mathf.Sin(_t * 12f); }
            _open = Mathf.Lerp(_open, open, 1f - Mathf.Exp(-(open < _open ? 55f : 20f) * dt));                                                                        // shuts much faster than it opens
            _rot = Mathf.Lerp(_rot, rot + Mathf.Clamp(p.Slope, -28f, 28f) * 0.7f, 1f - Mathf.Exp(-14f * dt));
            sx *= 1f + 0.1f * _squash; sy *= 1f - 0.12f * _squash;

            Vector2 want = p.Mouth + new Vector2(back, y);
            if (!_placed) { _pos = want; _placed = true; }
            // x follows exactly, so the jaws are where the road is bitten; only a throw-back (a jump of metres) is eased. y is softened because the road can end under it.
            float dx = want.x - _pos.x; _pos.x = Mathf.Abs(dx) > 3f && dx < 0f ? Mathf.Lerp(_pos.x, want.x, 1f - Mathf.Exp(-6f * dt)) : want.x;
            _pos.y = Mathf.Lerp(_pos.y, want.y, 1f - Mathf.Exp(-16f * dt));
            _root.position = _pos; _root.localRotation = Quaternion.Euler(0f, 0f, _rot); _root.localScale = new Vector3(-Size * sx, Size * sy, 1f);
            _jawPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(JawShut, JawWide, _open));
            _upperPivot.localRotation = Quaternion.Euler(0f, 0f, UpperWide * Mathf.Max(0f, _open - 0.35f));

            // colours: a real lunge glows red, a worn-out one goes grey
            Color c = _tint;
            if (p.State == EaterState.Escape || p.State == EaterState.Retreat) c *= new Color(0.72f, 0.72f, 0.78f);
            else if (p.Real) c = Color.Lerp(c, new Color(1f, 0.45f, 0.4f), 0.35f + 0.35f * Mathf.Sin(_t * 22f));
            else if (_fire > 0f) c = Color.Lerp(c, new Color(1f, 0.5f, 0.35f), 0.5f);
            c.a = 1f; _upper.color = c; _jaw.color = c;
            _upper.enabled = !p.Hidden; _jaw.enabled = !p.Hidden && _jaw.sprite != null;

            // body: each piece trails the one before it, with a wave running down and a lump after a bite
            if (_gulp >= 0f) { _gulp += dt * 11f; if (_gulp > SegCount + 1.5f) _gulp = -1f; }
            Vector2 prev = _root.TransformPoint(Neck);
            for (int i = 0; i < SegCount; i++)
            {
                float k = SegSize - SegTaper * i, wave = WaveAmp * (1f + 0.25f * i) * Mathf.Sin(_t * WaveSpeed - i * WaveLag);
                Vector2 goal = new Vector2(prev.x - (i == 0 ? 0.35f : SegStep * k), prev.y - 0.12f + wave * 0.45f);
                if (_segPos[i] == Vector2.zero || (_segPos[i] - goal).sqrMagnitude > 9f) _segPos[i] = goal;
                _segPos[i] = new Vector2(goal.x, Mathf.Lerp(_segPos[i].y, goal.y, 1f - Mathf.Exp(-(15f - 1.6f * i) * dt)));                                     // the tail lags, so jumps ripple through it
                float lump = _gulp >= 0f ? Mathf.Exp(-(_gulp - i) * (_gulp - i) * 1.6f) * 0.28f : 0f, sz = k * Size * (1f + lump), sh = 1f - SegShade * (i + 1) / SegCount;
                var t = _seg[i].transform; t.position = _segPos[i]; t.localScale = new Vector3(sz, sz * (1f + lump * 0.5f), 1f); _seg[i].color = new Color(c.r * sh, c.g * sh, c.b * sh, 1f); _seg[i].enabled = !p.Hidden && _seg[i].sprite != null;
                prev = _segPos[i];
            }

            if (_fire > 0f && !p.Hidden && (_fireIn -= dt) <= 0f)
            {   // breathes fire after the pepper: overlapping glows blown out of the throat
                _fireIn = 0.02f; Vector2 th = ThroatWorld; float up = R() * 0.7f - 0.15f;
                _fireFx.Emit(th, new Vector2(9f + 5f * R(), 9f * up), 0.34f, 0.7f, 2.4f, new Color(1f, 0.4f + 0.45f * R(), 0.08f, 1f)); if (R() < 0.3f) _fireFx.Emit(th + Vector2.up, new Vector2(1f, 3f), 0.8f, 0.8f, 2f, new Color(0.25f, 0.2f, 0.2f, 0.4f));
            }
            _fireFx.Tick(dt);
            if (p.Hidden && (_dirt -= dt) <= 0f)
            {   // under the ground: a mound of thrown dirt runs along where it is
                _dirt = 0.05f; var c0 = Free();
                if (c0 != null) { c0.On = true; c0.Suck = false; c0.Age = 0f; c0.Life = 0.55f; c0.Pos = p.Mouth + new Vector2(R() * 1.6f - 0.8f, 0.1f); c0.Vel = new Vector2(R() * 4f - 2f, 4f + 4f * R()); c0.Size = 0.3f + 0.3f * R(); c0.Spin = 400f; float g = 0.8f + 0.3f * R(); c0.Sr.color = new Color(0.45f * g, 0.31f * g, 0.18f * g, 1f); c0.Sr.enabled = true; c0.T.position = c0.Pos; }
            }
            // its strength over the head: every missed bite takes a piece, empty = it gives up
            bool bar = p.Stamina01 > 0f && !p.Hidden; _barBack.enabled = _barFill.enabled = bar;
            if (bar)
            {
                if (p.Stamina01 < _barShown - 0.01f && _barPunch <= 0f) _barPunch = 0.3f;
                if (_barPunch > 0f) _barPunch -= dt; _barShown = Mathf.MoveTowards(_barShown, p.Stamina01, 0.5f * dt); float pop = 1f + Mathf.Max(0f, _barPunch) * 1.2f; Vector2 c1 = _pos + new Vector2(-1.9f, 3f);
                _barBack.transform.position = c1; _barBack.transform.localScale = new Vector3((BarWidth + 0.16f) * pop, (BarHeight + 0.16f) * pop, 1f);
                _barFill.transform.position = c1 - new Vector2(BarWidth * pop * (1f - _barShown) * 0.5f, 0f); _barFill.transform.localScale = new Vector3(BarWidth * pop * _barShown, BarHeight * pop, 1f);
                _barFill.color = _barPunch > 0f ? Color.white : Color.Lerp(new Color(1f, 0.3f, 0.25f), new Color(1f, 0.75f, 0.2f), _barShown);
            }
            TickChunks(dt);
        }
        private float _dirt;

        private void TickChunks(float dt)
        {
            Vector2 throat = Visible ? ThroatWorld : Vector2.zero;
            for (int i = 0; i < ChunkCount; i++)
            {
                var c = _chunk[i]; if (!c.On) continue;
                c.Age += dt; float k = c.Age / c.Life; if (k >= 1f) { c.On = false; c.Sr.enabled = false; continue; }
                if (c.Suck) { c.Pos += c.Vel * dt; c.Pos = Vector2.Lerp(c.Pos, throat, k * k); }
                else { c.Vel.y -= 20f * dt; c.Pos += c.Vel * dt; }
                float s = c.Size * (c.Suck ? 1f - 0.6f * k : 1f - k * k); c.T.position = c.Pos; c.T.localScale = new Vector3(s, s, 1f); c.T.Rotate(0f, 0f, c.Spin * dt);
            }
        }

        public void Destroy()
        {
            if (_hue != null) Object.Destroy(_hue); _fireFx.Destroy();
            if (_barBack != null) Object.Destroy(_barBack.gameObject); if (_barFill != null) Object.Destroy(_barFill.gameObject);
            for (int i = 0; i < SegCount; i++) if (_seg[i] != null) Object.Destroy(_seg[i].gameObject);
            if (_chunkRoot != null) Object.Destroy(_chunkRoot.gameObject); if (_root != null) Object.Destroy(_root.gameObject);
        }
    }
}
