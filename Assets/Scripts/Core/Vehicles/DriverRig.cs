using UnityEngine;
using UnityEngine.Rendering;

namespace RoadBuilderGame
{
    /// <summary>One cut-out piece of the driver. Joints are fractions of the sprite rect, (0,0) = bottom left, (1,1) = top right.</summary>
    [System.Serializable]
    public class DriverPart
    {
        public Sprite sprite;
        [Tooltip("Joint nearest the hips / shoulder (where the piece turns).")] public Vector2 from = new Vector2(0.5f, 0f);
        [Tooltip("Joint at the far end (neck, elbow, hand, knee, foot).")] public Vector2 to = new Vector2(0.5f, 1f);
    }

    /// <summary>Where the shared driver sits in one vehicle. Points are body-picture pixels from the top-left, like WheelArt.</summary>
    [System.Serializable]
    public class DriverSeat
    {
        [Tooltip("The driver to use. Empty = no separate driver (old art with the driver painted in).")] public DriverArt art;
        [Tooltip("True = drawn behind the body and seen through its window or cockpit. False = drawn in front (bikes, sleds, open carts).")] public bool behindBody = true;
        public Vector2 hip, grip, foot;
        [Tooltip("Hip-to-neck length in body-picture pixels: sets the size of the whole driver.")] public float torsoLength = 90f;
        [Tooltip("Arm size compared with the rest of the driver (longer reach and bigger gloves).")] public float armScale = 1f;
        [Tooltip("Optional glass and seat drawn behind the driver, at the scale of the body picture.")] public Sprite backdrop;
        public Vector2 backdropCenter;
        [Tooltip("Draw the leg (open vehicles).")] public bool showLeg;
        [Tooltip("Foot of the far leg (standing riders, sleds). 0,0 = one leg only.")] public Vector2 farFoot;
    }

    /// <summary>
    /// Secondary motion of the driver: damped springs pushed by what the car does. Plain numbers, no Unity objects, no allocation.
    /// Positive angles lean back (the car faces right). Bob is a fraction of the torso length, positive = up.
    /// </summary>
    public struct DriverMotion
    {
        public float Lean, Head, Bob;
        private float _leanV, _headV, _bobV;

        public const float MaxLean = 16f, MaxHead = 24f, MaxBob = 0.14f;

        /// <param name="ax">Acceleration along the car (m/s^2).</param>
        /// <param name="ay">Acceleration along the car's up axis (m/s^2).</param>
        /// <param name="pitch">Body angle in degrees, positive = nose up.</param>
        public void Step(float dt, float ax, float ay, float pitch)
        {
            dt = Mathf.Min(dt, 1f / 30f);
            if (dt <= 0f) return;
            float p = Mathf.Clamp(pitch, -60f, 60f);
            float lean = Mathf.Clamp(ax * 1.1f - p * 0.22f, -MaxLean, MaxLean);                    // pushed into the seat when speeding up, forward on a climb
            float bob = Mathf.Clamp(-ay * 0.009f, -MaxBob, MaxBob);                                 // floats up in the air, squashes on landing
            Spring(ref Lean, ref _leanV, lean, 110f, 11f, dt);
            Spring(ref Bob, ref _bobV, bob, 190f, 13f, dt);
            float head = Mathf.Clamp(-Lean * 0.45f - p * 0.25f - _leanV * 0.05f + ax * 0.5f, -MaxHead, MaxHead);   // eyes stay on the road and the head lags the body
            Spring(ref Head, ref _headV, head, 80f, 8f, dt);
            Lean = Mathf.Clamp(Lean, -MaxLean * 1.3f, MaxLean * 1.3f); Head = Mathf.Clamp(Head, -MaxHead * 1.3f, MaxHead * 1.3f); Bob = Mathf.Clamp(Bob, -MaxBob * 1.2f, MaxBob * 1.2f);
        }

        private static void Spring(ref float x, ref float v, float target, float k, float c, float dt)
        {
            v += ((target - x) * k - v * c) * dt;
            x += v * dt;
        }
    }

