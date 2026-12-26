using System.Collections.Generic;
using UnityEngine;

namespace RoadBuilderGame
{
    public enum VehicleType
    {
        ClassicRed = 0,
        SportCyan = 1,
        MonsterTruck = 2
    }

    [System.Serializable]
    public class VehicleData
    {
        public VehicleType type;
        public string displayName;
        public float baseSpeed;
        public float maxSpeed;
        public float acceleration;
        public float bodyWidth;
        public float bodyHeight;
        public float wheelRadius;
        public float wheelMass;
        public float suspensionFreq;
        public int costCoins;
    }

    /// <summary>
    /// Data for a catalogue vehicle: one assembled sprite (wheels drawn in it) plus the physics numbers.
    /// The car drives on two invisible wheels placed under the sprite.
    /// </summary>
    /// <summary>A wheel cut out of a vehicle picture: round sprite plus its centre and radius in picture pixels (from the top-left).</summary>
    [System.Serializable]
    public class WheelArt
    {
        public Sprite sprite;
        public float cx, cy, r;
        [Tooltip("Visual only: scales the drawn wheel about its own centre (the joint anchor). Physics radius and colliders never change. 0 counts as 1.")]
        public float visualScale;
    }

    [System.Serializable]
    public class VehicleRig
    {
        public string id;
        public Sprite body;
        public float width = 2.4f;
        public float mass = 1.45f;
        public float torque = 34f;
        public float speedMultiplier = 1f;
        [Tooltip("Optional: wheels cut out of the picture. With two or more, the outer two become the physics wheels and spin.")]
        public WheelArt[] wheels;
        [Tooltip("Opt-in for long-wheelbase vehicles whose wheels sit off the body centre: puts the centre of mass (x) midway between the two wheel anchors so the body does not pitch on slopes.")]
        public bool centerMassOnWheels;
        [Tooltip("Smooth wheel layout v4 (wheels_v4.json): every wheel in the list is a physics wheel with its own radius (3 for the tandem trucks). Off = the outer two, sharing the rear wheel's radius.")]
        public bool perWheelPhysics;
        [Tooltip("Optional: the shared animated driver (DriverRig). Visual only. No art = the driver, if any, is painted into the body.")]
        public DriverSeat driver;
    }

    public class RoadCar : MonoBehaviour
    {
        public VehicleType vehicleType = VehicleType.ClassicRed;

        [Header("Drive & Hill Climbing")]
        public float TargetSpeed = 4.5f;
        public bool MotorOn;
        public float maxTorquePerWheel = 34f;
        public float torqueGain = 1.35f;
        [Tooltip("Extra forward traction assist when climbing steep hills")]
        public float hillClimbAssistForce = 14f;

        /// <summary>Catalogue vehicles scale the manager's base speed by this.</summary>
        public float SpeedMultiplier { get; private set; } = 1f;
        public Rigidbody2D Body { get; private set; }
        public bool HeadHit { get; set; }
        /// <summary>The living driver, or null when this vehicle has none.</summary>
        public DriverRig Driver { get; private set; }
        /// <summary>Held at the start line: motor off and no rolling, but the suspension still works. <see cref="MotorOn"/> keeps its value and counts again after the release.</summary>
        public bool Held { get; set; }

        private ContactFilter2D _groundFilter = new ContactFilter2D { useTriggers = false, useLayerMask = false };

        /// <summary>True while a wheel or the body touches something solid (pickups, which are triggers, do not count).</summary>
        public bool IsGrounded
        {
            get
            {
                if (Body == null) return true;
                if (_wheels != null) foreach (var w in _wheels) if (w != null && w.IsTouching(_groundFilter)) return true;
                return Body.IsTouching(_groundFilter);
            }
        }

        /// <summary>Where the rear and front tyres touch the road, and where the exhaust is (world space; effects only).</summary>
        public Vector2 RearContact => Contact(0);
        public Vector2 FrontContact => Contact(_wheels.Length - 1);
        private Vector2 Contact(int i) { var w = _wheels[i]; return w != null ? w.position + Vector2.down * (_baseRadii[i] * Scale * 0.9f) : Body.position; }
        public Vector2 Exhaust => Body.transform.TransformPoint(_backAnchor.x / Scale - 0.45f, -0.12f, 0f);

        /// <summary>Boost: raises forward speed to at least <paramref name="speed"/> without the unstick hop.</summary>
        public void BoostKick(float speed)
        {
            if (Body == null) return;
            // The speed step goes to the WHOLE rig: chassis AND wheels get the same linear step and the wheels' spin is set to the rolling rate of the new speed, so the tyres do not
            // slip (the slip impulse below the centre of mass was what pitched the nose of the pickup, monster truck and tractor). The wheels' drive target is eased too
            // (DriveTarget) and the chassis spin is damped for a moment (StepKick).
            var v = Body.linearVelocity;
            if (v.x >= speed) return;
            float dv = speed - v.x;
            Body.linearVelocity = new Vector2(speed, v.y);
            if (_wheels != null)
                for (int i = 0; i < _wheels.Length; i++)
                    if (_wheels[i] != null)
                    {
                        var wv = _wheels[i].linearVelocity; _wheels[i].linearVelocity = new Vector2(wv.x + dv, wv.y);
                        _wheels[i].angularVelocity = -(wv.x + dv) / RollRadius(i) * Mathf.Rad2Deg;      // same radius as the drive target, or a small wheel is told two different spins at once
                    }
            if (_driveInit) _driveTarget = Mathf.Max(_driveTarget, speed);
            _stabilizeLeft = KickStabilize;
        }

        private float _stabilizeLeft;
        private const float KickStabilize = 0.45f;      // seconds of extra pitch damping after a boost kick

