using System;
using UnityEngine;

namespace RoadBuilderGame
{
    public enum EaterState { Dormant, Warn, Track, Surge, Snap, Recover, Pushback, Escape, Retreat, Done }
    public enum EaterBand { Calm, Edge, Danger, Snap }
    public enum EaterEvent { WarnStart, ChaseStart, SurgeTelegraph, SurgeStart, SurgeEnd, SnapStart, SnapCancel, Bite, PushbackEnd, Escaped, TimedOut, Gone, ChewStart, NearMiss, BandChanged,
        /// <summary>The jaws shut at the end of a lunge and caught only road.</summary>
        Chomp,
        /// <summary>A lunge that would have hit was avoided (jump, boost or speed).</summary>
        Dodged,
        /// <summary>Something was thrown into its mouth (the hot pepper).</summary>
        Fed }

    /// <summary>
    /// The Road-Eater as a point behind the car (hazards.md section 2). It hunts in a rhythm: STALK close behind with a gap that breathes, CROUCH (the tell), LUNGE, CHOMP,
    /// then CHOKE on the road it bit and fall back. Every lunge that catches only road tires it; a worn-out Eater gives up. The first lunges fall short on purpose, so the player
    /// learns the move before one can hurt. A slow car is simply caught.
    /// Pure C#, scaled time and distance in, events out. No scene access and no allocation in <see cref="Tick"/>.
    /// <see cref="EatFront"/> is where road may be deleted: the mouth, never closer than <c>protectedZone</c> behind the car (FR-10).
    /// </summary>
    public sealed class RoadEaterModel
    {
        private readonly MonsterDefinitionSO _d;
        private Pcg32 _rng;
        private float _chewLeft, _chewCooldown, _surgeIn, _surgeTelegraphLeft, _surgeLeft, _snapLeft, _snapAirborne, _freezeLeft, _exitLeft, _recoverLeft;
        private float _escapeHold, _belowResetFor, _lowGapAgo = -1f, _nearCooldown, _graceLeft, _clock;
        private float _lungeFrom, _lungeReach, _lungeCarV;
        private int _jumps;

        public EaterState State { get; private set; }
        public EaterBand Band { get; private set; }
        /// <summary>Distance of the mouth along the road, m.</summary>
        public float S { get; private set; }
        public float Gap { get; private set; }
        public float Speed { get; private set; }
        /// <summary>How worn out it is, 0..1 (1 = it gives up). Being left far behind counts too.</summary>
        public float EscapeProgress01 => Mathf.Clamp01(Mathf.Max(_d.lungesToTire > 0 ? Tired / (float)_d.lungesToTire : 0f, _d.escapeHoldSeconds > 0f ? _escapeHold / _d.escapeHoldSeconds : 0f));
        public int Tired { get; private set; }
        public int Lunges { get; private set; }
        public bool Telegraphing => _surgeTelegraphLeft > 0f;
        /// <summary>0..1 through the crouch, 0 when not crouching.</summary>
        public float Crouch01 => _surgeTelegraphLeft > 0f ? 1f - _surgeTelegraphLeft / _d.surgeTelegraph : 0f;
        public float Lunge01 => State == EaterState.Surge ? 1f - Mathf.Clamp01(_surgeLeft / _d.surgeDuration) : 0f;
        public float Recover01 => State == EaterState.Recover ? 1f - Mathf.Clamp01(_recoverLeft / _d.recoverSeconds) : 0f;
        /// <summary>The coming (or running) lunge reaches the car unless the player reacts.</summary>
        public bool RealLunge { get; private set; }
        /// <summary>Where it runs while stalking. The scene lowers it on narrow screens so the head stays in view.</summary>
        public float StalkGap;
        /// <summary>The player has an answer to a real lunge right now (boost, coins for one, or ink for a ramp). False = lunges fall short.</summary>
        public bool CanCounter = true;
        public float SnapLeft => _snapLeft;
        public float GraceLeft => _graceLeft;
        /// <summary>It is deleting road right now (chase states only; escape and retreat stop it).</summary>
        public bool Eating => State == EaterState.Track || State == EaterState.Surge || State == EaterState.Snap || State == EaterState.Recover;
        public bool Alive => State != EaterState.Dormant && State != EaterState.Done;
        public bool Chasing => Eating || State == EaterState.Pushback;
        /// <summary>Highest distance road may be deleted up to: the mouth, never closer than protectedZone to the car. It never moves back.</summary>
        public float EatFront { get; private set; }
        /// <summary>Surface numbers under the Eater (section C): speed multiplier, a stun in seconds (0 = none) and eat-speed multiplier. Set by the controller before each tick.</summary>
        public float SurfaceSlowMul = 1f, SurfaceEatMul = 1f, StunLeft, StunCooldown;
        /// <summary>The Eater touches a stunning spot: it stops for <paramref name="stunSeconds"/>, then cannot be stunned again for 4 s (no stun-lock).</summary>
        public void ApplySurface(float slowMul, float eatMul, float stunSeconds)
        {
            SurfaceSlowMul = slowMul <= 0f ? 1f : slowMul; SurfaceEatMul = eatMul <= 0f ? 1f : eatMul;
            if (stunSeconds > 0f && StunLeft <= 0f && StunCooldown <= 0f) { StunLeft = stunSeconds; StunCooldown = stunSeconds + 4f; }
        }
        /// <summary>Cheat spawn: own timeout in metres of Eater-relative distance (0 = the data's timeoutDistance). Cleared by Reset.</summary>
        public float TimeoutOverrideS;
        public MonsterDefinitionSO Data => _d;