    /// <summary>
    /// The living driver: one set of cut-out parts shared by every vehicle. Visual only: no collider, no rigidbody, no effect on driving.
    /// The torso and head follow DriverMotion; the hands stay on the wheel or handlebar and the foot on the pedal (two-bone reach).
    /// </summary>
    public class DriverRig : MonoBehaviour
    {
        private struct Limb
        {
            public Transform T; public SpriteRenderer Sr; public Vector2 From; public float Rest, Length;      // From and Length in driver units (scale applied)
        }

        public const int BehindOrder = 4, FrontOrder = 7;      // body = 5, wheels = 6

        private Rigidbody2D _body; private RoadCar _car; private DriverArt _art;
        private Limb _torso, _head, _upper, _fore, _upperFar, _foreFar, _thigh, _shin, _thighFar, _shinFar;
        private Vector2 _hip, _grip, _foot, _footFar, _neckVec, _shoulderVec, _farOffset;
        private float _size; private bool _leg, _legFar, _behind;
        private DriverMotion _motion;
        private Vector2 _prevV, _acc; private bool _primed, _grounded = true;
        private float _air, _happy, _faceHold;

        public DriverMotion Motion => _motion;
        /// <summary>Hand position in body space (tests).</summary>
        public Vector2 HandLocal { get; private set; }
        public Vector2 GripLocal => _grip;

        /// <summary>Adds the driver when the vehicle has a seat with art; returns null otherwise.</summary>
        public static DriverRig Attach(RoadCar car, VehicleRig rig)
        {
            var seat = rig.driver;
            if (seat == null || seat.art == null || !seat.art.IsComplete || rig.body == null || car.Body == null) return null;
            var sorting = RuntimeParts.Driver(car.Body.transform);
            sorting.sortingOrder = seat.behindBody ? BehindOrder : FrontOrder;
            var d = sorting.GetComponent<DriverRig>();
            d.Init(car, rig, seat);
            return d;
        }

        private void Init(RoadCar car, VehicleRig rig, DriverSeat seat)
        {
            _car = car; _body = car.Body; _art = seat.art;
            Rect r = rig.body.rect;
            float k = Mathf.Max(1f, rig.width) / r.width;
            Vector2 P(Vector2 px) => new Vector2((px.x - r.width * 0.5f) * k, (r.height * 0.5f - px.y) * k);
            _hip = P(seat.hip); _grip = P(seat.grip); _foot = P(seat.foot); _footFar = P(seat.farFoot);
            _size = seat.torsoLength * k; _behind = seat.behindBody;
            Sprite ts = _art.torso.sprite;
            float torsoArt = Vector2.Distance(Local(ts, _art.torso.from), Local(ts, _art.torso.to));
            float s = _size / Mathf.Max(0.0001f, torsoArt);      // world units per art pixel, the same for every part

            var far = new Color(0.62f, 0.62f, 0.68f, 1f);
            float arm = s * (seat.armScale > 0f ? seat.armScale : 1f);
            if (seat.backdrop != null)
            {
                var bg = SpriteFactory.CreateSprite("Backdrop", transform, seat.backdrop, Color.white, -10);
                float bs = k * seat.backdrop.pixelsPerUnit;
                bg.transform.localPosition = P(seat.backdropCenter); bg.transform.localScale = new Vector3(bs, bs, 1f);
            }
            _upperFar = Make("UpperArmFar", _art.upperArm, arm, 0, far);
            _foreFar = Make("ForearmFar", _art.forearm, arm, 1, far);
            _legFar = seat.showLeg && _art.HasLeg && seat.farFoot != Vector2.zero;
            if (_legFar) { _shinFar = Make("ShinFar", _art.shin, s, -2, far); _thighFar = Make("ThighFar", _art.thigh, s, -1, far); }
            _torso = Make("Torso", _art.torso, s, 2, Color.white);
            _leg = seat.showLeg && _art.HasLeg;
            if (_leg) { _shin = Make("Shin", _art.shin, s, 3, Color.white); _thigh = Make("Thigh", _art.thigh, s, 4, Color.white); }
            _head = Make("Head", _art.head, s, 5, Color.white);
            _upper = Make("UpperArm", _art.upperArm, arm, 6, Color.white);
            _fore = Make("Forearm", _art.forearm, arm, 7, Color.white);

            _neckVec = (Local(ts, _art.torso.to) - Local(ts, _art.torso.from)) * s;
            _shoulderVec = (Local(ts, _art.shoulder) - Local(ts, _art.torso.from)) * s;
            _farOffset = new Vector2(_size * 0.12f, _size * 0.02f);
            Pose();
        }