        private void StepKick()
        {
            if (_stabilizeLeft <= 0f) return;
            _stabilizeLeft -= Time.fixedDeltaTime;
            Body.angularVelocity *= 0.6f;
        }

        // Eased drive speed: the wheel motors chase this, not TargetSpeed directly, so a boost (or its end) is a ramp instead of a torque step that pitches the chassis.
        private float _driveTarget; private bool _driveInit;
        private const float DriveRiseAccel = 9f, DriveFallAccel = 4f, DriveReverseAccel = 30f;       // m/s^2; reversing (Reverse Drive event) stays snappy
        private float DriveTarget => _driveInit ? _driveTarget : TargetSpeed;

        // ---- Stage-event hooks (Gravity Shift, Wind Canyon, Tiny/Giant, Fragile). Plain data in, nothing about events in here.
        /// <summary>Extra acceleration in m/s^2 applied every physics step (wind). Zero is free.</summary>
        public Vector2 WindAccel;
        /// <summary>Gravity multiplier on the car (body and wheels only; the world gravity is never touched).</summary>
        public float GravityMul { get; private set; } = 1f;
        /// <summary>Uniform vehicle scale (1 = normal). Colliders, wheels, joints, mass and torque follow it.</summary>
        public float Scale { get; private set; } = 1f;
        private float _impactMps;

        /// <summary>Largest collision speed along a contact normal since the last call (m/s), then reset. Wheels and body both report.</summary>
        public float ConsumeImpact() { float v = _impactMps; _impactMps = 0f; return v; }
        internal void NoteImpact(float normalSpeed) { if (normalSpeed > _impactMps) _impactMps = normalSpeed; }

        public void SetGravityMul(float g)
        {
            if (Mathf.Approximately(g, GravityMul) || Body == null) { GravityMul = g; return; }
            GravityMul = g;
            Body.gravityScale = g;
            if (_wheels != null) for (int i = 0; i < _wheels.Length; i++) if (_wheels[i] != null) _wheels[i].gravityScale = g;
        }

        /// <summary>
        /// Physics-safe uniform scale: body and wheel transforms scale (their colliders follow), mass and torque scale with the area (s^2) so the car keeps its
        /// feel, the wheel joints are rebuilt on the scaled anchors and the wheels are re-seated under the body. Reverts exactly with SetScale(1).
        /// </summary>
        public void SetScale(float s)
        {
            s = Mathf.Clamp(s, 0.3f, 3f);
            if (Body == null || Mathf.Approximately(s, Scale)) return;
            float r = s / Scale;
            float mr = r * r;
            Scale = s;
            Body.transform.localScale = new Vector3(s, s, 1f);
            Body.mass *= mr;
            maxTorquePerWheel *= mr;
            _wheelRadius = _baseWheelRadius * s;
            _backAnchor *= r; _frontAnchor *= r;
            if (r > 1f) Body.position += Vector2.up * ((r - 1f) * (_baseWheelRadius + 0.35f));      // a growing car is lifted so the bigger wheels do not start inside the road
            Quaternion rot = Quaternion.Euler(0f, 0f, Body.rotation);
            for (int i = 0; _wheels != null && i < _wheels.Length; i++)
            {
                var w = _wheels[i];
                if (w == null) continue;
                _anchors[i] *= r;
                w.transform.localScale = new Vector3(s, s, 1f);
                w.mass *= mr;
                Vector2 pos = Body.position + (Vector2)(rot * _anchors[i]);
                w.position = pos; w.transform.position = pos;
                w.linearVelocity = Body.linearVelocity;
            }
            if (_joints != null) for (int i = 0; i < _joints.Length; i++) if (_joints[i] != null) { _joints[i].enabled = false; _joints[i].enabled = true; }   // rebuilds the joint on the scaled anchor
        }

        private Rigidbody2D[] _wheels;
        private Collider2D _shell;
        private WheelJoint2D[] _joints;
        private float _baseWheelRadius = 0.42f;
        private float _wheelRadius = 0.42f;
        private Vector2 _backAnchor;
        private Vector2 _frontAnchor;
        private Vector2[] _anchors;          // one per physics wheel, body space, current scale
        private float[] _baseRadii;          // one per physics wheel at scale 1
        private SpriteRenderer[] _renderers;
        private bool _invisibleWheels;
        private WheelArt[] _arts;
        private float _artScale;
        private bool _isInvincible;
        private float _invincibleTimer;
        private float _lowSpeedTimer;

        /// <param name="art">Smooth uses the smooth body and its own wheel when SmoothSliceArt has them; anything missing falls back to the original sprites. Size and colliders are identical either way.</param>
        public static RoadCar Create(Vector2 position, VehicleType type, ArtStyle art = ArtStyle.Pixel)
        {
            var car = RuntimeParts.Car("Car_" + type);
            car.vehicleType = type;
            car.Build(position, type, art);
            return car;
        }

        /// <summary>Builds a catalogue vehicle from its rig data.</summary>
        public static RoadCar Create(Vector2 position, VehicleRig rig)
        {
            var car = RuntimeParts.Car("Car_" + rig.id);
            car.Build(position, rig);
            car.Driver = DriverRig.Attach(car, rig);
            if (car.Driver != null) car._renderers = car.GetComponentsInChildren<SpriteRenderer>();      // hit flash and tint include the driver
            return car;
        }