        public event Action<EaterEvent> Raised;

        public RoadEaterModel(MonsterDefinitionSO data) { _d = data; StalkGap = data.targetGap; }

        public void Reset(uint seed)
        {
            SurfaceSlowMul = SurfaceEatMul = 1f; StunLeft = StunCooldown = 0f; TimeoutOverrideS = 0f; StalkGap = _d.targetGap; CanCounter = true;
            State = EaterState.Dormant; Band = EaterBand.Calm; S = Gap = Speed = EatFront = 0f; Tired = Lunges = 0; RealLunge = false;
            _chewLeft = _chewCooldown = _surgeTelegraphLeft = _surgeLeft = _snapLeft = _snapAirborne = _freezeLeft = _exitLeft = _recoverLeft = _clock = 0f;
            _escapeHold = _belowResetFor = _nearCooldown = _graceLeft = 0f; _lowGapAgo = -1f; _jumps = 0;
            _rng = new Pcg32(seed == 0u ? 1u : seed);
        }

        public void BeginWarn() { if (State != EaterState.Dormant) return; State = EaterState.Warn; Raised?.Invoke(EaterEvent.WarnStart); }

        /// <summary>The chase begins <c>startGap</c> behind the car, or at the oldest drawn road if there is less (never closer than the stalk gap).</summary>
        public void StartChase(float carS, float roadBehindM)
        {
            if (State != EaterState.Dormant && State != EaterState.Warn) return;
            float gap = Mathf.Clamp(roadBehindM, _d.targetGap, _d.startGap);
            S = carS - gap; Gap = gap; Speed = 0f; EatFront = Mathf.Min(S, carS - _d.protectedZone);
            State = EaterState.Track; Band = BandOf(gap);
            _surgeIn = NextSurge(); _jumps = 0; _chewCooldown = 0f; _escapeHold = 0f; Tired = Lunges = 0;
            Raised?.Invoke(EaterEvent.ChaseStart);
        }

        /// <summary>The car lost a heart or used a shield (any source) while chasing: it is thrown back, swallows for a moment, then hunts again.</summary>
        public void OnLifeLost(float carS)
        {
            if (!Chasing) return;
            State = EaterState.Pushback; S = Mathf.Min(S, carS - _d.pushbackGap); Gap = carS - S; Speed = 0f;
            _freezeLeft = _d.pushbackFreeze; _graceLeft = _d.pushbackFreeze + _d.pushbackGrace;
            _snapLeft = _surgeTelegraphLeft = _surgeLeft = _recoverLeft = 0f; _lowGapAgo = -1f; RealLunge = false;
        }