        // Sprite-rect fraction to pixels measured from the sprite pivot.
        private static Vector2 Local(Sprite sp, Vector2 n) => new Vector2(n.x * sp.rect.width, n.y * sp.rect.height) - sp.pivot;

        private Limb Make(string n, DriverPart part, float s, int order, Color tint)
        {
            var sr = SpriteFactory.CreateSprite(n, transform, part.sprite, tint, order);
            float scale = s * part.sprite.pixelsPerUnit;
            sr.transform.localScale = new Vector3(scale, scale, 1f);
            Vector2 a = Local(part.sprite, part.from) * s, v = Local(part.sprite, part.to) * s - a;
            return new Limb { T = sr.transform, Sr = sr, From = a, Rest = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg, Length = v.magnitude };
        }

        private void FixedUpdate()
        {
            if (_body == null) return;
            Vector2 v = _body.linearVelocity;
            if (!_primed) { _prevV = v; _primed = true; }
            Vector2 a = (v - _prevV) / Time.fixedDeltaTime; _prevV = v;
            Transform t = _body.transform;
            var local = new Vector2(Mathf.Clamp(Vector2.Dot(a, t.right), -25f, 25f), Mathf.Clamp(Vector2.Dot(a, t.up), -25f, 60f));
            _acc = Vector2.Lerp(_acc, local, 0.35f);
            _grounded = _car == null || _car.IsGrounded;
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (_body == null || dt <= 0f) return;
            float pitch = Mathf.DeltaAngle(0f, _body.rotation);
            _motion.Step(dt, _acc.x, _acc.y, pitch);
            if (_gesture != Gesture.None && (_gestureT += dt) >= _gestureS) _gesture = Gesture.None;
            Face(dt, pitch);
            Pose();
        }

        // ---- Gestures: short poses on top of the driving motion. Only the arms, the head and a little bob move; the parts and faces are the ones the driver already has.
        private enum Gesture { None, Wave, Cheer, Dizzy }
        private Gesture _gesture; private float _gestureT, _gestureS;

        /// <summary>One hand off the wheel, waving, with a happy face.</summary>
        public void Wave(float seconds) { Play(Gesture.Wave, seconds); }
        /// <summary>Both arms up, bouncing in the seat.</summary>
        public void Cheer(float seconds) { Play(Gesture.Cheer, seconds); }
        /// <summary>The head rolls around with a startled face; the hands stay on the wheel.</summary>
        public void Dizzy(float seconds) { Play(Gesture.Dizzy, seconds); }

        private void Play(Gesture g, float seconds) { _gesture = seconds > 0f ? g : Gesture.None; _gestureT = 0f; _gestureS = seconds; _faceHold = 0f; }

        /// <summary>How much of a gesture shows at time t of its length: eases in, holds, eases out (0..1).</summary>
        public static float GestureWeight(float t, float seconds)
        {
            const float fadeIn = 0.18f, fadeOut = 0.3f;
            return Mathf.SmoothStep(0f, 1f, Mathf.Min(Mathf.Clamp01(t / fadeIn), Mathf.Clamp01((seconds - t) / fadeOut)));
        }

        /// <summary>Where a raised hand goes. Behind a window it stays beside the face so it can be seen; in an open vehicle it goes above the head.</summary>
        private Vector2 RaisedHand(Vector2 shoulder, float reach, float swing)
        {
            float deg = (_behind ? 48f : 72f) + swing;
            return shoulder + Rot(new Vector2(reach * (_behind ? 0.8f : 0.92f), 0f), deg);
        }

        private void Face(float dt, float pitch)
        {
            _air = _grounded ? 0f : _air + dt;
            _happy = _acc.x > 5f ? 0.9f : _happy - dt;
            _faceHold -= dt;
            if (_faceHold > 0f) return;                                             // no flicker between faces
            bool glad = _gesture == Gesture.Wave || _gesture == Gesture.Cheer;
            bool scared = !glad && (_gesture == Gesture.Dizzy || _air > 0.6f || Mathf.Abs(pitch) > 65f);
            Sprite want = scared && _art.headScared != null ? _art.headScared : (glad || _happy > 0f) && _art.headHappy != null ? _art.headHappy : _art.head.sprite;
            if (_head.Sr.sprite != want) { _head.Sr.sprite = want; _faceHold = 0.35f; }
        }