        void Build(Vector2 position, VehicleRig rig)
        {
            float w = Mathf.Max(1f, rig.width);
            Vector2 sz = rig.body != null ? rig.body.bounds.size : new Vector2(2.4f, 0.9f);
            float h = w * sz.y / Mathf.Max(0.01f, sz.x);
            float wr = Mathf.Clamp(h * 0.3f, 0.22f, 0.5f);
            maxTorquePerWheel = rig.torque;
            SpeedMultiplier = rig.speedMultiplier;
            _invisibleWheels = true;
            var wheels = rig.wheels;
            if (wheels != null && wheels.Length >= 2 && rig.body != null)
            {
                // Wheels cut from the picture: physics wheels sit exactly where the drawn ones are and the cut-out discs spin on top.
                WheelArt back = wheels[0], front = wheels[0];
                foreach (var wa in wheels) { if (wa.cx < back.cx) back = wa; if (wa.cx > front.cx) front = wa; }
                float k = w / rig.body.rect.width;
                Vector2 Anchor(WheelArt wa) => new Vector2((wa.cx - rig.body.rect.width * 0.5f) * k, (rig.body.rect.height * 0.5f - wa.cy) * k);
                _artScale = k;
                if (rig.perWheelPhysics)
                {
                    var sorted = new List<WheelArt>(wheels);
                    sorted.Sort((a, b) => a.cx.CompareTo(b.cx));
                    var an = new Vector2[sorted.Count]; var rad = new float[sorted.Count];
                    for (int i = 0; i < an.Length; i++) { an[i] = Anchor(sorted[i]); rad[i] = Mathf.Clamp(sorted[i].r * k, MinWheelRadius, 1f); }
                    _arts = sorted.ToArray();
                    BuildCore(position, rig.body, null, w, h, rad[0], rig.mass, an, rad);
                }
                else
                {
                    _arts = new[] { back, front };
                    float wrr = Mathf.Clamp(back.r * k, 0.18f, 1f);
                    BuildCore(position, rig.body, null, w, h, wrr, rig.mass, new[] { Anchor(back), Anchor(front) }, new[] { wrr, wrr });
                }
                if (rig.centerMassOnWheels) Body.centerOfMass = new Vector2((Anchor(back).x + Anchor(front).x) * 0.5f, Body.centerOfMass.y);
                return;
            }
            // No cut-outs: wheel centres sit a little inside the ends, bottoms level with the bottom of the picture.
            float ay = -h * 0.5f + wr;
            BuildCore(position, rig.body, null, w, h, wr, rig.mass,
                new[] { new Vector2(-0.30f * w, ay), new Vector2(0.30f * w, ay) }, new[] { wr, wr });
        }

        void Build(Vector2 position, VehicleType type, ArtStyle art)
        {
            string bodyPath = "RoadBuilder/CarBody";
            string wheelPath = "RoadBuilder/Wheel";
            float w = 2.4f, h = 0.9f, wr = 0.42f;
            float mass = 1.45f;
            Vector2 backAnchor = new Vector2(-0.72f, -0.42f);
            Vector2 frontAnchor = new Vector2(0.72f, -0.42f);
            maxTorquePerWheel = 34f;

            if (type == VehicleType.SportCyan)
            {
                bodyPath = "RoadBuilder/SportCarBody";
                w = 2.4f; h = 0.8f; wr = 0.40f;
                mass = 1.3f;
                maxTorquePerWheel = 38f;
                backAnchor = new Vector2(-0.70f, -0.38f);
                frontAnchor = new Vector2(0.70f, -0.38f);
            }
            else if (type == VehicleType.MonsterTruck)
            {
                bodyPath = "RoadBuilder/MonsterTruckBody";
                w = 2.6f; h = 1.1f; wr = 0.52f;
                mass = 2.0f;
                maxTorquePerWheel = 52f;
                backAnchor = new Vector2(-0.78f, -0.48f);
                frontAnchor = new Vector2(0.78f, -0.48f);
            }

            Sprite bodySprite = Resources.Load<Sprite>(bodyPath);
            Sprite wheelSprite = null;
            if (art == ArtStyle.Smooth)
            {
                var smooth = SmoothSliceArt.Load();
                if (smooth != null)
                {
                    // Per-vehicle art; each missing piece falls back to the original sprite (and the shared Wheel).
                    if (smooth.Body(type) != null) bodySprite = smooth.Body(type);
                    wheelSprite = smooth.Wheel(type);
                }
            }
            if (wheelSprite == null) wheelSprite = Resources.Load<Sprite>(wheelPath);
            BuildCore(position, bodySprite, wheelSprite, w, h, wr, mass, new[] { backAnchor, frontAnchor }, new[] { wr, wr });
        }

        // Shared by every car: creating them per car leaked two materials per run.
        private static PhysicsMaterial2D _tyreMat, _bodyMat;
        private static PhysicsMaterial2D TyreMaterial => _tyreMat != null ? _tyreMat : (_tyreMat = new PhysicsMaterial2D("Tyre") { friction = 2.4f, bounciness = 0.04f });
        private static PhysicsMaterial2D BodyMaterial => _bodyMat != null ? _bodyMat : (_bodyMat = new PhysicsMaterial2D("CarBody") { friction = 0.0f, bounciness = 0.02f });