        /// <summary>The bite edge reached a road gap of <paramref name="lengthM"/> that the car already crossed: it stumbles for a while. Bounded: cooldown and a per-chase cap.</summary>
        public bool OnGapReached(float lengthM)
        {
            if (!Eating || _chewCooldown > 0f || _jumps >= _d.jumpMaxPerChase) return false;
            if (lengthM < _d.jumpMinGapLength || lengthM > _d.jumpMaxGapLength) return false;
            _jumps++; _chewLeft = _d.jumpDelaySeconds; _chewCooldown = _d.jumpCooldown;
            Raised?.Invoke(EaterEvent.ChewStart);
            return true;
        }

        /// <summary>No lunge starts for this long: the special attack is on, the player gets one threat at a time.</summary>
        public void HoldLunge(float seconds) { if (_surgeIn < seconds) _surgeIn = seconds; }

        /// <summary>The player threw something hot into its mouth: it chokes at once and is worn out by <paramref name="tire"/> lunges.</summary>
        public bool Feed(int tire)
        {
            if (!Eating) return false;
            Tired += Mathf.Max(0, tire); Raised?.Invoke(EaterEvent.Fed);
            if (CheckTired()) return true;
            StartRecover(); return true;
        }

        public void Retreat(bool timeout)
        {
            if (!Chasing) return;
            State = EaterState.Retreat; _exitLeft = _d.exitSeconds; _snapLeft = _surgeLeft = _surgeTelegraphLeft = _recoverLeft = 0f;
            Raised?.Invoke(timeout ? EaterEvent.TimedOut : EaterEvent.Escaped);
        }

        public static EaterBand BandOf(MonsterDefinitionSO d, float gap)
        {
            return gap > d.bandCalm ? EaterBand.Calm : gap > d.bandEdge ? EaterBand.Edge : gap > d.bandDanger ? EaterBand.Danger : EaterBand.Snap;
        }
        private EaterBand BandOf(float gap) { return BandOf(_d, gap); }
        private float NextSurge() { return _d.surgeIntervalMin + (_d.surgeIntervalMax - _d.surgeIntervalMin) * _rng.NextFloat01(); }

        /// <summary>Scaled time only (pause means not calling it). Zero allocation.</summary>
        public void Tick(float dt, float carS, float carSpeed, bool airborne, bool boosting)
        {
            if (State == EaterState.Dormant || State == EaterState.Done || dt <= 0f) return;
            _clock += dt;
            if (_graceLeft > 0f) _graceLeft -= dt;
            if (_chewCooldown > 0f) _chewCooldown -= dt;
            if (_nearCooldown > 0f) _nearCooldown -= dt;
            if (State == EaterState.Warn) return;

            float vRef = Mathf.Max(carSpeed, _d.vFloor);

            if (State == EaterState.Pushback)
            {
                _freezeLeft -= dt; Gap = carS - S;
                if (_freezeLeft <= 0f) { State = EaterState.Track; _surgeIn = NextSurge(); Raised?.Invoke(EaterEvent.PushbackEnd); }
                return;
            }
            if (State == EaterState.Escape || State == EaterState.Retreat)
            {
                Speed = Mathf.MoveTowards(Speed, 0.25f * vRef, _d.decelMax * dt);
                S = Mathf.Min(S + Speed * dt, carS - _d.protectedZone); Gap = carS - S;
                _exitLeft -= dt;
                if (_exitLeft <= 0f) { State = EaterState.Done; Raised?.Invoke(EaterEvent.Gone); }
                return;
            }

            Gap = carS - S;
            if (carS >= (TimeoutOverrideS > 0f ? TimeoutOverrideS : _d.timeoutDistance)) { Retreat(true); return; }
            if (StunCooldown > 0f) StunCooldown -= dt;

            switch (State)
            {
                case EaterState.Snap: TickSnap(dt, carS, airborne); break;
                case EaterState.Surge: TickLunge(dt, carS, airborne); break;
                default: TickRun(dt, carS, carSpeed, vRef); break;
            }
            if (!Eating) return;                                       // bitten, escaped or retreating since
            EatFront = Mathf.Max(EatFront, Mathf.Min(S, carS - _d.protectedZone));
            UpdateBand(); NearMissTrack(dt);
        }

