using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// Draws the endless background. Four looping pixel-art layers scroll at different speeds; every few hundred
    /// metres the scenery cross-fades to a new remix (see BackgroundRemixer), so a long run keeps changing.
    /// Looks only: it reads the camera and nothing else, and knows nothing about the road or the game rules.
    /// </summary>
    public class BackgroundDirector : MonoBehaviour
    {
        private const int Layers = BackgroundSkin.LayerCount;

        // World height the camera looked at when the layers were placed. Layers lag this by their stick factor
        // so a fall or a climb does not drag the whole backdrop with it.
        private const float ReferenceY = 2.3f;
        /// <summary>Camera height at which the scene sits exactly on the bottom of the view. Menus that frame the car differently set their own.</summary>
        public float RestY { get; set; } = ReferenceY;
        public void ResetRestY() { RestY = ReferenceY; }
        private static readonly float[] StickY = { 1f, 0.95f, 0.9f, 0.85f };
        private static readonly int[] Orders = { -50, -46, -42, -38 };
        private const int FillOrder = -39, GroundOrder = -37;
        // Painted worlds with solid ground: the near layer stands still in the world with its ground line at RoadGround.LineY; far and mid keep their
        // place above it and sink back to the bottom of the view as the camera climbs, so no gap ever opens under them.
        private const float GroundLinePx = 117f, GroundOverlapPx = 62f, HillsSink = 0.45f;
        // The near art is solid only in its bottom ~8% (72 of 864 px). The ground fill reaches this far (in view-scale units)
        // above the bottom of the near layer, then fades out over FeatherUnits, so it never shows a hard edge or hides
        // the near art's own ground line.
        private const float FillSolidUnits = 1.1f, FeatherUnits = 0.6f;
        private const float SkySpare = 0.6f;      // metres; the strongest camera shake is 0.5
        private const int OverlayOrder = -49, SunOrder = -48, CloudOrder = -47;   // sky < stars < sun/moon < clouds < far layer
        private const int MaxClouds = 4;
        private const float CloudPeriod = 64f;                // world units before a cloud repeats (at scale 1)

        private const float RegionMin = 450f, RegionRange = 350f; // metres before the next remix
        private const float FadeLength = 160f;                      // metres a cross-fade takes

        private sealed class Slot
        {
            public readonly SpriteRenderer[] layer = new SpriteRenderer[Layers];
            public SpriteRenderer fill;
            public SpriteRenderer ground;    // painted worlds: the ground continued below the near layer
            public readonly float[] phase = new float[Layers];    // where the view centre is on each layer, in tiles
            public float cloudPhase;      // how far the clouds have drifted, in repeats
            public float lastX; public bool placed;
            public SpriteRenderer feather;   // soft top edge of the fill (alpha 1 at the bottom, 0 at the top)
            public SpriteRenderer overlay;
            public SpriteRenderer sun;
            public readonly SpriteRenderer[] clouds = new SpriteRenderer[MaxClouds];
            public BackgroundRecipe recipe;
            public float alpha;
            public GameObject root;

            /// <summary>Nothing to show: hide the slot, so its fill never stands in the world where it was last laid out.</summary>
            public void Clear() { recipe = null; placed = false; root.SetActive(false); }
        }

        private Slot _a, _b;
        private System.Random _rng;
        private bool _anchorPending = true;
        private float _anchorX, _nextAt, _fadeStart;
        private bool _fading;
        private bool _locked;   // a single scene shown as drawn: no remix, no cross-fade
        private static Sprite _whiteSprite, _featherSprite;

        /// <summary>The scene on screen (null before the first world is applied).</summary>
        public BackgroundSkin CurrentSkin => _a != null && _a.recipe != null ? _a.recipe.baseSkin : null;

        /// <summary>World height of the lower edge of the painted ground when the normal view is <paramref name="baseHalfHeight"/> high: the lowest point the camera may show. Minus infinity in a world without painted ground.</summary>
        public float GroundBottomY(float baseHalfHeight)
        {
            var r = _a != null ? _a.recipe : null;
            if (r == null || r.artStyle != ArtStyle.Smooth || r.baseSkin == null || r.baseSkin.ground == null || r.sprites[Layers - 1] == null) return float.NegativeInfinity;
            float s = baseHalfHeight * 2f / SmoothArt.BackgroundHeightUnits, px = s / r.sprites[Layers - 1].pixelsPerUnit; var g = r.baseSkin.ground;
            return RoadGround.LineY - (GroundLinePx - GroundOverlapPx) * px - g.rect.height / g.pixelsPerUnit * s;
        }

        public EnvironmentTheme CurrentTheme { get; private set; } = EnvironmentTheme.Country;

        public void Init()
        {
            _a = CreateSlot("A", 0);
            _b = CreateSlot("B", 1);
            ApplyTheme(EnvironmentTheme.Country);
        }

        /// <summary>Start a fresh remix for this world. Called when the world is picked and at the start of every run.</summary>
        public void ApplyTheme(EnvironmentTheme theme)
        {
            _locked = false;
            CurrentTheme = theme;
            _rng = new System.Random(unchecked(System.Environment.TickCount * 397 + (int)theme));

            var recipe = BackgroundRemixer.Make(theme, _rng, null);
            if (recipe == null) return;

            Assign(_a, recipe);
            _a.alpha = 1f;
            _b.alpha = 0f;
            _b.Clear();
            _fading = false;
            _anchorPending = true;

            var cam = Camera.main;
            if (cam != null) cam.backgroundColor = recipe.fill;
        }

        /// <summary>Show one scene exactly as drawn for the whole run (worlds that have no remix pool).</summary>
        public void ApplySkin(BackgroundSkin skin)
        {
            if (skin == null) return;
            var recipe = BackgroundRemixer.FromSkin(skin);
            _locked = true;
            Assign(_a, recipe);
            _a.alpha = 1f;
            _b.alpha = 0f;
            _b.Clear();
            _fading = false;
            _anchorPending = true;
            var cam = Camera.main;
            if (cam != null) cam.backgroundColor = recipe.fill;
        }

        /// <summary>Half view height without the zoom effects of a run. Scenery that stands in the world keeps this size, so a zoom moves the camera and not the trees. 0 = use the camera's size.</summary>
        public float BaseHalfHeight { get; set; }

        public void Follow(Camera cam)
        {
            if (cam == null || _a == null || _a.recipe == null) return;

            float camX = cam.transform.position.x;
            if (_anchorPending)
            {
                _anchorX = camX;
                _nextAt = NextRegionLength();
                _anchorPending = false;
            }

            Advance(camX - _anchorX);
            Layout(_a, cam);
            if (_b.alpha > 0f && _b.recipe != null) Layout(_b, cam);
        }

        // ------------------------------------------------------------------ regions and fading
        private void Advance(float progress)
        {
            if (_locked) return;
            if (!_fading && progress >= _nextAt)
            {
                var next = BackgroundRemixer.Make(CurrentTheme, _rng, _a.recipe);
                if (next != null)
                {
                    Assign(_b, next);
                    _b.alpha = 0f;
                    _fading = true;
                    _fadeStart = progress;
                }
                else _nextAt = progress + NextRegionLength();
            }

            if (_fading)
            {
                float t = Mathf.Clamp01((progress - _fadeStart) / FadeLength);
                t = t * t * (3f - 2f * t);
                _b.alpha = t;
                _a.alpha = 1f - t;

                if (progress - _fadeStart >= FadeLength)
                {
                    var done = _a; _a = _b; _b = done;
                    _a.alpha = 1f;
                    _b.alpha = 0f;
                    _b.Clear();
                    _fading = false;
                    _nextAt = progress + NextRegionLength();
                }
            }
        }

        private float NextRegionLength() { return RegionMin + (float)_rng.NextDouble() * RegionRange; }

        // ------------------------------------------------------------------ drawing
        private void Layout(Slot slot, Camera cam)
        {
            var recipe = slot.recipe;
            Vector3 c = cam.transform.position;
            float viewH = cam.orthographicSize * 2f;
            float viewW = viewH * cam.aspect;
            float worldH = (BaseHalfHeight > 0f ? BaseHalfHeight : cam.orthographicSize) * 2f;
            float dx = slot.placed ? c.x - slot.lastX : c.x;      // the scroll is summed up step by step: a zoom changes the size of a tile, never the place on it
            slot.lastX = c.x;

            // The whole layer height always equals the view height (one art pixel is viewH / sprite height world units).
            bool anyFading = _fading;

            for (int l = 0; l < Layers; l++)
            {
                var sr = slot.layer[l];
                var sprite = recipe.sprites[l];
                if (sr == null || sprite == null) continue;

                float nativeW = sprite.rect.width / sprite.pixelsPerUnit;
                float nativeH = sprite.rect.height / sprite.pixelsPerUnit;
                bool smooth = recipe.artStyle == ArtStyle.Smooth;
                // Pixel: layer height == view height. Smooth: layers keep their own height (the 864 px near layer is 1.5x the view)
                // at a scale set by the view, and sit on the bottom edge of the view.
                var ground = recipe.baseSkin != null && smooth ? recipe.baseSkin.ground : null;
                bool standing = ground != null && l == Layers - 1;      // the near layer of a painted world stands still in the world
                float s = smooth ? (standing ? worldH : viewH) / SmoothArt.BackgroundHeightUnits : viewH / nativeH;
                float spare = smooth && l == 0 ? SkySpare : 0f;      // the sky reaches past every edge of the view, so a shaking camera never looks beside it
                s *= 1f + 2f * spare / viewH;
                float pxWorld = viewH / sprite.rect.height; // one art pixel in world units
                float tileW = nativeW * s;

                int tiles = 2 * Mathf.CeilToInt((viewW + 4f * SkySpare) / (2f * tileW)) + 3; // odd count, always wider than the view
                float scroll = recipe.scroll[l];
                float phase = (slot.placed ? slot.phase[l] : -recipe.offset01[l]) + dx * (standing ? 1f : scroll) / tileW;
                phase -= Mathf.Round(phase);                       // the tile nearest the view centre; keeps the number small on a long run
                slot.phase[l] = phase;
                float x = c.x - phase * tileW;
                float y = RestY + (c.y - RestY) * StickY[l];
                if (smooth) y += (nativeH * s - viewH) * 0.5f - spare;   // bottom-aligned
                if (ground != null && l > 0)
                {
                    float unit = s / sprite.pixelsPerUnit, bottomAt = RoadGround.LineY - GroundLinePx * unit;       // world height of the near layer's lower edge
                    float lift = Mathf.Max(0f, bottomAt - (RestY - viewH * 0.5f) - (c.y - RestY) * HillsSink);
                    if (standing) y = bottomAt + nativeH * s * 0.5f;
                    else y += l == 1 ? lift * 0.6f : lift;      // the far hills rise less, so sun and sky stay open
                }

                // Pixel art snaps to the art-pixel grid so nothing shimmers while the camera moves.
                // Smooth art scrolls in float: snapping would make clean edges stutter.
                if (recipe.artStyle == ArtStyle.Pixel)
                {
                    x = Mathf.Round(x / pxWorld) * pxWorld;
                    y = Mathf.Round(y / pxWorld) * pxWorld;
                }

                sr.transform.position = new Vector3(x, y, 0f);
                sr.transform.localScale = new Vector3(s, s, 1f);
                { var ns = new Vector2(tiles * nativeW, nativeH); if (sr.size != ns) sr.size = ns; }   // a tiled sprite regenerates its mesh when size is written; only write on change

                // The sky of the outgoing slot stays opaque while the new one fades in, so no gap ever shows.
                float a = (l == 0 && slot == _a && anyFading) ? 1f : slot.alpha;
                var tint = recipe.tint[l];
                sr.color = new Color(tint.r, tint.g, tint.b, a);

                if (l == Layers - 1 && slot.fill != null)
                {
                    // Anchored to the true bottom of the near layer (y here already includes the bottom-align shift).
                    float nearBottom = smooth ? y - nativeH * s * 0.5f : y - viewH * 0.5f;
                    float solidTop = nearBottom + (smooth ? FillSolidUnits * s : 0f);
                    if (ground == null) slot.ground.enabled = false;
                    else
                    {
                        float gw = ground.rect.width / ground.pixelsPerUnit, gh = ground.rect.height / ground.pixelsPerUnit, top = nearBottom + GroundOverlapPx * s / sprite.pixelsPerUnit;
                        // One slab. The view never goes below it (GroundBottomY), so nothing is needed under it.
                        float gTile = gw * s; var gr = slot.ground; gr.enabled = true;
                        if (gr.sprite != ground) gr.sprite = ground;
                        gr.transform.position = new Vector3(x, top - gh * s * 0.5f, 0f); gr.transform.localScale = new Vector3(s, s, 1f);
                        var gs = new Vector2((2 * Mathf.CeilToInt(viewW / (2f * gTile)) + 3) * gw, gh); if (gr.size != gs) gr.size = gs;
                        gr.color = new Color(tint.r, tint.g, tint.b, a);
                        solidTop = top - gh * s + 0.05f;
                    }
                    float h = solidTop - (nearBottom - 40f);
                    slot.fill.transform.position = new Vector3(c.x, solidTop - h * 0.5f, 0f);
                    slot.fill.transform.localScale = new Vector3(viewW + 40f, h, 1f);
                    var f = recipe.fill;
                    // The outgoing slot keeps an opaque fill (like its sky) so the fade never lets ghost props show through.
                    float fa = (slot == _a && anyFading) ? 1f : slot.alpha;
                    var fc = new Color(f.r * tint.r, f.g * tint.g, f.b * tint.b, fa);
                    slot.fill.color = fc;
                    if (slot.feather != null)
                    {
                        slot.feather.enabled = smooth && ground == null;
                        float fh = FeatherUnits * s;
                        slot.feather.transform.position = new Vector3(c.x, solidTop, 0f);   // pivot at the bottom edge
                        slot.feather.transform.localScale = new Vector3((viewW + 40f) * 32f, fh, 1f);
                        slot.feather.color = fc;
                    }
                }
            }

            LayoutDecor(slot, c, dx, viewH, viewW);
            slot.placed = true;
        }

        // Sun and clouds of a smooth scene. Cheap: at most five renderers, no allocations.
        private void LayoutDecor(Slot slot, Vector3 c, float dx, float viewH, float viewW)
        {
            var recipe = slot.recipe;
            float s = viewH / SmoothArt.BackgroundHeightUnits;
            var tint = recipe.tint[0];
            float a = slot.alpha;

            if (slot.overlay != null && recipe.overlay != null)
            {
                // Same geometry as the sky (scroll 0, bottom-aligned), tiled along X.
                var ov = recipe.overlay;
                float nativeW = ov.rect.width / ov.pixelsPerUnit, nativeH = ov.rect.height / ov.pixelsPerUnit;
                s *= 1f + 2f * SkySpare / viewH;      // like the sky
                float tileW = nativeW * s;
                int tiles = 2 * Mathf.CeilToInt((viewW + 4f * SkySpare) / (2f * tileW)) + 3;
                float oy = RestY + (c.y - RestY) * StickY[0] + (nativeH * s - viewH) * 0.5f - SkySpare;
                slot.overlay.transform.position = new Vector3(c.x, oy, 0f);
                slot.overlay.transform.localScale = new Vector3(s, s, 1f);
                s = viewH / SmoothArt.BackgroundHeightUnits;
                { var os = new Vector2(tiles * nativeW, nativeH); if (slot.overlay.size != os) slot.overlay.size = os; }
                slot.overlay.color = new Color(tint.r, tint.g, tint.b, (slot == _a && _fading) ? 1f : a);
            }

            if (slot.sun != null && recipe.sun != null)
            {
                slot.sun.transform.position = new Vector3(c.x + viewW * 0.30f, c.y + viewH * 0.27f, 0f);
                slot.sun.transform.localScale = new Vector3(s, s, 1f);
                slot.sun.color = new Color(tint.r, tint.g, tint.b, a);
            }

            // Summed up step by step like the layers: a zoom (a jump, a fall) changes the size of the clouds, never where they are.
            float period = CloudPeriod * s;
            slot.cloudPhase = Mathf.Repeat((slot.placed ? slot.cloudPhase : 0f) + dx * recipe.cloudScroll / period, 1f);
            for (int i = 0; i < MaxClouds; i++)
            {
                var sr = slot.clouds[i];
                if (sr == null || i >= recipe.clouds.Length || recipe.clouds[i] == null) continue;
                float seed = recipe.cloudSeed[i];
                // Spread the clouds evenly along the repeat, nudged by the seed, then take the copy nearest the camera.
                float at = (i + 0.5f * seed) / MaxClouds - slot.cloudPhase; at -= Mathf.Round(at);
                float yFrac = 0.10f + 0.30f * (((i * 0.37f + seed * 0.6f) % 1f));
                float scale = s * (0.8f + 0.4f * ((seed * 3.7f) % 1f));
                sr.transform.position = new Vector3(c.x + at * period, c.y + viewH * yFrac, 0f);
                sr.transform.localScale = new Vector3(scale, scale, 1f);
                sr.color = new Color(tint.r, tint.g, tint.b, a * 0.95f);
            }
        }

        private void Assign(Slot slot, BackgroundRecipe recipe)
        {
            slot.recipe = recipe; slot.placed = false;
            slot.root.SetActive(true);
            for (int l = 0; l < Layers; l++)
            {
                var sr = slot.layer[l];
                sr.sprite = recipe.sprites[l];
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.tileMode = SpriteTileMode.Continuous;
                sr.flipX = recipe.flip[l];
            }

            slot.overlay.sprite = recipe.overlay;
            slot.overlay.drawMode = SpriteDrawMode.Tiled;
            slot.overlay.tileMode = SpriteTileMode.Continuous;
            slot.overlay.enabled = recipe.overlay != null;
            slot.sun.sprite = recipe.sun;
            slot.sun.enabled = recipe.sun != null;
            for (int i = 0; i < MaxClouds; i++)
            {
                var cs = i < recipe.clouds.Length ? recipe.clouds[i] : null;
                slot.clouds[i].sprite = cs;
                slot.clouds[i].enabled = cs != null;
            }
        }

        private Slot CreateSlot(string name, int slotIndex)
        {
            var slot = new Slot();
            var root = RuntimeParts.Group("Background_" + name, transform);
            slot.root = root.gameObject;

            for (int l = 0; l < Layers; l++)
            {
                var sr = RuntimeParts.Sprite("Layer" + l, root);
                sr.sharedMaterial = SpriteFactory.SpriteMaterial;
                sr.sortingOrder = Orders[l];
                slot.layer[l] = sr;
            }
            slot.ground = MakeDecor(root, "Ground", GroundOrder);
            slot.ground.drawMode = SpriteDrawMode.Tiled; slot.ground.tileMode = SpriteTileMode.Continuous;

            slot.overlay = MakeDecor(root, "Overlay", OverlayOrder);
            slot.sun = MakeDecor(root, "Sun", SunOrder);
            for (int i = 0; i < MaxClouds; i++) slot.clouds[i] = MakeDecor(root, "Cloud" + i, CloudOrder);

            slot.fill = RuntimeParts.Sprite("Fill", root);
            slot.fill.sharedMaterial = SpriteFactory.SpriteMaterial;
            slot.fill.sprite = WhiteSprite();
            slot.fill.sortingOrder = FillOrder;

            slot.feather = RuntimeParts.Sprite("FillFeather", root);
            slot.feather.sharedMaterial = SpriteFactory.SpriteMaterial;
            slot.feather.sprite = FeatherSprite();
            slot.feather.sortingOrder = FillOrder;
            slot.Clear();
            return slot;
        }

        private static SpriteRenderer MakeDecor(Transform root, string name, int order)
        {
            var sr = RuntimeParts.Sprite(name, root);
            sr.sharedMaterial = SpriteFactory.SpriteMaterial;
            sr.sortingOrder = order;
            sr.enabled = false;
            return sr;
        }

        // 2x64 white strip, alpha 1 at the bottom to 0 at the top; 1 unit tall, 1/32 unit wide, pivot bottom-centre.
        private static Sprite FeatherSprite()
        {
            if (_featherSprite != null) return _featherSprite;
            var tex = new Texture2D(2, 64, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[128];
            for (int y = 0; y < 64; y++)
            {
                float t = 1f - y / 63f;
                byte a = (byte)Mathf.RoundToInt(255f * t * t * (3f - 2f * t));
                px[y * 2] = px[y * 2 + 1] = new Color32(255, 255, 255, a);
            }
            tex.SetPixels32(px);
            tex.Apply();
            _featherSprite = Sprite.Create(tex, new Rect(0, 0, 2, 64), new Vector2(0.5f, 0f), 64f);
            return _featherSprite;
        }

        private static Sprite WhiteSprite()
        {
            if (_whiteSprite != null) return _whiteSprite;
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var px = new Color32[16];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 255);
            tex.SetPixels32(px);
            tex.Apply();
            _whiteSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            return _whiteSprite;
        }
    }
}