        void BuildCore(Vector2 position, Sprite bodySprite, Sprite wheelSprite, float w, float h, float wr, float mass,
            Vector2[] anchors, float[] radii)
        {
            _wheelRadius = wr; _baseWheelRadius = wr;

            // High-grip rubber tyres & zero-friction skidplate on chassis so the bumper never snags in dips!
            var tyreMat = TyreMaterial;
            var bodyMat = BodyMaterial;

            // ---- Body ----
            Body = RuntimeParts.CarBody(transform, position);
            var bodyGo = Body.gameObject;
            Body.useAutoMass = false;
            Body.mass = mass;
            Body.angularDamping = 0.8f;
            Body.interpolation = RigidbodyInterpolation2D.Interpolate;
            Body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            Body.centerOfMass = new Vector2(0f, -0.25f);

            // Chamfered / boat-hulled bottom collider (lifted front & rear bumper approaches)
            // Prevents the front nose or tail from digging into concave road valleys!
            Vector2[] shape =
            {
                N(0.18f, 0.28f, w, h),
                N(0.82f, 0.28f, w, h),
                N(0.96f, 0.45f, w, h),
                N(0.96f, 0.58f, w, h),
                N(0.82f, 0.58f, w, h),
                N(0.68f, 0.95f, w, h),
                N(0.38f, 0.95f, w, h),
                N(0.25f, 0.58f, w, h),
                N(0.04f, 0.58f, w, h),
                N(0.04f, 0.45f, w, h)
            };
            var poly = bodyGo.GetComponent<PolygonCollider2D>(); _shell = poly;
            poly.points = shape;
            poly.sharedMaterial = bodyMat;
            bodyGo.GetComponent<CarImpactSensor>().car = this;

            var bodySr = SpriteFactory.CreateSprite("BodySprite", bodyGo.transform,
                bodySprite != null ? bodySprite : SpriteFactory.Box(new Color(0.9f, 0.2f, 0.2f)), Color.white, 5);
            FitWidth(bodySr, w, h);
            _bodyVisual = bodySr.transform; _bodyRest = _bodyVisual.localScale;

            // Roof Sensor
            var head = RuntimeParts.CarRoof(bodyGo.transform);
            head.transform.localPosition = N(0.53f, 0.93f, w, h);
            var headCol = head.GetComponent<CircleCollider2D>();
            headCol.isTrigger = true;
            headCol.radius = 0.20f;
            head.car = this;

            // ---- Wheels ----
            int n = anchors.Length;
            _anchors = (Vector2[])anchors.Clone(); _baseRadii = (float[])radii.Clone();
            _backAnchor = anchors[0];
            _frontAnchor = anchors[n - 1];
            _joints = new WheelJoint2D[n];
            _wheels = new Rigidbody2D[n];
            for (int i = 0; i < n; i++)
            {
                string wn = i == 0 ? "BackWheel" : (i == n - 1 ? "FrontWheel" : "MidWheel" + i);
                WheelArt art = _arts != null && _arts.Length == n ? _arts[i] : null;
                _wheels[i] = CreateWheel(wn, position, anchors[i], radii[i], wheelSprite, tyreMat, art, out _joints[i]);
            }

            _renderers = GetComponentsInChildren<SpriteRenderer>();
        }

        Rigidbody2D CreateWheel(string name, Vector2 bodyPos, Vector2 anchor, float radius, Sprite sprite, PhysicsMaterial2D mat, WheelArt art, out WheelJoint2D joint)
        {
            var rb = RuntimeParts.CarWheel(name, transform, bodyPos + anchor);
            var go = rb.gameObject;
            rb.useAutoMass = false;
            rb.mass = 0.55f;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            var col = go.GetComponent<CircleCollider2D>();
            col.radius = radius;
            col.sharedMaterial = mat;
            go.GetComponent<CarImpactSensor>().car = this;

            // Catalogue vehicles have their wheels drawn into the body picture, so their physics wheels stay invisible.
            if (art != null && art.sprite != null)
            {
                float d = art.sprite.rect.width * _artScale * (art.visualScale > 0f ? art.visualScale : 1f);      // the cut-out is a square of whole pixels; visualScale only enlarges the drawing about the anchor
                var sr = SpriteFactory.CreateSprite("WheelSprite", go.transform, art.sprite, Color.white, 6);
                Vector2 b = art.sprite.bounds.size;
                sr.transform.localScale = new Vector3(d / b.x, d / b.y, 1f);
            }
            else if (sprite != null || !_invisibleWheels)
            {
                Sprite s = sprite != null ? sprite : SpriteFactory.Circle;
                var sr = SpriteFactory.CreateSprite("WheelSprite", go.transform, s, Color.white, 6);
                float size = radius * 2f * 1.03f;
                Vector2 b = s.bounds.size;
                sr.transform.localScale = new Vector3(size / b.x, size / b.y, 1f);
            }

            joint = Body.gameObject.AddComponent<WheelJoint2D>();      // how many there are is vehicle data (2 or 3 wheels), so they are not in the prefab
            joint.connectedBody = rb;
            joint.autoConfigureConnectedAnchor = false;
            joint.anchor = anchor;
            joint.connectedAnchor = Vector2.zero;
            joint.enableCollision = false;
            joint.useMotor = true;
            joint.motor = new JointMotor2D { motorSpeed = -600f, maxMotorTorque = maxTorquePerWheel * 12f };
            joint.suspension = new JointSuspension2D { angle = 90f, frequency = 6.5f, dampingRatio = 0.8f };
            return rb;
        }

        /// <summary>Short hop (flappy events): body AND wheels leave the ground together. Lifting only the body gained about 0.3 m because the grounded wheels hold the suspension down.</summary>
        public void ApplyHop(float vy)
        {
            if (Body == null) return;
            _plainUntil = Time.time + 0.5f;                 // a hop is not a ramp: it never becomes a flip
            var v = Body.linearVelocity; v.y = Mathf.Max(v.y, 0f) + vy; Body.linearVelocity = v;
            if (_wheels != null) for (int i = 0; i < _wheels.Length; i++) if (_wheels[i] != null) { var wv = _wheels[i].linearVelocity; wv.y = Mathf.Max(wv.y, 0f) + vy; _wheels[i].linearVelocity = wv; }
        }

        public void TriggerInvincibility(float duration = 2.0f)
        {
            _isInvincible = true;
            _invincibleTimer = duration;
        }

        public bool IsInvincible => _isInvincible;