        // ------------------------------------------------------------------ stalk, crouch, choke
        private void TickRun(float dt, float carS, float carSpeed, float vRef)
        {
            bool slowCar = carSpeed < _d.slowCarSpeed;
            if (State == EaterState.Recover)
            {
                _recoverLeft -= dt;
                if (_recoverLeft <= 0f) { State = EaterState.Track; _surgeIn = NextSurge(); }
            }
            else if (_surgeTelegraphLeft > 0f)
            {
                _surgeTelegraphLeft -= dt;
                if (_surgeTelegraphLeft <= 0f) { StartLunge(carSpeed); return; }
            }
            else if (Gap < _d.snapGap && _graceLeft <= 0f)             // a stopped or crawling car
            {
                State = EaterState.Snap; _snapLeft = _d.snapSeconds; _snapAirborne = 0f; Raised?.Invoke(EaterEvent.SnapStart); return;
            }
            else if (!slowCar)
            {
                _surgeIn -= dt;
                if (_surgeIn <= 0f && _graceLeft <= 0f && _chewLeft <= 0f && StunLeft <= 0f)
                {
                    if (Gap <= _d.surgeMaxGap)
                    {
                        _lungeReach = _d.Reach(Lunges); if (!CanCounter) _lungeReach = Mathf.Max(_lungeReach, _d.fairReach);
                        RealLunge = _lungeReach < _d.biteReach;
                        _surgeTelegraphLeft = _d.surgeTelegraph; Raised?.Invoke(EaterEvent.SurgeTelegraph);
                    }
                    else _surgeIn = 0.5f;                              // out of reach: it has to catch up first
                }
            }

            // speed: match the car, correct towards the wanted gap; the wanted gap itself breathes
            float vt;
            if (State == EaterState.Recover) vt = vRef * _d.recoverSpeedRatio;
            else
            {
                float want = StalkGap + _d.swayAmp * Mathf.Sin(6.2832f * _d.swayHz * _clock);
                if (_surgeTelegraphLeft > 0f) want = StalkGap + _d.crouchBack;
                else if (slowCar) want = 0f;                            // hesitation is punished
                vt = vRef + Mathf.Clamp((Gap - want) * _d.stalkGain, -_d.fallMax, _d.closeMax);
                if (slowCar) vt = Mathf.Min(vt, _d.vFloor + Mathf.Max(0f, Gap - StalkGap) * 0.4f);
            }
            if (_chewLeft > 0f) { vt *= _d.jumpSlowRatio; _chewLeft -= dt; }
            vt *= SurfaceSlowMul * SurfaceEatMul;
            if (StunLeft > 0f) { StunLeft -= dt; vt = 0f; }
            Speed = Mathf.Max(0f, Speed < vt ? Mathf.Min(vt, Speed + _d.accelMax * dt) : Mathf.Max(vt, Speed - _d.decelMax * dt));
            S = Mathf.Max(S, Mathf.Min(S + Speed * dt, carS - 0.5f)); Gap = carS - S;      // never past the car

            if (Gap >= _d.escapeGap) { _escapeHold += dt; _belowResetFor = 0f; }
            else if (Gap < _d.escapeResetGap) { _belowResetFor += dt; if (_belowResetFor >= _d.escapeResetSeconds) _escapeHold = 0f; }
            else _belowResetFor = 0f;
            if (_escapeHold >= _d.escapeHoldSeconds) GiveUp();
        }

        // ------------------------------------------------------------------ the lunge
        private void StartLunge(float carSpeed)
        {
            _surgeTelegraphLeft = 0f; State = EaterState.Surge; _surgeLeft = _d.surgeDuration; _lungeFrom = Gap; _lungeCarV = Mathf.Max(0f, carSpeed); Lunges++;
            Raised?.Invoke(EaterEvent.SurgeStart);
        }

