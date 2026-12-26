using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// The sums behind a car that keeps its nose down on the road and turns whole flips in the air. Angles in degrees; plus = nose up = a back flip (cars face right).
    /// </summary>
    public static class CarBalance
    {
        // On the road: how far the nose may stand above the road under the driven wheel before the motor gives way, and where it gives nothing any more.
        public const float LiftFree = 8f, LiftStop = 30f;
        /// <summary>Strongest push that brings the nose back down (degrees per second, per second).</summary>
        public const float NoseDown = 900f;

        // In the air
        public const float BackFlipSlope = 24f, FrontFlipSlope = 8f, FrontFlipDrop = 3.2f, FlipMinAir = 0.85f;
        public const float SpinMin = 240f, SpinMax = 560f, SpinUp = 3600f, LevelSpin = 200f, LevelAngle = 30f;

        /// <summary>Share of the motor's strength for a nose that stands this far above the road.</summary>
        public static float Drive01(float lift) { return 1f - Mathf.InverseLerp(LiftFree, LiftStop, lift); }

        /// <summary>Seconds until something thrown up at <paramref name="up"/> m/s has fallen <paramref name="drop"/> metres below its start.</summary>
        public static float AirTime(float up, float drop, float gravity)
        {
            if (gravity <= 0.01f) return 0f;
            return (up + Mathf.Sqrt(Mathf.Max(0f, up * up + 2f * gravity * drop))) / gravity;
        }

        /// <summary>What a take-off becomes: +1 back flip (a steep ramp), -1 front flip (off a high edge), 0 a plain jump.</summary>
        public static int TrickFor(float slope, float airTime, float drop)
        {
            if (airTime < FlipMinAir) return 0;
            if (slope >= BackFlipSlope) return 1;
            return slope <= FrontFlipSlope && drop >= FrontFlipDrop ? -1 : 0;
        }

        /// <summary>
        /// Spin that ends a flip on the wheels. <paramref name="turned"/> is how far the car has turned in the flip's direction (0 to 360), <paramref name="landIn"/> the seconds left.
        /// A flip that cannot be finished in time turns back while it is less than half way; past half way it always goes on.
        /// </summary>
        public static float Spin(float turned, float landIn, out bool giveUp)
        {
            float left = 360f - turned, need = left / Mathf.Max(0.05f, landIn - 0.08f);
            giveUp = need > SpinMax && turned < 150f;
            return Mathf.Clamp(need, SpinMin, SpinMax);
        }
    }
}