        /// <summary>Cheat god mode: a steady subtle cyan tint instead of the hit-flash (set by the manager; never flickers).</summary>
        public bool GodVisual
        {
            get => _godVisual;
            set
            {
                if (_godVisual == value) return;
                _godVisual = value;
                foreach (var r in _renderers) if (r != null) r.color = value ? new Color(0.78f, 1f, 1f, 1f) : Color.white;
            }
        }
        private bool _godVisual;

        // ---- Landing: the picture squashes and springs back (looks only; colliders never change).
        /// <summary>Raised once when the car touches down after real air time: seconds in the air, impact 0..1.</summary>
        public event System.Action<float, float> Landed;
        /// <summary>Seconds of the squash; the game sets it from the tuning asset.</summary>
        public float SquashSeconds = 0.1f, SquashAmount = 0.16f;
        private Transform _bodyVisual; private Vector3 _bodyRest; private float _airTime, _fallSpeed, _squashT = 1f, _squashK;

        private void TickLanding()
        {
            if (Body == null || _bodyVisual == null) return;
            if (!IsGrounded) { _airTime += Time.deltaTime; _fallSpeed = Mathf.Max(0f, -Body.linearVelocity.y); }
            else if (_airTime > 0f)
            {
                if (_airTime > 0.25f)
                {
                    float hit = Mathf.Clamp01(Mathf.Max(_fallSpeed / 9f, _airTime * 0.5f));
                    _squashT = 0f; _squashK = hit; Landed?.Invoke(_airTime, hit);
                }
                _airTime = 0f; _fallSpeed = 0f;
            }
            if (_squashT >= 1f) return;
            _squashT = Mathf.Min(1f, _squashT + Time.deltaTime / Mathf.Max(0.02f, SquashSeconds * 3f));      // down in one third, back with one small overshoot
            float s = _squashT < 0.34f ? Mathf.Sin(_squashT / 0.34f * Mathf.PI * 0.5f) : Mathf.Cos((_squashT - 0.34f) / 0.66f * Mathf.PI * 1.5f) * (1f - _squashT) * 1.5f;
            s *= SquashAmount * _squashK;
            if (_squashT >= 1f) s = 0f;
            _bodyVisual.localScale = new Vector3(_bodyRest.x * (1f + s * 0.6f), _bodyRest.y * (1f - s), _bodyRest.z);
        }

        private void Update()
        {
            TickLanding();
            if (_godVisual) { _invincibleTimer -= Time.deltaTime; if (_invincibleTimer <= 0f) _isInvincible = false; return; }
            if (_isInvincible)
            {
                _invincibleTimer -= Time.deltaTime;
                bool flash = (Mathf.FloorToInt(Time.time * 12f) % 2) == 0;
                foreach (var r in _renderers)
                {
                    if (r != null)
                    {
                        var c = r.color;
                        c.a = flash ? 0.35f : 1f;
                        r.color = c;
                    }
                }

                if (_invincibleTimer <= 0f)
                {
                    _isInvincible = false;
                    foreach (var r in _renderers)
                    {
                        if (r != null)
                        {
                            var c = r.color;
                            c.a = 1f;
                            r.color = c;
                        }
                    }
                }
            }
        }

        /// <summary>Smallest physics wheel radius at scale 1: a wheel cut from vehicle art is never smaller.</summary>
        public const float MinWheelRadius = 0.12f;
        /// <summary>Wheel spin (deg/s) that rolls wheel i at TargetSpeed. The floor is only a spin-rate guard and scales with the car; above it every wheel size reaches the same road speed.</summary>
        private float WheelTargetDeg(int i) => -DriveTarget / RollRadius(i) * Mathf.Rad2Deg;
        /// <summary>The one rolling radius of wheel i (current scale). Every spin calculation uses it.</summary>
        private float RollRadius(int i) => Mathf.Max(MinWheelRadius, _baseRadii[i]) * Scale;

        /// <summary>Speed the car may never exceed, set by the game from the tuning asset. X is a margin above the drive target, Y is up, Z is down (m/s).</summary>
        public Vector3 SpeedLimits = new Vector3(9f, 13f, 26f);

        /// <summary>Containment for any force that would launch the car (a wind, a pull, a bad contact): the whole rig is held under one terminal speed, so its parts keep their relative motion.</summary>
        private void GuardSpeed()
        {
            var v = Body.linearVelocity;
            float maxX = Mathf.Max(6f, Mathf.Abs(TargetSpeed)) + SpeedLimits.x;
            var c = new Vector2(Mathf.Clamp(v.x, -maxX, maxX), Mathf.Clamp(v.y, -SpeedLimits.z, SpeedLimits.y));
            Vector2 d = c - v;
            if (d.x == 0f && d.y == 0f) return;
            Body.linearVelocity = c;
            for (int i = 0; i < _wheels.Length; i++) if (_wheels[i] != null) _wheels[i].linearVelocity += d;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (d.sqrMagnitude > 4f) Debug.LogWarning("[SpeedGuard] " + v.ToString("F1") + " -> " + c.ToString("F1") + " target=" + TargetSpeed.ToString("0.0") + " rot=" + Body.rotation.ToString("0") + " wind=" + WindAccel + " grav=" + GravityMul + " grounded=" + IsGrounded);
#endif
        }

