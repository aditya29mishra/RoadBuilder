using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// Makes sure a run can never lock up. Two cases: a wheel slipped under the road while the body is above it (the car hangs on it), or the car
    /// has made no progress for a while whatever the reason. Either way the owner puts the car back on the road; it is not the player's fault, so it costs no heart.
    /// </summary>
    public sealed class StuckWatch
    {
        private readonly GameplayTuning _t;
        private float _straddle, _idle, _markX;

        public StuckWatch(GameplayTuning tuning) { _t = tuning; }

        public void Reset(float x) { _straddle = _idle = 0f; _markX = x; }

        /// <summary>True on the frame the car must be put back on the road at its place.</summary>
        /// <param name="straddling">A wheel is under the road line while the body is above it.</param>
        public bool Tick(float dt, float x, bool straddling)
        {
            _straddle = straddling ? _straddle + dt : 0f;
            if (Mathf.Abs(x - _markX) > _t.stuckMetres) { _markX = x; _idle = 0f; } else _idle += dt;
            if (_straddle < _t.straddleSeconds && _idle < _t.stuckSeconds) return false;
            Reset(x); return true;
        }
    }
}