        /// <summary>A committed leap: it was aimed with the car's speed at take-off, so boosting away during the crouch or the leap makes it fall short, and braking does not make a short one hit.</summary>
        private void TickLunge(float dt, float carS, bool airborne)
        {
            float step = Mathf.Min(dt, _surgeLeft), k0 = Lunge01; _surgeLeft -= dt; float k1 = Lunge01;
            float dash = Mathf.Max(0f, _lungeFrom - _lungeReach) * (k1 * k1 - k0 * k0);          // accelerating leap
            float s = S + _lungeCarV * step + dash;
            S = Mathf.Max(S, Mathf.Min(s, carS - _lungeReach)); Gap = carS - S; Speed = _lungeCarV + dash / Mathf.Max(1e-4f, dt);
            if (_surgeLeft > 0f) return;

            bool real = RealLunge; RealLunge = false;
            if (real && Gap <= _d.biteReach && !airborne && _graceLeft <= 0f) { Bite(); return; }
            Tired += 1 + (real ? _d.dodgeTireBonus : 0);
            Raised?.Invoke(EaterEvent.Chomp);
            if (real) { _nearCooldown = _d.nearMissCooldownS; _lowGapAgo = -1f; Raised?.Invoke(EaterEvent.Dodged); }      // one reward per dodge, not a near miss on top
            Raised?.Invoke(EaterEvent.SurgeEnd);
            if (!CheckTired()) StartRecover();
        }

        private void StartRecover() { State = EaterState.Recover; Speed = Mathf.Min(Speed, Mathf.Max(_lungeCarV, _d.vFloor) * 0.5f);      // the jaws dig into the road: the leap's speed is gone
            _recoverLeft = _d.recoverSeconds; _surgeTelegraphLeft = _surgeLeft = _snapLeft = 0f; RealLunge = false; }

        private bool CheckTired()
        {
            if (_d.lungesToTire <= 0 || Tired < _d.lungesToTire) return false;
            GiveUp(); return true;
        }

        private void GiveUp() { State = EaterState.Escape; _exitLeft = _d.exitSeconds; _surgeTelegraphLeft = _surgeLeft = _snapLeft = _recoverLeft = 0f; RealLunge = false; Raised?.Invoke(EaterEvent.Escaped); }

        // ------------------------------------------------------------------ the snap: a slow car is in its mouth
        private void TickSnap(float dt, float carS, bool airborne)
        {
            if (Gap >= _d.snapCancelGap) { State = EaterState.Track; _snapLeft = 0f; Raised?.Invoke(EaterEvent.SnapCancel); return; }
            if (airborne && _snapAirborne < _d.snapAirborneMaxS) { _snapAirborne += dt; return; }      // the timer waits while the car is in the air, at most 1.5 s
            _snapLeft -= dt;
            if (_snapLeft <= 0f) Bite();
        }

        private void Bite()
        {
            _snapLeft = 0f; State = EaterState.Pushback; _freezeLeft = _d.pushbackFreeze; _graceLeft = _freezeLeft + _d.pushbackGrace; Speed = 0f;
            Raised?.Invoke(EaterEvent.Bite);                 // the scene costs a heart (or a shield); OnLifeLost then throws the Eater back
        }

        private void UpdateBand()
        {
            var b = BandOf(Gap);
            if (b != Band) { Band = b; Raised?.Invoke(EaterEvent.BandChanged); }
        }

        /// <summary>The mouth was almost on the car and it got away within a few seconds, once per 10 s (hazards.md section 6).</summary>
        private void NearMissTrack(float dt)
        {
            if (_lowGapAgo >= 0f) { _lowGapAgo += dt; if (_lowGapAgo > _d.nearMissWindowS) _lowGapAgo = -1f; }
            if (Gap < _d.nearMissLowGap) _lowGapAgo = 0f;
            else if (_lowGapAgo >= 0f && Gap > _d.nearMissRecoverGap)
            {
                _lowGapAgo = -1f;
                if (_nearCooldown <= 0f) { _nearCooldown = _d.nearMissCooldownS; Raised?.Invoke(EaterEvent.NearMiss); }
            }
        }
    }
}
