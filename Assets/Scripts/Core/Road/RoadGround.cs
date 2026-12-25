using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>One pillar on a world's pillar texture (pixels from the top left): cap, a shaft that repeats, foot.</summary>
    [System.Serializable]
    public struct PillarArt
    {
        public float x, y, w, h;
        [Tooltip("Rows from the pillar's top to where the repeating shaft starts, and to where the foot starts.")]
        public float cap, foot;
    }

    /// <summary>
    /// The ground the road is built on, as the road art needs it: where it is, what it looks like, and the pillars that stand on it. The world owns all of this; the road owns only its lane and deck. Looks only; it has no collider and changes no rule.
    /// One instance belongs to the RoadBuilder and is shared by its chunks and pillars.
    /// </summary>
    public sealed class RoadGround
    {
        /// <summary>World height of the ground line in every painted world. The start road (y = 0) lies just in front of it.</summary>
        public const float LineY = 0.35f;
        /// <summary>Roads and pillars touch the ground a little in front of that line (lower on the screen).</summary>
        public const float ContactY = LineY - 0.42f;
        private const float LeaveHeight = 0.30f;      // metres the deck rises clear of the ground until no ground covers its foot any more

        public bool Active { get; private set; }
        public Material Verge { get; private set; }
        public Color Light { get; private set; } = Color.white;
        private Material _mat, _pillarMat;

        /// <summary>World size of one pillar texel.</summary>
        public const float PillarTexel = 1f / 128f;
        public bool HasPillars { get; private set; }
        public Texture2D Pillars { get; private set; }
        public Material PillarMaterial => _pillarMat;
        public PillarArt Slim { get; private set; }
        public PillarArt Tower { get; private set; }

        /// <summary>Uses the ground of a world, or none (null, or a world without one).</summary>
        public void Set(BackgroundSkin skin)
        {
            Active = skin != null && skin.ground != null && skin.verge != null; HasPillars = Active && skin.pillars != null;
            if (!Active) return;
            Light = skin.light;
            if (_mat == null) { var b = Resources.Load<Material>("RoadBuilder/RoadTextured"); if (b == null) { Active = false; return; } _mat = new Material(b); }
            _mat.mainTexture = skin.verge; Verge = _mat;
            if (!HasPillars) return;
            if (_pillarMat == null) _pillarMat = new Material(_mat);
            _pillarMat.mainTexture = skin.pillars; Pillars = skin.pillars; Slim = skin.slim; Tower = skin.tower;
        }

        /// <summary>How much of the deck shows under a lane whose lower edge is at this world height: nothing on the ground, all of it in the air, in between it stands in the ground.</summary>
        public float VisibleDeck(float laneBottom, float deck) { return Active ? Mathf.Clamp(laneBottom - ContactY, 0f, deck) : deck; }

        /// <summary>1 = the ground covers the road's foot, 0 = the road is clear of the ground.</summary>
        public float Cover(float laneBottom, float deck)
        {
            if (!Active) return 0f;
            float t = Mathf.Clamp01((laneBottom - deck - ContactY) / LeaveHeight);
            return 1f - t * t * (3f - 2f * t);
        }
    }
}
