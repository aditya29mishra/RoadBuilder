using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>The cut-out driver shared by every vehicle. All pieces come from one sheet at one scale.</summary>
    [CreateAssetMenu(menuName = "Road Builder/Driver Art", fileName = "DriverArt")]
    public class DriverArt : ScriptableObject
    {
        [Tooltip("from = neck, to = top of the helmet.")] public DriverPart head = new DriverPart();
        [Tooltip("Other faces: same size and same neck position as the normal head.")] public Sprite headScared, headHappy;
        [Tooltip("from = hips, to = neck.")] public DriverPart torso = new DriverPart();
        [Tooltip("Shoulder joint, as a fraction of the torso sprite.")] public Vector2 shoulder = new Vector2(0.5f, 0.8f);
        [Tooltip("from = shoulder, to = elbow.")] public DriverPart upperArm = new DriverPart();
        [Tooltip("from = elbow, to = middle of the fist.")] public DriverPart forearm = new DriverPart();
        [Tooltip("from = hip, to = knee.")] public DriverPart thigh = new DriverPart();
        [Tooltip("from = knee, to = sole of the boot.")] public DriverPart shin = new DriverPart();

        public bool IsComplete => head.sprite != null && torso.sprite != null && upperArm.sprite != null && forearm.sprite != null;
        public bool HasLeg => thigh.sprite != null && shin.sprite != null;
    }
}
