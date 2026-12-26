using UnityEngine;
using UnityEngine.Rendering;

namespace RoadBuilderGame
{
    /// <summary>
    /// The prefabs every object born during play is made from (asset: Resources/Gameplay/RuntimeParts, built by Road Builder/Setup/Build Gameplay Prefabs).
    /// Code never assembles a GameObject from components: it asks for a part here, so its layout can be opened and changed in the Editor.
    /// </summary>
    [CreateAssetMenu(menuName = "Road Builder/Runtime Parts", fileName = "RuntimeParts")]
    public class RuntimeParts : ScriptableObject
    {
        [Header("Plain parts")]
        [SerializeField] private Transform group;
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private MeshRenderer mesh;
        [Header("Road")]
        [SerializeField] private RoadChunk roadPiece;
        [Header("Car")]
        [SerializeField] private RoadCar car;
        [SerializeField] private Rigidbody2D carBody, carWheel;
        [SerializeField] private CarRoofSensor carRoof;
        [SerializeField] private SortingGroup driver;
        [Header("Stage events")]
        [SerializeField] private Rigidbody2D stageProp;

        private static RuntimeParts _loaded;
        private static RuntimeParts Parts { get { if (_loaded == null) _loaded = Resources.Load<RuntimeParts>("Gameplay/RuntimeParts"); return _loaded; } }

        public static Transform Group(string name, Transform parent = null) => Make(Parts.group, name, parent);
        public static SpriteRenderer Sprite(string name, Transform parent = null) => Make(Parts.sprite, name, parent);
        public static MeshRenderer Mesh(string name, Transform parent = null) => Make(Parts.mesh, name, parent);
        public static RoadChunk RoadPiece(string name, Transform parent) => Make(Parts.roadPiece, name, parent);
        public static RoadCar Car(string name) => Make(Parts.car, name, null);
        public static Rigidbody2D CarBody(Transform parent, Vector2 position) => Make(Parts.carBody, "Body", parent, position);
        public static Rigidbody2D CarWheel(string name, Transform parent, Vector2 position) => Make(Parts.carWheel, name, parent, position);
        public static CarRoofSensor CarRoof(Transform parent) => Make(Parts.carRoof, "RoofSensor", parent);
        public static SortingGroup Driver(Transform parent) => Make(Parts.driver, "Driver", parent);
        public static Rigidbody2D StageProp(string name, Transform parent) => Make(Parts.stageProp, name, parent);
        /// <summary>The material new sprites use (works with the URP 2D renderer and in builds).</summary>
        public static Material SpriteMaterial => Parts.sprite.sharedMaterial;

        private static T Make<T>(T prefab, string name, Transform parent) where T : Component { var c = Instantiate(prefab, parent, false); c.name = name; return c; }
        private static T Make<T>(T prefab, string name, Transform parent, Vector2 position) where T : Component { var c = Instantiate(prefab, position, Quaternion.identity, parent); c.name = name; return c; }
    }
}