        void FixedUpdate()
        {
            if (_wheels == null || Body == null) return;
            if (!_driveInit) { _driveTarget = TargetSpeed; _driveInit = true; }
            else _driveTarget = Mathf.MoveTowards(_driveTarget, TargetSpeed, (TargetSpeed < 0f || _driveTarget < 0f ? DriveReverseAccel : TargetSpeed > _driveTarget ? DriveRiseAccel : DriveFallAccel) * Time.fixedDeltaTime);

            StepKick();
            GuardSpeed();
            Balance();
            if (Held) { SetRollSpeed(0f); _lowSpeedTimer = 0f; }

            if (WindAccel.x != 0f || WindAccel.y != 0f)
            {
                Body.AddForce(WindAccel * Body.mass);
                for (int i = 0; i < _wheels.Length; i++) if (_wheels[i] != null) _wheels[i].AddForce(WindAccel * _wheels[i].mass);
            }

            if (!MotorOn || Held)
            {
                if (_joints != null)
                {
                    for (int i = 0; i < _joints.Length; i++)
                        if (_joints[i] != null) _joints[i].useMotor = false;
                }
                return;
            }


            // 1. Drive both WheelJoint2D motors AND direct wheel torque for unstoppable hill climbing
            if (_joints != null)
            {
                for (int i = 0; i < _joints.Length; i++)
                {
                    if (_joints[i] != null)
                    {
                        _joints[i].useMotor = true;
                        _joints[i].motor = new JointMotor2D
                        {
                            motorSpeed = WheelTargetDeg(i),
                            maxMotorTorque = maxTorquePerWheel * 15f * _drive01
                        };
                    }
                }
            }

            bool anyWheelGrounded = false;
            for (int wi = 0; wi < _wheels.Length; wi++)
            {
                var w = _wheels[wi];
                if (w != null)
                {
                    float errRad = (WheelTargetDeg(wi) - w.angularVelocity) * Mathf.Deg2Rad;
                    w.AddTorque(Mathf.Clamp(errRad * torqueGain, -maxTorquePerWheel, maxTorquePerWheel) * _drive01);
                    if (w.IsTouching(_groundFilter)) anyWheelGrounded = true;
                }
            }

            // 2. Hill-Climb Traction Assist & Anti-Stall Boost:
            // When wheels or chassis touch the road and forward speed drops below TargetSpeed,
            // apply smooth forward drive along the car's right vector so steep hills & valleys never stall the car!
            // Solid road only: IsTouchingLayers also counted coins, rings and other triggers, so a car tipped nose-up in the air could be pushed along its nose for as long as it touched one.
            bool bodyTouching = Body.IsTouching(_groundFilter);
            float forwardVel = Vector2.Dot(Body.linearVelocity, Body.transform.right);

            if ((anyWheelGrounded || bodyTouching) && forwardVel < TargetSpeed * 0.85f && Body.linearVelocity.x < TargetSpeed && Body.transform.right.x > 0.2f)
            {
                float speedDeficit = Mathf.Clamp01((TargetSpeed - forwardVel) / Mathf.Max(1f, TargetSpeed));
                Vector2 driveDir = ((Vector2)Body.transform.right + Vector2.right * 0.35f).normalized;
                Body.AddForce(driveDir * (hillClimbAssistForce * speedDeficit * _drive01 * Body.mass), ForceMode2D.Force);
            }

            // 3. Automatic Unstick Pulse:
            // If the car has been wedged in a deep valley (speed < 0.6 m/s) for > 0.45 seconds,
            // push it forward along the road until it rolls again.
            if (MotorOn && Body.linearVelocity.magnitude < 0.65f)
            {
                _lowSpeedTimer += Time.fixedDeltaTime;
                if (_lowSpeedTimer > 0.45f)
                {
                    _lowSpeedTimer = 0f;
                    NudgeUnstick();
                }
            }
            else
            {
                _lowSpeedTimer = 0f;
            }
        }

        /// <summary>
        /// Pushes a wedged car forward along its nose and levels it a little. Never a hop: a car that still cannot move is put back on the road by StuckWatch.
        /// </summary>
        public void NudgeUnstick()
        {
            if (Body == null) return;
            float push = Mathf.Max(TargetSpeed * 0.6f, 3f);
            Vector2 nose = Body.transform.right;
            Body.linearVelocity = new Vector2(push, Mathf.Clamp(nose.y / Mathf.Max(0.35f, nose.x) * push, 0f, 1.5f));
            Body.angularVelocity = 0f;
            // Level out extreme pitch if wedged nose-up or nose-down
            float zAngle = Body.rotation;
            Body.rotation = Mathf.LerpAngle(zAngle, 0f, 0.55f);
        }

        /// <summary>Moves the whole rig along the road at this speed with the tyres rolling (0 = stands still). Up and down stays with the physics.</summary>
        public void SetRollSpeed(float vx)
        {
            if (Body == null) return;
            Body.linearVelocity = new Vector2(vx, Body.linearVelocity.y);
            if (_wheels == null) return;
            for (int i = 0; i < _wheels.Length; i++)
                if (_wheels[i] != null) { _wheels[i].linearVelocity = new Vector2(vx, _wheels[i].linearVelocity.y); _wheels[i].angularVelocity = -vx / RollRadius(i) * Mathf.Rad2Deg; }
        }

        /// <summary>Moves the whole rig sideways at once, keeping its pose and speed.</summary>
        public void ShiftX(float dx)
        {
            if (Body == null || Mathf.Abs(dx) < 0.0005f) return;
            Shift(Body, dx);
            if (_wheels != null) for (int i = 0; i < _wheels.Length; i++) if (_wheels[i] != null) Shift(_wheels[i], dx);
        }

        private static void Shift(Rigidbody2D rb, float dx) { Vector2 p = rb.position + new Vector2(dx, 0f); rb.position = p; rb.transform.position = p; }

        /// <summary>World box around everything that is drawn of the car.</summary>
        public Bounds SeenBounds
        {
            get
            {
                var all = new Bounds(); bool any = false;
                foreach (var r in GetComponentsInChildren<SpriteRenderer>())
                {
                    if (!r.enabled || r.sprite == null) continue;
                    if (any) all.Encapsulate(r.bounds); else { all = r.bounds; any = true; }
                }
                return all;
            }
        }