        /// <summary>Shows a given motion at once (tests and editor previews).</summary>
        public void Preview(DriverMotion m) { _motion = m; Pose(); }

        private void Pose()
        {
            float speed01 = _body != null ? Mathf.Clamp01(_body.linearVelocity.magnitude / 12f) : 0f;
            float shake = Mathf.Sin(Time.time * 41f) * 0.006f * speed01;             // engine and road buzz
            Vector2 hip = _hip + new Vector2(0f, (_motion.Bob + shake) * _size);
            float w = _gesture != Gesture.None ? GestureWeight(_gestureT, _gestureS) : 0f, head = _motion.Head;
            if (_gesture == Gesture.Cheer) hip.y += Mathf.Abs(Mathf.Sin(_gestureT * 9f)) * 0.05f * _size * w;
            else if (_gesture == Gesture.Dizzy) head += Mathf.Sin(_gestureT * 5f) * 13f * w;
            float lean = _motion.Lean, reach = (_upper.Length + _fore.Length) * 0.995f;
            Vector2 shoulder = hip + Rot(_shoulderVec, lean);
            for (int i = 0; i < 20 && (shoulder - _grip).sqrMagnitude > reach * reach; i++) { lean -= 1.5f; shoulder = hip + Rot(_shoulderVec, lean); }      // the hands never leave the wheel: the arms hold the body back
            Turn(_torso, hip, lean);
            Vector2 neck = hip + Rot(_neckVec, lean);
            Turn(_head, neck, head);
            Vector2 hand = _grip, farHand = _grip + _farOffset;
            if (w > 0f && _gesture != Gesture.Dizzy)
            {
                float swing = Mathf.Sin(_gestureT * 13f) * 16f;
                hand = Vector2.Lerp(hand, RaisedHand(shoulder, reach, swing), w);
                if (_gesture == Gesture.Cheer) farHand = Vector2.Lerp(farHand, RaisedHand(shoulder + _farOffset, reach, -swing), w);
            }
            HandLocal = Reach(_upper, _fore, shoulder, hand, -1f);
            Reach(_upperFar, _foreFar, shoulder + _farOffset, farHand, -1f);
            if (_leg) Reach(_thigh, _shin, hip, _foot, 1f);
            if (_legFar) Reach(_thighFar, _shinFar, hip, _footFar, 1f);
        }

        /// <summary>Bends two pieces so the second one ends on the target. bend -1 = elbow down, +1 = knee up. Returns the end point reached.</summary>
        private static Vector2 Reach(in Limb a, in Limb b, Vector2 start, Vector2 target, float bend)
        {
            Vector2 mid = Solve(start, target, a.Length, b.Length, bend, out Vector2 end);
            Aim(a, start, mid - start); Aim(b, mid, end - mid);
            return end;
        }

        /// <summary>Two-bone reach: the middle joint. A target out of range is approached in a straight line.</summary>
        public static Vector2 Solve(Vector2 start, Vector2 target, float l1, float l2, float bend, out Vector2 end)
        {
            Vector2 d = target - start; float raw = d.magnitude;
            Vector2 dir = raw > 0.0001f ? d / raw : Vector2.right;
            float dist = Mathf.Clamp(raw, Mathf.Abs(l1 - l2) + 0.0001f, l1 + l2 - 0.0001f);
            float x = (l1 * l1 - l2 * l2 + dist * dist) / (2f * dist);
            float y = Mathf.Sqrt(Mathf.Max(0f, l1 * l1 - x * x));
            end = start + dir * dist;
            return start + dir * x + new Vector2(-dir.y, dir.x) * (y * bend);
        }

        private static void Aim(in Limb l, Vector2 at, Vector2 dir) => Turn(l, at, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - l.Rest);

        private static void Turn(in Limb l, Vector2 at, float deg)
        {
            Vector2 p = at - Rot(l.From, deg);
            l.T.SetLocalPositionAndRotation(new Vector3(p.x, p.y, 0f), Quaternion.Euler(0f, 0f, deg));
        }

        private static Vector2 Rot(Vector2 v, float deg)
        {
            float r = deg * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
            return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
        }
    }
}
