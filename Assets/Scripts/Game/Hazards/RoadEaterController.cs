using System;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// Scene side of the Road-Eater: drives <see cref="RoadEaterModel"/>, deletes road bite by bite through <see cref="RoadBuilder.EatBefore"/>
    /// (mesh and collider in the same call, at the moment the jaws shut), detects crossed road gaps, runs the hot pepper and feeds <see cref="EaterRig"/>, which draws the monster. It holds no rules: every number comes from
    /// <see cref="MonsterDefinitionSO"/>, every decision from the model. Plain class owned by the manager; the few sprites are created once.
    /// </summary>
    public sealed class RoadEaterController
    {
        private readonly RoadBuilder _road;
        private readonly MonsterDefinitionSO _d;
        private readonly Camera _cam;
        private readonly RoadEaterModel _model;
        private EaterRig _rig;
        private float _startX, _carX, _carY, _rescueCd, _edgeY, _slope; private int _biteIndex; private bool _edgeKnown;
        private bool _hasLook; private string _lookWorld; private Color _lookTint; private float _lookSat = 1f, _lookVal = 1f;
        private Transform _pepper; private int _pepperAt; private int _pepperState; private float _pepperT; private Vector2 _pepperFrom;      // 0 none, 1 on the road ahead, 2 flying to the mouth
        private EaterVariantSO _variant; private EaterSignatureModule _sig; private EaterCounterplay _counter; private readonly EaterHost _host = new EaterHost();
        private bool _inGap;

        public RoadEaterModel Model => _model;
        /// <summary>The manager supplies these; the controller never reads the player, the HUD or the save.</summary>
        public Action<string> Cue;
        public Action<string> Banner;
        public Action<float> Shake;
        /// <summary>The Snap resolved: the manager costs a heart (a shield absorbs it) and calls <see cref="RoadEaterModel.OnLifeLost"/> through the normal crash path.</summary>
        public Action Bite;
        public Action<bool> Cleared;          // true = timeout retreat, false = escape
        public Action NearMissed;
        /// <summary>A lunge that would have hit was dodged.</summary>
        public Action Dodged;
        public Action ChaseStarted;
        private float _hintIn; private bool _hinted; private const float HintDelay = 1.9f;
        /// <summary>The hot pepper reached the mouth.</summary>
        public Action PepperEaten;
        /// <summary>The player can answer a real lunge now (boost ready or payable, or ink for a ramp). Otherwise lunges fall short.</summary>
        public Func<bool> CounterAvailable = () => true;
        /// <summary>Gap list B fixes: the tank fraction (0..1) and a way to place a rescue ink ahead of the car while it is chased and nearly empty.</summary>
        public Func<float> Ink01 = () => 1f;
        public Action RescueInk;
        public EaterHost Host => _host;
        /// <summary>The surface under the Eater (set by the manager to <c>RoadGameManager.MonsterSurfaces</c>); null = no surface effects.</summary>
        public IMonsterSurfaceQuery Surfaces;
        public EaterVariantSO Variant => _variant;
        /// <summary>Set when the chase ended by a counterplay option (not a plain escape): the manager pays the variant reward.</summary>
        public EaterVariantSO DefeatedVariant { get; private set; }
        public EaterCounterplay Counter => _counter;
        public int PursuitPhase => _counter != null ? _counter.PursuitPhase : 1;

        public RoadEaterController(RoadBuilder road, MonsterDefinitionSO data, Camera cam)
        {
            _road = road; _d = data; _cam = cam; _model = new RoadEaterModel(data); _host.Road = road;
            _model.Raised += OnEvent;
        }

        /// <summary>World variant (null = the plain Countryside Road-Eater). Call before <see cref="Begin"/>.</summary>
        public void Configure(EaterVariantSO v, string worldId = null)
        {
            bool look = v == null && worldId != null && EaterVariantSO.TryLook(worldId, out _lookTint, out _lookSat, out _lookVal);
            if (_variant == v && look == _hasLook && (!look || _lookWorld == worldId)) return;
            _hasLook = look; _lookWorld = look ? worldId : null;
            DestroyModules(); _variant = v; ApplyLook();
            if (v != null) { _sig = EaterSignatures.Create(v.signature); _counter = EaterCounterplays.Create(v.defeat); }
        }

        private void DestroyModules() { if (_sig != null) _sig.Destroy(); if (_counter != null) _counter.Destroy(); _sig = null; _counter = null; }

        public void Begin(float startX, uint seed)
        {
            _startX = startX; _model.Reset(seed); _inGap = false; DefeatedVariant = null; _rescueCd = 0f; _edgeKnown = false; _biteIndex = int.MinValue; HidePepper(); _pepperAt = _d.pepperAfterLunges;
            Collectible.EatenBeforeX = float.NegativeInfinity;
            _host.ChaseStartX = startX; _host.HideMaw = false; _host.UseMawOverride = false; _host.ForceEatX = float.NegativeInfinity;
            if (_sig != null) _sig.Begin(_variant, _host, seed);
            if (_counter != null) _counter.Begin(_variant, _host);
            SetVisible(false);
        }

        public void Stop() { _model.Reset(1u); HidePepper(); SetVisible(false); if (_sig != null) _sig.Stop(); if (_counter != null) _counter.Stop(); Collectible.EatenBeforeX = float.NegativeInfinity; }

        public void Warn() { _model.BeginWarn(); }

        public void StartChase(float carWorldX)
        {
            float oldest = _road.OldestRoadX();
            float behind = float.IsNaN(oldest) ? _d.startGap : carWorldX - oldest;
            _model.StartChase(carWorldX - _startX, behind);
        }

        public void OnLifeLost(float carWorldX)
        {
            _model.OnLifeLost(carWorldX - _startX); if (_counter != null) _counter.OnLifeLost(); if (_sig != null) _sig.Interrupt();
            if (_model.State == EaterState.Pushback) Banner?.Invoke("PHEW!");
        }

        public void Tick(float dt, float carWorldX, float carY, float carSpeed, bool airborne, bool boosting)
        {
            if (!_model.Alive) return;
            float carS = carWorldX - _startX; _carX = carWorldX; _carY = carY;
            if (Surfaces != null && _model.Chasing) { var fx = Surfaces.MonsterAt(_startX + _model.S); _model.ApplySurface(fx.SlowMul, fx.EatMul, fx.StunS); }
            else if (_model.SurfaceSlowMul != 1f || _model.SurfaceEatMul != 1f) _model.ApplySurface(1f, 1f, 0f);
            _model.StalkGap = StalkGapForView(carWorldX); _model.CanCounter = CounterAvailable();
            _model.Tick(dt, carS, carSpeed, airborne, boosting);
            TickVariant(dt, carWorldX, carY, airborne, boosting);
            if (_model.Eating) EatRoad(false);
            TickPepper(dt, carWorldX, carY, carSpeed);
            if (_hintIn > 0f && (_hintIn -= dt) <= 0f && _model.Chasing) Banner?.Invoke("DODGE ITS BITES!");
            UpdateVisual(dt, carWorldX, carY);
        }

        /// <summary>Stalk distance that keeps the head on screen: the data's gap, less on narrow screens.</summary>
        private float StalkGapForView(float carX)
        {
            if (_cam == null) return _d.targetGap;
            float visible = carX - (_cam.transform.position.x - _cam.orthographicSize * _cam.aspect);
            return Mathf.Clamp(visible - _d.viewHeadShown, Mathf.Min(_d.stalkGapMin, _d.targetGap), _d.targetGap);
        }

        private void TickVariant(float dt, float carX, float carY, bool airborne, bool boosting)
        {
            if (_model.Chasing)
            {
                _rescueCd -= dt;
                if (_rescueCd <= 0f && Ink01() < _d.inkRescueThreshold) { _rescueCd = 6f; RescueInk?.Invoke(); }    // forced rescue ink: a chase never strands the player without ink
            }
            if (_variant != null && !_model.Chasing && _sig != null) _sig.Interrupt();
            if (_variant == null || !_model.Chasing) return;
            var h = _host; h.CarPos = new Vector2(carX, carY); h.Grounded = !airborne; h.Boosting = boosting; h.EaterX = _startX + _model.S; h.Gap = _model.Gap; h.Eating = _model.Eating;
            h.Clock += dt; h.ForceEatX = float.NegativeInfinity;
            float my = _road.TryGetRoadYAtX(h.EaterX, out float ry) ? ry : carY; h.MawPos = new Vector2(h.EaterX, my + 1.3f);
            h.Phase = PursuitPhase;
            bool can = _model.State == EaterState.Track && !_model.Telegraphing && _model.GraceLeft <= 0f && _model.Gap >= _d.snapCancelGap;      // never on top of a lunge
            can &= _model.Lunges >= _d.specialAfterLunges && _model.Gap <= _d.specialMaxGap;                                         // the leap is learned first, then the special attack joins
            if (_sig != null) { _sig.Tick(dt, can); if (_sig.Busy) _model.HoldLunge(_d.specialGapSeconds); }
            if (_counter == null || _model.Lunges < _d.counterAfterLunges) return;
            if (!_hinted && !_model.Telegraphing) { _hinted = true; if (_counter.Hint.Length > 0) Banner?.Invoke(_counter.Hint); }      // how to beat this one
            if (_counter.Tick(dt) && _model.Chasing) { DefeatedVariant = _variant; _model.Retreat(false); }
        }

        /// <summary>Road is eaten bite by bite: when the mouth has moved one bite further the jaws shut and that piece is gone in the same frame (mesh and collider). A CHOMP bites at once.</summary>
        private void EatRoad(bool chomp)
        {
            float bite = Mathf.Max(0.5f, _d.biteWidth), front = _startX + _model.EatFront;
            if (_host.ForceEatX > front) front = Mathf.Min(_host.ForceEatX, _carX - _d.protectedZone);
            int idx = Mathf.FloorToInt(front / bite); if (idx == _biteIndex && !chomp) return;
            float edge = chomp ? front : idx * bite; _biteIndex = idx;
            if (edge > Collectible.EatenBeforeX) Collectible.EatenBeforeX = edge;                               // pickups over eaten road are swallowed with it
            if (_road.TryGetRoadYAtX(edge + 0.2f, out float ey)) { _slope = _road.TryGetRoadYAtX(edge + 1.7f, out float ny) ? Mathf.Atan2(ny - ey, 1.5f) * Mathf.Rad2Deg : 0f; _edgeY = ey; _edgeKnown = true; }
            int n = _road.EatBefore(edge, 0f, 0f, 2);
            if (n > 0 && _rig != null) { _rig.BiteRoad(new Vector2(edge - bite, _edgeY), new Vector2(edge, _edgeY), RoadColor(), chomp); if (chomp || (idx & 1) == 0) Cue?.Invoke("sfx.eater.bite"); }
            if (!_road.HasRoadAt(edge + 0.1f))
            {
                if (!_inGap)
                {
                    _inGap = true;
                    float next = _road.NextRoadStartAfter(edge);
                    if (!float.IsNaN(next)) _model.OnGapReached(next - edge);
                }
            }
            else _inGap = false;
        }

        private Color RoadColor() { var skin = _road.CurrentSkin; if (skin == null) return new Color(0.45f, 0.36f, 0.28f); var c = Color.Lerp(skin.roadColor, skin.underColor, 0.4f); c.a = 1f; return c; }

        // ------------------------------------------------------------------ hot pepper: a surprise on the road that goes back into its mouth
        private void TickPepper(float dt, float carX, float carY, float carSpeed)
        {
            if (_pepperState == 0)
            {
                if (_pepperAt <= 0 || !_model.Eating || _model.Lunges < _pepperAt) return;
                float x = carX + _d.pepperAheadM + Mathf.Max(0f, carSpeed) * 0.5f; if (!_road.TryGetRoadYAtX(x, out float y)) y = carY;
                EnsurePepper(); _pepperFrom = new Vector2(x, y + _d.pepperHeight); _pepperT = 0f; _pepperState = 1; _pepper.position = _pepperFrom; _pepper.localScale = Vector3.one; _pepper.gameObject.SetActive(true); if (!_model.Telegraphing && !_model.RealLunge) Banner?.Invoke("GRAB THE PEPPER!"); return;
            }
            _pepperT += dt;
            if (!_model.Chasing) { HidePepper(); return; }
            if (_pepperState == 1)
            {
                if (_road.TryGetRoadYAtX(_pepperFrom.x, out float ry)) _pepperFrom.y = Mathf.Lerp(_pepperFrom.y, ry + _d.pepperHeight, 4f * dt);
                _pepper.position = _pepperFrom + Vector2.up * (0.18f * Mathf.Sin(_pepperT * 5f)); _pepper.localRotation = Quaternion.Euler(0f, 0f, 14f * Mathf.Sin(_pepperT * 3.4f));
                _pepper.localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(_pepperT * 9f));
                if (Vector2.Distance(new Vector2(carX, carY), _pepper.position) <= _d.pepperReach) { _pepperState = 2; _pepperT = 0f; _pepperFrom = _pepper.position; Cue?.Invoke(StageCues.EaterPepper); }
                else if (_pepperFrom.x < carX - 5f) { HidePepper(); _pepperAt = _model.Lunges + _d.pepperEvery; }
                return;
            }
            float k = Mathf.Clamp01(_pepperT / Mathf.Max(0.1f, _d.pepperThrowSeconds)); Vector2 to = _rig != null && _rig.Visible ? _rig.ThroatWorld : new Vector2(_startX + _model.S, carY);
            _pepper.position = Vector2.Lerp(_pepperFrom, to, k) + Vector2.up * (10f * k * (1f - k)); _pepper.Rotate(0f, 0f, 900f * dt); _pepper.localScale = Vector3.one * (1f - 0.35f * k);
            if (k < 1f) return;
            HidePepper(); _pepperAt = _model.Lunges + _d.pepperEvery;
            if (_model.Feed(_d.pepperTire)) PepperEaten?.Invoke();
        }

        private void EnsurePepper() { if (_pepper == null) _pepper = SpriteFactory.CreateSprite("HotPepper", null, HazardShapes.Pepper(), Color.white, 16).transform; }
        private void HidePepper() { _pepperState = 0; if (_pepper != null) _pepper.gameObject.SetActive(false); }

        private void OnEvent(EaterEvent e)
        {
            switch (e)
            {
                case EaterEvent.WarnStart: Cue?.Invoke("sfx.eater.chew"); Shake?.Invoke(0.3f); break;
                case EaterEvent.ChaseStart: Cue?.Invoke("sfx.eater.roar"); Shake?.Invoke(0.35f); SetVisible(true); _hintIn = HintDelay; _hinted = false; ChaseStarted?.Invoke(); break;
                case EaterEvent.SurgeTelegraph:
                    if (_model.RealLunge) { Cue?.Invoke("vo.rob0.eater.surge"); Banner?.Invoke("JUMP OR BOOST!"); Shake?.Invoke(0.2f); }
                    else Cue?.Invoke("sfx.eater.growl");
                    break;
                case EaterEvent.SurgeStart: Cue?.Invoke("sfx.eater.roar"); break;
                case EaterEvent.Chomp: EatRoad(true); Cue?.Invoke("sfx.eater.chomp"); Shake?.Invoke(0.32f); break;
                case EaterEvent.Dodged: Dodged?.Invoke(); break;
                case EaterEvent.Fed: if (_rig != null) { _rig.Swallow(); _rig.Burn(2.4f); } Cue?.Invoke("sfx.eater.roar"); Shake?.Invoke(0.4f); break;
                case EaterEvent.SnapStart: Cue?.Invoke("vo.rob0.eater.snap"); Shake?.Invoke(0.3f); break;
                case EaterEvent.ChewStart: Cue?.Invoke("sfx.eater.jumpChew"); break;
                case EaterEvent.Bite: Cue?.Invoke("vo.rob0.eater.hit"); if (_rig != null) _rig.Swallow(); Bite?.Invoke(); break;
                case EaterEvent.NearMiss: Cue?.Invoke("vo.rob0.eater.nearmiss"); NearMissed?.Invoke(); break;
                case EaterEvent.Escaped: Cue?.Invoke(DefeatedVariant != null ? DefeatedVariant.announcerCueId : "vo.rob0.eater.escape"); Cleared?.Invoke(false); break;
                case EaterEvent.TimedOut: Cue?.Invoke("vo.rob0.eater.retreat"); Cleared?.Invoke(true); break;
                case EaterEvent.Gone: SetVisible(false); break;
            }
        }

        // ------------------------------------------------------------------ view
        private void SetVisible(bool on)
        {
            if (on && _rig == null) { _rig = new EaterRig(HazardArtSet.Load()); ApplyLook(); }
            if (_rig != null) _rig.Show(on);
        }

        private const float SatFollow = 0.8f, ValFollow = 0.75f;
        private void ApplyLook()
        {
            if (_rig == null) return;
            if (_variant == null) { _rig.SetLook(_hasLook, _lookTint, _lookSat, _lookVal); return; }
            Color.RGBToHSV(_variant.tint, out _, out float sat, out float v);
            _rig.SetLook(true, _variant.tint, _variant.satScale > 0f ? _variant.satScale : Mathf.Lerp(1f, Mathf.Max(0.35f, sat), SatFollow), _variant.valScale > 0f ? _variant.valScale : Mathf.Lerp(1f, Mathf.Max(0.5f, v), ValFollow));
        }

        private void UpdateVisual(float dt, float carX, float carY)
        {
            if (_rig == null) return;
            float x = _startX + _model.S, bite = Mathf.Max(0.5f, _d.biteWidth);
            if (_road.TryGetRoadYAtX(x + 0.6f, out float ry)) { _edgeY = ry; _edgeKnown = true; }                // behind its own bite there is no road: it stays at the height of the edge
            float y = _edgeKnown ? _edgeY : carY - 0.6f;
            var p = new EaterPose
            {
                State = _model.State, Band = _model.Band, Mouth = _host.UseMawOverride ? _host.MawOverride - Vector2.up * 1.3f : new Vector2(x, y), Slope = _slope,
                Bite01 = Mathf.Repeat((_startX + _model.EatFront) / bite, 1f), Crouch01 = _model.Crouch01, Lunge01 = _model.Lunge01, Recover01 = _model.Recover01,
                Real = _model.RealLunge, Stunned = _model.StunLeft > 0f, Hidden = _host.HideMaw, Stamina01 = _model.Chasing ? 1f - _model.EscapeProgress01 : 0f
            };
            _rig.Tick(dt, in p);
            Collectible.EaterMouth = _rig.ThroatWorld;
        }

        public void Destroy() { DestroyModules(); if (_pepper != null) UnityEngine.Object.Destroy(_pepper.gameObject); _pepper = null; if (_rig != null) _rig.Destroy(); _rig = null; }
    }
}