        /// <summary>Game over: motor off and the whole rig stops simulating, so nothing keeps rolling under the result screen. A fresh car is built for revive or retry.</summary>
        public void Freeze()
        {
            MotorOn = false; Held = false;
            if (_joints != null) for (int i = 0; i < _joints.Length; i++) if (_joints[i] != null) _joints[i].useMotor = false;
            if (_wheels != null) for (int i = 0; i < _wheels.Length; i++) if (_wheels[i] != null) { _wheels[i].linearVelocity = Vector2.zero; _wheels[i].angularVelocity = 0f; _wheels[i].simulated = false; }
            if (Body != null) { Body.linearVelocity = Vector2.zero; Body.angularVelocity = 0f; Body.simulated = false; }
        }

        /// <summary>A wheel slipped under the road at the raw end of a road piece while the body stayed above: the car hangs on the road and cannot free itself.</summary>
        public bool Straddles(RoadBuilder road)
        {
            if (Body == null || _wheels == null || !road.TryGetRoadYAtX(Body.position.x, out float under) || Body.position.y < under - 0.3f) return false;
            for (int i = 0; i < _wheels.Length; i++)
                if (_wheels[i] != null && road.TryGetRoadYAtX(_wheels[i].position.x, out float y) && _wheels[i].position.y < y - 0.1f) return true;
            return false;
        }

        /// <summary>Back on the road, rolling, with a short blink. Used when the car got stuck; nothing is lost.</summary>
        /// <summary>World height of the lowest point of the car: a tyre or, when it is tilted, the bodywork.</summary>
        public float LowestPoint
        {
            get
            {
                float low = _shell != null ? _shell.bounds.min.y : Body.position.y;
                if (_wheels != null) for (int i = 0; i < _wheels.Length; i++) if (_wheels[i] != null) low = Mathf.Min(low, _wheels[i].position.y - RollRadius(i));
                return low;
            }
        }

        /// <summary>Lifts a car that has sunk below this height until it lies on it, whatever way it is turned.</summary>
        public void RestOn(float height)
        {
            float up = height - LowestPoint;
            if (up <= 0f) return;
            Body.position += Vector2.up * up; Body.transform.position += Vector3.up * up;
            if (_wheels != null) for (int i = 0; i < _wheels.Length; i++) if (_wheels[i] != null) { _wheels[i].position += Vector2.up * up; _wheels[i].transform.position += Vector3.up * up; }
        }

        public void SetBackOnRoad(Vector2 surface, float speed)
        {
            RespawnSafely(surface); TriggerInvincibility(0.8f);
            Body.linearVelocity = new Vector2(speed, 0f);
            for (int i = 0; i < _wheels.Length; i++) _wheels[i].linearVelocity = new Vector2(speed, 0f);
        }

        public void RespawnSafely(Vector2 safeRoadSurfacePos)
        {
            HeadHit = false;
            _lowSpeedTimer = 0f;
            Vector2 targetBodyPos = safeRoadSurfacePos + new Vector2(0f, 1.15f);
            targetBodyPos.y += RespawnDropAdjust(targetBodyPos);

            if (Body != null)
            {
                Body.linearVelocity = Vector2.zero;
                Body.angularVelocity = 0f;
                Body.position = targetBodyPos;
                Body.rotation = 0f;
                Body.transform.position = targetBodyPos;
                Body.transform.rotation = Quaternion.identity;
            }

            if (_wheels != null && _wheels.Length >= 2)
            {
                for (int i = 0; i < _wheels.Length; i++)
                {
                    Vector2 pos = targetBodyPos + _anchors[i];
                    _wheels[i].linearVelocity = Vector2.zero;
                    _wheels[i].angularVelocity = 0f;
                    _wheels[i].position = pos;
                    _wheels[i].rotation = 0f;
                    _wheels[i].transform.position = pos;
                    _wheels[i].transform.rotation = Quaternion.identity;
                }
            }

            TriggerInvincibility(2.5f);
        }

        /// <summary>
        /// One-off: how far to move the respawn pose vertically so the lowest wheel hangs ~1 cm above the real road collider
        /// (no wheel inside the road, no long drop: both made a landing spike). Zero when no road is found below.
        /// </summary>
        private float RespawnDropAdjust(Vector2 bodyPos)
        {
            const float gap = 0.01f;
            float best = float.MaxValue; bool found = false;
            for (int i = 0; _anchors != null && i < _anchors.Length; i++)
            {
                Vector2 c = bodyPos + _anchors[i];
                var hits = Physics2D.RaycastAll(new Vector2(c.x, c.y + 4f), Vector2.down, 10f);
                for (int h = 0; h < hits.Length; h++)
                {
                    if (hits[h].collider == null || hits[h].collider.isTrigger || hits[h].collider.GetComponentInParent<RoadChunk>() == null) continue;
                    float clearance = (c.y - _baseRadii[i] * Scale) - hits[h].point.y;
                    if (clearance < best) best = clearance;
                    found = true; break;
                }
            }
            return found ? Mathf.Clamp(gap - best, -3f, 3f) : 0f;
        }

        // ---- Balance: the motor never lifts the nose over the car, and a jump either stays level or becomes a whole flip that ends on the wheels (sums: CarBalance).
        /// <summary>Flips allowed. Off while an event changes how the car flies.</summary>
        public bool Tricks = true;
        /// <summary>Test bot only: drive without any of this, to compare.</summary>
        public static bool BalanceOff;
        /// <summary>The flip the car is in: +1 back, -1 front, 0 none.</summary>
        public int Trick { get; private set; }
        private float _plainUntil; private float _drive01 = 1f, _slope, _turned, _landIn, _landSlope; private bool _inAir = true; private int _look;
        private static readonly ContactPoint2D[] Touching = new ContactPoint2D[8];
        private static readonly RaycastHit2D[] Ahead = new RaycastHit2D[8];

