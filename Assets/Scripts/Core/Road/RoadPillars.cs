using System.Collections.Generic;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// The bridge that builds itself: wherever the road leaves the ground, the pillars of the world shoot up out of the ground one after another and
    /// lock under the deck. Low roads get slim pillars, high roads wide braced towers; the shaft repeats, so any height works. When road is removed its pillar sinks.
    /// Looks only (no collider). All pillars on screen are one mesh; it is rebuilt only when something moved. No allocation per frame.
    /// </summary>
    [DefaultExecutionOrder(200)]
    public sealed class RoadPillars : MonoBehaviour
    {
        private const float Spacing = 5.5f, TowerFrom = 5.2f, MinHeight = 0.25f;     // metres; TowerFrom = height where the towers take over
        private const float GrowSeconds = 0.42f, SinkSeconds = 0.28f, SettleSeconds = 0.18f;
        private const float MoundUp = 0.22f, MoundDown = 0.28f, VergeTile = 8f;
        private const float PlainDrop = 0.3f;                                        // strips without a painted deck: the cap ends behind the road
        private const int Slots = 32, Order = 3;                                     // behind the road (5), in front of the world

        private struct Slot { public int k; public bool used, tower, dusted; public float grow, settle, yl, yr, arch; }     // arch = how far the road bends up above the straight line between the cap's corners

        private readonly Slot[] _slots = new Slot[Slots];
        private RoadBuilder _road;
        private Mesh _mesh;
        private MeshRenderer _renderer;
        private readonly Material[] _mats = new Material[2];
        private RoadSkin _builtSkin; private Texture2D _builtPillars;
        private bool _wasActive;
        private readonly List<Vector3> _v = new List<Vector3>(1024);
        private readonly List<Color> _c = new List<Color>(1024);
        private readonly List<Vector2> _uv = new List<Vector2>(1024);
        private readonly List<int> _t = new List<int>(2048), _tm = new List<int>(256);

        /// <summary>Pillars standing or growing at the moment (tests and diagnostics).</summary>
        public int Count { get { int n = 0; for (int i = 0; i < Slots; i++) if (_slots[i].used) n++; return n; } }

        public void Init(RoadBuilder road)
        {
            _road = road;
            var go = new GameObject("RoadPillars"); go.transform.SetParent(transform, false);
            _mesh = new Mesh { name = "RoadPillarsMesh" }; _mesh.MarkDynamic();
            go.AddComponent<MeshFilter>().sharedMesh = _mesh;
            _renderer = go.AddComponent<MeshRenderer>(); _renderer.sortingOrder = Order; _renderer.enabled = false;
        }

        private void OnDestroy() { if (_mesh != null) Destroy(_mesh); }

        private void LateUpdate()
        {
            if (_road == null) return;
            var skin = _road.CurrentSkin; var cam = Camera.main;
            if (cam == null || !_road.Ground.Active || !_road.Ground.HasPillars || !skin.SmoothStrip)
            {
                if (_wasActive) { for (int i = 0; i < Slots; i++) _slots[i].used = false; _renderer.enabled = false; _wasActive = false; }
                return;
            }
            float halfW = cam.orthographicSize * cam.aspect + 2f, cx = cam.transform.position.x, dt = Time.deltaTime;
            int k0 = Mathf.CeilToInt((cx - halfW) / Spacing), k1 = Mathf.FloorToInt((cx + halfW) / Spacing);
            bool dirty = !_wasActive || skin != _builtSkin || _road.Ground.Pillars != _builtPillars; _wasActive = true;
            for (int i = 0; i < Slots; i++)
                if (_slots[i].used && (_slots[i].k < k0 || _slots[i].k > k1)) { _slots[i].used = false; dirty = true; }
            for (int k = k0; k <= k1; k++) dirty |= Tick(ref _slots[((k % Slots) + Slots) % Slots], k, k == k0 || k == k1, skin, dt);
            if (dirty) Build(skin);
        }

        // Height of the deck's underside at x.
        private bool Underside(float x, float drop, out float y)
        {
            if (!_road.TryGetRoadYAtX(x, out y)) return false;
            y += _road.OffsetY - drop; return true;
        }

        private bool Tick(ref Slot s, int k, bool edge, RoadSkin skin, float dt)
        {
            float x = k * Spacing, drop = skin.HasDeck ? (skin.atlas.height - skin.lipPx) * skin.texelWorld - _road.roadThickness * 0.5f : PlainDrop, ground = RoadGround.ContactY;
            bool road = Underside(x, drop, out float y); float h = y - ground;
            if (!s.used || s.k != k)
            {
                bool had = s.used; s.used = false;
                if (!road || h < MinHeight) return had;
                bool tower = h > TowerFrom; float w = Half(tower);
                if (!Underside(x + w + 0.15f, drop, out _)) return had;            // the road's open end stays free: the pillar comes once the road has passed it
                bool there = edge || _road.IsSettled;                              // scrolled into view, or a menu scene: it already stands
                s = new Slot { k = k, used = true, tower = tower, grow = there ? 1f : 0f, settle = there ? 1f : 0f, dusted = there, yl = y, yr = y };
            }
            float hw = Half(s.tower), oldL = s.yl, oldR = s.yr; bool dirty = false;
            if (road && h >= MinHeight * 0.5f)
            {
                s.yl = Underside(x - hw, drop, out float yl) ? yl : y; s.yr = Underside(x + hw, drop, out float yr) ? yr : y;
                float arch = Mathf.Max(0f, y - (s.yl + s.yr) * 0.5f); dirty |= Mathf.Abs(arch - s.arch) > 0.002f; s.arch = arch;
                if (s.grow < 1f) { s.grow = Mathf.Min(1f, s.grow + dt / GrowSeconds); dirty = true; }
                else if (s.settle < 1f) { s.settle = Mathf.Min(1f, s.settle + dt / SettleSeconds); dirty = true; }
                if (!s.dusted) { s.dusted = true; if (ParticleManager.Instance != null) ParticleManager.Instance.SpawnBurst(new Vector2(x, ground + 0.1f), new Color(0.86f, 0.82f, 0.74f, 0.8f), 5); }
            }
            else
            {
                s.grow -= dt / SinkSeconds; dirty = true;
                if (s.grow <= 0f) s.used = false;
            }
            return dirty || Mathf.Abs(oldL - s.yl) > 0.002f || Mathf.Abs(oldR - s.yr) > 0.002f;
        }

        private float Half(bool tower) { return (tower ? _road.Ground.Tower.w : _road.Ground.Slim.w) * RoadGround.PillarTexel * 0.5f; }

        private void Build(RoadSkin skin)
        {
            _v.Clear(); _c.Clear(); _uv.Clear(); _t.Clear(); _tm.Clear();
            for (int i = 0; i < Slots; i++) if (_slots[i].used) Pillar(ref _slots[i]);
            for (int i = 0; i < Slots; i++) if (_slots[i].used) Mound(ref _slots[i]);
            _mesh.Clear(); _builtSkin = skin; _builtPillars = _road.Ground.Pillars;
            _renderer.enabled = _v.Count > 0;
            if (_v.Count == 0) return;
            _mesh.SetVertices(_v); _mesh.SetColors(_c); _mesh.SetUVs(0, _uv);
            _mesh.subMeshCount = 2; _mesh.SetTriangles(_t, 0); _mesh.SetTriangles(_tm, 1); _mesh.RecalculateBounds();
            _mats[0] = _road.Ground.PillarMaterial; _mats[1] = _road.Ground.Verge; _renderer.sharedMaterials = _mats;
        }

        // From the top down: cap (its top follows the slope of the deck), as many shaft parts as fit, foot. A very low pillar is cut off by the ground.
        private void Pillar(ref Slot s)
        {
            var a = s.tower ? _road.Ground.Tower : _road.Ground.Slim; float px = RoadGround.PillarTexel, x = s.k * Spacing, ground = RoadGround.ContactY;
            float e = 1f - (1f - Mathf.Clamp01(s.grow)) * (1f - Mathf.Clamp01(s.grow)); 
            float squash = 1f + 0.10f * Mathf.Sin(Mathf.Clamp01(s.settle) * Mathf.PI), hw = a.w * px * 0.5f * squash;
            float sink = (Mathf.Min(s.yl, s.yr) - ground) * (1f - e), tuck = 0.16f + s.arch;                  // while it grows the whole head is lower; the cap reaches up behind the deck, so no gap opens in a curve
            float tl = s.yl - sink + tuck, tr = s.yr - sink + tuck, y = Mathf.Min(tl, tr) - a.cap * px;
            float capH = a.cap * px, midH = (a.foot - a.cap) * px, footH = (a.h - a.foot) * px;
            if (y < ground) { float cut = (Mathf.Min(tl, tr) - ground) / capH; if (cut > 0.05f) Quad(a, x, hw, tl, tr, ground, 0f, a.cap * cut, ground); return; }
            Quad(a, x, hw, tl, tr, y, 0f, a.cap, ground);
            float mid = y - ground - footH;
            if (mid > 0.02f)
            {
                float n = mid / midH; int whole = Mathf.Max(1, Mathf.RoundToInt(n));
                bool fit = n >= 1.5f; float part = fit ? mid / whole : midH; int count = fit ? whole : Mathf.CeilToInt(n - 0.001f);     // tall: whole parts, a little stretched; short: the last part ends behind the foot
                for (int i = 0; i < count; i++)
                {
                    float hh = Mathf.Min(part, y - ground - footH); if (hh <= 0.001f) break;
                    Quad(a, x, hw, y, y, y - hh, a.cap, a.cap + (a.foot - a.cap) * (hh / part), ground); y -= hh;
                }
            }
            float left = y - ground;
            Quad(a, x, hw, y, y, ground, a.foot, a.foot + (a.h - a.foot) * Mathf.Clamp01(left / footH), ground);
        }

        private void Quad(PillarArt a, float x, float hw, float topL, float topR, float bottom, float row0, float row1, float ground)
        {
            int n = _v.Count; float tw = _road.Ground.Pillars.width, th = _road.Ground.Pillars.height, u0 = a.x / tw, u1 = (a.x + a.w) / tw, v0 = 1f - (a.y + row0) / th, v1 = 1f - (a.y + row1) / th;
            _v.Add(new Vector3(x - hw, topL)); _v.Add(new Vector3(x + hw, topR)); _v.Add(new Vector3(x - hw, bottom)); _v.Add(new Vector3(x + hw, bottom));
            _uv.Add(new Vector2(u0, v0)); _uv.Add(new Vector2(u1, v0)); _uv.Add(new Vector2(u0, v1)); _uv.Add(new Vector2(u1, v1));
            Color ct = Shade(Mathf.Min(topL, topR) - ground), cb = Shade(bottom - ground);
            _c.Add(ct); _c.Add(ct); _c.Add(cb); _c.Add(cb);
            _t.Add(n); _t.Add(n + 1); _t.Add(n + 2); _t.Add(n + 2); _t.Add(n + 1); _t.Add(n + 3);
        }

        // Calmer than the car, a little darker near the ground.
        private Color Shade(float height) { float k = Mathf.Lerp(0.78f, 0.95f, Mathf.Clamp01(height / 2.5f)); var l = _road.Ground.Light; return new Color(l.r * k, l.g * k, l.b * k, 1f); }

        // The world's ground heaped around the foot.
        private void Mound(ref Slot s)
        {
            float hw = Half(s.tower), x = s.k * Spacing, y = RoadGround.ContactY, w = hw + 0.35f, u = x / VergeTile; u -= Mathf.Floor(u); int n = _v.Count;
            float a = Mathf.Clamp01(s.grow * 3f);
            for (int i = 0; i < 4; i++)
            {
                float dx = i == 0 ? -w : i == 1 ? -hw : i == 2 ? hw : w; var c = new Color(1f, 1f, 1f, i == 0 || i == 3 ? 0f : a);
                _v.Add(new Vector3(x + dx, y + MoundUp)); _v.Add(new Vector3(x + dx, y - MoundDown)); _c.Add(c); _c.Add(c);
                _uv.Add(new Vector2(u + dx / VergeTile, 1f)); _uv.Add(new Vector2(u + dx / VergeTile, 0f));
                if (i > 0) { int b = n + i * 2; _tm.Add(b - 2); _tm.Add(b); _tm.Add(b - 1); _tm.Add(b - 1); _tm.Add(b); _tm.Add(b + 1); }
            }
        }
    }
}