        private void Balance()
        {
            _drive01 = 1f; if (BalanceOff) return;
            int down = 0, all = 0; float slope = 0f;
            for (int i = 0; i < _wheels.Length; i++)
            {
                if (_wheels[i] == null) continue;
                all++;
                int n = _wheels[i].GetContacts(_groundFilter, Touching); if (n == 0) continue;
                var up = Vector2.zero; for (int c = 0; c < n; c++) up += Touching[c].normal.y < 0f ? -Touching[c].normal : Touching[c].normal;
                down++; slope += Mathf.Atan2(-up.x, up.y) * Mathf.Rad2Deg;
            }
            if (Held || !MotorOn) { _inAir = false; Trick = 0; return; }
            if (down > 0 || Body.IsTouching(_groundFilter))
            {
                _inAir = false; Trick = 0;
                if (down == 0) return;
                _slope = slope / down;
                if (down == all) return;
                float lift = Mathf.DeltaAngle(_slope, Body.rotation);
                if (lift <= CarBalance.LiftFree || lift > 120f) return;                    // nose down, level, or already on its back
                _drive01 = CarBalance.Drive01(lift);
                float calm = Mathf.Max(0f, Body.angularVelocity) * 6f, push = Mathf.Min(CarBalance.NoseDown, (lift - CarBalance.LiftFree) * 30f + calm);
                Turn(-push * Time.fixedDeltaTime);
                return;
            }
            float g = -Physics2D.gravity.y * Body.gravityScale;
            if (!_inAir)
            {
                _inAir = true; _turned = 0f; _look = 0;
                float drop = Body.position.y - RoadGround.SurfaceY; var v = Body.linearVelocity;
                Trick = Tricks && Time.time > _plainUntil && Scale == 1f && v.x > 2f ? CarBalance.TrickFor(Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg, CarBalance.AirTime(v.y, drop, g), drop) : 0;
                if (Trick != 0) { LookForLanding(g); if (_landIn < CarBalance.FlipMinAir) Trick = 0; }
            }
            if (g <= 0.01f) { Trick = 0; return; }                                          // upside-down or no gravity: nothing to land on
            if (_look-- <= 0) { LookForLanding(g); _look = 2; } else _landIn -= Time.fixedDeltaTime;
            if (Trick != 0)
            {
                _turned += Trick * Body.angularVelocity * Time.fixedDeltaTime;
                float spin = CarBalance.Spin(Mathf.Max(0f, _turned), _landIn, out bool giveUp);
                if (giveUp || _turned > 335f) Trick = 0;
                else { Turn(Mathf.MoveTowards(Body.angularVelocity, Trick * spin, CarBalance.SpinUp * Time.fixedDeltaTime) - Body.angularVelocity); return; }
            }
            // Level flight: the nose follows the road it will land on.
            float off = Mathf.DeltaAngle(Body.rotation, Mathf.Clamp(_landSlope, -CarBalance.LevelAngle, CarBalance.LevelAngle));
            float want = Mathf.Clamp(off * 5f, -CarBalance.LevelSpin * (Mathf.Abs(off) > 60f ? 2f : 1f), CarBalance.LevelSpin * (Mathf.Abs(off) > 60f ? 2f : 1f));
            Turn(Mathf.MoveTowards(Body.angularVelocity, want, 1200f * Time.fixedDeltaTime) - Body.angularVelocity);
        }

        /// <summary>Changes the spin of the whole rig (degrees per second): the wheels get the matching push, so the suspension does not have to drag them round.</summary>
        private void Turn(float change)
        {
            Body.angularVelocity += change; float rad = change * Mathf.Deg2Rad; Vector2 centre = Body.worldCenterOfMass;
            for (int i = 0; i < _wheels.Length; i++)
                if (_wheels[i] != null) { var arm = _wheels[i].position - centre; _wheels[i].linearVelocity += new Vector2(-arm.y, arm.x) * rad; }
        }

        /// <summary>Follows the flight path to the first road on it: seconds left and how steep that road is. No road = the fall to the ground.</summary>
        private void LookForLanding(float g)
        {
            Vector2 p = Body.position, v = Body.linearVelocity; float reach = -_anchors[0].y + _baseRadii[0] * Scale;
            _landIn = CarBalance.AirTime(v.y, p.y - reach - RoadGround.SurfaceY, g); _landSlope = 0f;
            p.y -= reach; const float step = 0.12f; float t = 0f;
            for (int i = 0; i < 14; i++)
            {
                var next = p + v * step + Vector2.down * (0.5f * g * step * step); v.y -= g * step;
                int n = Physics2D.Linecast(p, next, _groundFilter, Ahead);
                for (int h = 0; h < n; h++)
                {
                    var rb = Ahead[h].rigidbody; if (rb != null && rb.transform.IsChildOf(transform)) continue;
                    if (Ahead[h].normal.y < 0.3f || v.y > 0f && Ahead[h].fraction <= 0f) continue;
                    _landIn = t + step * Ahead[h].fraction; _landSlope = Mathf.Atan2(-Ahead[h].normal.x, Ahead[h].normal.y) * Mathf.Rad2Deg; return;
                }
                p = next; t += step;
            }
        }

        public bool IsUpsideDown => Body.transform.up.y < -0.2f;

        static Vector2 N(float nx, float ny, float w, float h) =>
            new Vector2((nx - 0.5f) * w, (ny - 0.5f) * h);

        static void FitWidth(SpriteRenderer sr, float width, float height)
        {
            Vector2 b = sr.sprite.bounds.size;
            sr.transform.localScale = new Vector3(width / b.x, height / b.y, 1f);
        }
    }
}
