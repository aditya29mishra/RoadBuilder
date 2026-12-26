using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

namespace RoadBuilderGame.Editor
{
    /// <summary>
    /// Builds what gameplay code needs to exist before Play: the gameplay prefabs, the data assets that name them (pickups, sounds, runtime parts),
    /// the opening of the endless ladder, and the grouped objects of the Main scene. Safe to run again; hand-made changes to the data assets are kept unless noted.
    /// </summary>
    public static class GameplaySetupBuilder
    {
        private const string Prefabs = "Assets/Prefabs/Gameplay", Data = "Assets/Resources/Gameplay", Sfx = "Assets/Resources/RoadBuilder/Audio/Sfx/";

        [MenuItem("Road Builder/Setup/Build Gameplay Prefabs and Data")]
        public static void BuildAssets()
        {
            foreach (var d in new[] { Prefabs, "Assets/Resources/Audio" }) if (!AssetDatabase.IsValidFolder(d)) AssetDatabase.CreateFolder(Path.GetDirectoryName(d), Path.GetFileName(d));
            BuildParts(); BuildPickups(); BuildSounds(); BuildOpening();
            AssetDatabase.SaveAssets();
            Debug.Log("[Setup] gameplay prefabs and data built");
        }

        // ------------------------------------------------------------ prefabs
        private static T SavePrefab<T>(string name, System.Func<GameObject, T> fill) where T : Component
        {
            var go = new GameObject(name);
            try { fill(go); return PrefabUtility.SaveAsPrefabAsset(go, Prefabs + "/" + name + ".prefab").GetComponent<T>(); }
            finally { Object.DestroyImmediate(go); }
        }

        private static void Set(Object target, params (string field, Object value)[] values)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in values)
            {
                var p = so.FindProperty(field);
                if (p == null) { Debug.LogError("[Setup] " + target.GetType().Name + " has no field " + field); continue; }
                p.objectReferenceValue = value;
                if (value != null && p.objectReferenceValue == null) Debug.LogError("[Setup] wrong type for " + target.GetType().Name + "." + field);
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T Asset<T>(string path) where T : ScriptableObject
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a == null) { a = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(a, path); }
            EditorUtility.SetDirty(a); return a;
        }

        private static void BuildParts()
        {
            var parts = Asset<RuntimeParts>(Data + "/RuntimeParts.asset");
            Set(parts,
                ("group", SavePrefab("Group", g => g.transform)),
                ("sprite", SavePrefab("SpritePart", g => g.AddComponent<SpriteRenderer>())),
                ("mesh", SavePrefab("MeshPart", g => { g.AddComponent<MeshFilter>(); return g.AddComponent<MeshRenderer>(); })),
                ("roadPiece", SavePrefab("RoadPiece", g =>
                {
                    var c = g.AddComponent<RoadChunk>(); if (g.GetComponent<RoadRenderer>() == null) g.AddComponent<RoadRenderer>();
                    for (int i = g.GetComponents<EdgeCollider2D>().Length; i < 8; i++) g.AddComponent<EdgeCollider2D>().enabled = false;     // tail and spare blocks
                    return c;
                })),
                ("car", SavePrefab("Car", g => g.AddComponent<RoadCar>())),
                ("carBody", SavePrefab("CarBody", g =>
                {
                    var rb = g.AddComponent<Rigidbody2D>(); g.AddComponent<PolygonCollider2D>(); g.AddComponent<CarImpactSensor>();
                    return rb;
                })),
                ("carWheel", SavePrefab("CarWheel", g => { var rb = g.AddComponent<Rigidbody2D>(); g.AddComponent<CircleCollider2D>(); g.AddComponent<CarImpactSensor>(); return rb; })),
                ("carRoof", SavePrefab("CarRoofSensor", g => { g.AddComponent<CircleCollider2D>().isTrigger = true; return g.AddComponent<CarRoofSensor>(); })),
                ("driver", SavePrefab("Driver", g => { var s = g.AddComponent<SortingGroup>(); g.AddComponent<DriverRig>(); return s; })),
                ("stageProp", SavePrefab("StageProp", g =>
                {
                    var rb = g.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Kinematic; rb.simulated = false;
                    g.AddComponent<SpriteRenderer>(); g.AddComponent<BoxCollider2D>().enabled = false; return rb;
                })));
        }

        private static SpriteRenderer Child(Transform parent, string name, Sprite sprite, int order)
        {
            var found = parent.Find(name); var go = found != null ? found.gameObject : new GameObject(name);
            go.transform.SetParent(parent, false);
            if (!go.TryGetComponent<SpriteRenderer>(out var sr)) sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite; sr.sortingOrder = order; return sr;
        }

        private static void BuildPickups()
        {
            var pickup = SavePrefab("Pickup", g =>
            {
                var sr = g.AddComponent<SpriteRenderer>(); sr.sortingOrder = 15;
                var touch = g.AddComponent<CircleCollider2D>(); touch.isTrigger = true; touch.radius = 0.5f;
                var c = g.AddComponent<Collectible>();
                Set(c, ("_sr", sr), ("_touch", touch), ("_glow", Child(g.transform, "Glow", PaintedArtBuilder.Spr("Fx/glow"), 14)));
                return c;
            });
            var set = Asset<PickupSetSO>(Data + "/PickupSet.asset"); set.prefab = pickup;
            Color gold = new Color(1f, 0.85f, 0.3f, 0.28f), red = new Color(1f, 0.4f, 0.45f, 0.45f), blue = new Color(0.4f, 0.75f, 1f, 0.5f), green = new Color(0.5f, 1f, 0.6f, 0.5f), violet = new Color(0.8f, 0.6f, 1f, 0.5f), none = new Color(1f, 1f, 1f, 0f);
            PickupSetSO.Entry E(Collectible.Type t, string key, float size, Color glow) => new PickupSetSO.Entry { type = t, spriteKey = key, worldSize = size, glow = glow };
            set.entries = new[] {
                E(Collectible.Type.Coin, "Coin", 0.8f, gold), E(Collectible.Type.Heart, "Heart", 1.05f, red), E(Collectible.Type.Ink, "InkCanister", 1.2f, blue), E(Collectible.Type.Gem, "Pickup_Gem", 1.1f, violet),
                E(Collectible.Type.Shield, "Pickup_Shield", 1.25f, blue), E(Collectible.Type.Magnet, "Pickup_Magnet", 1.25f, red), E(Collectible.Type.Double, "Pickup_Double", 1.25f, gold),
                E(Collectible.Type.SlowMo, "Pickup_SlowMo", 1.25f, green), E(Collectible.Type.Ghost, "Pickup_Ghost", 1.25f, violet), E(Collectible.Type.Ring, "Pickup_Ring", 2f, none), E(Collectible.Type.CoinGate, "Pickup_Ring", 2.6f, none) };
        }

        // ------------------------------------------------------------ sounds
        private static void BuildSounds()
        {
            var bank = Asset<SoundBankSO>("Assets/Resources/Audio/SoundBank.asset");
            AudioClip Clip(string n) => AssetDatabase.LoadAssetAtPath<AudioClip>(Sfx + n + ".wav");
            bank.engineIdle = Clip("engine_idle"); bank.engineDrive = Clip("engine_drive");
            var known = new HashSet<string>(); foreach (var e in bank.entries) known.Add(e.key);
            var list = new List<SoundBankSO.Entry>(bank.entries);              // existing rows (levels, swapped clips) are kept
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { Sfx.TrimEnd('/') }))
            {
                string key = Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(guid));
                if (key.StartsWith("engine") || !known.Add(key)) continue;
                var e = new SoundBankSO.Entry { key = key, clips = new[] { Clip(key) }, important = Important.Contains(key) };
                if (Varied.TryGetValue(key, out var v)) { e.pitchJitter = v.jitter; e.minInterval = v.gap; }
                list.Add(e);
            }
            list.Sort((a, b) => string.CompareOrdinal(a.key, b.key)); bank.entries = list.ToArray();
        }

        // Pitch spread and shortest repeat of the sounds that are heard most.
        private static readonly Dictionary<string, (float jitter, float gap)> Varied = new Dictionary<string, (float, float)> {
            { "coin", (0f, 0.035f) }, { "draw", (0f, 0f) }, { "land", (0.08f, 0.12f) }, { "crash", (0.05f, 0.15f) }, { "click", (0.03f, 0.03f) }, { "whoosh", (0.08f, 0.1f) },
            { "nearmiss", (0.05f, 0.15f) }, { "boing", (0.07f, 0.12f) }, { "eater_bite", (0.12f, 0.08f) }, { "eater_growl", (0.08f, 0.5f) }, { "eater_roar", (0.05f, 0.6f) },
            { "robot_throw", (0.06f, 0.1f) }, { "thud", (0.08f, 0.1f) }, { "explosion", (0.06f, 0.12f) }, { "fireball", (0.07f, 0.2f) }, { "meteor_warn", (0f, 0.4f) } };

        /// <summary>Played at the important level: coins and rewards, hits on the player, and warnings.</summary>
        public static readonly HashSet<string> Important = new HashSet<string> { "coin", "gem", "claim", "count", "chest", "flip", "ring", "x2", "upgrade", "newbest", "secret", "heart", "shield", "crash", "gameover", "lowink", "meteor_warn", "nearmiss", "eater_roar", "robot_charge" };

        // ------------------------------------------------------------ first kilometre
        private static StageEventDefinition Event(string id)
        {
            foreach (var p in new[] { "Assets/Resources/Stage/EVT-", "Assets/Resources/Stage/Events/EVT-" }) { var e = AssetDatabase.LoadAssetAtPath<StageEventDefinition>(p + id + ".asset"); if (e != null) return e; }
            Debug.LogError("[Setup] no event " + id); return null;
        }

        private static void BuildOpening()
        {
            var L = AssetDatabase.LoadAssetAtPath<StageLadderDefinition>("Assets/Resources/Stage/EndlessLadder.asset");
            L.openingRows = new[] {
                new StageLadderDefinition.OpeningRow { fixedEvent = Event("RINGS"), startM = 90f, lengthM = 180f, jitterM = 0f },
                new StageLadderDefinition.OpeningRow { startM = 390f, lengthM = 170f, jitterM = 20f },
                new StageLadderDefinition.OpeningRow { startM = 700f, lengthM = 180f, jitterM = 20f } };
            L.openingPool = System.Array.ConvertAll(new[] { "GRAVSHIFT", "ICE", "MUD", "GIANT", "TUNNEL", "VACUUM", "STICKY", "TINY", "STARS", "METEOR" }, Event);
            foreach (var id in new[] { "GIANT", "TUNNEL" }) { var e = Event(id); e.suitableWorlds = new[] { "all" }; EditorUtility.SetDirty(e); }     // both work anywhere, so every world has openers
            var tuning = GameplayTuning.Load(); L.paceStartSpeedMps = tuning.startSpeed; L.paceGainMpsPerM = tuning.speedGainPerMetre;
            EditorUtility.SetDirty(L);
        }

        // ------------------------------------------------------------ scene
        [MenuItem("Road Builder/Setup/Set Up Main Scene")]
        public static void SetupScene()
        {
            var game = Object.FindFirstObjectByType<RoadGameManager>();
            if (game == null) { Debug.LogError("[Setup] open the Main scene first"); return; }
            var road = Object.FindFirstObjectByType<RoadBuilder>(); var background = Object.FindFirstObjectByType<BackgroundDirector>();
            var sound = Object.FindFirstObjectByType<SoundManager>(); var particles = Object.FindFirstObjectByType<ParticleManager>();
            var events = Object.FindFirstObjectByType<EventSystem>(); var old = events.GetComponent<StandaloneInputModule>(); if (old != null) Object.DestroyImmediate(old);

            Transform systems = Root("--- Systems ---"), world = Root("--- World ---"), view = Root("--- View ---"), ui = Root("--- UI ---");
            Under(systems, game.transform, sound.transform, particles.transform); Under(world, background.transform, road.transform);
            Under(view, Camera.main.transform, GameObject.Find("Global Light 2D").transform);
            var uiRoot = GameObject.Find("UIRoot"); Under(ui, uiRoot.transform, events.transform);
            var pickups = Node(world, "Pickups");
            view.SetSiblingIndex(0); systems.SetSiblingIndex(1); world.SetSiblingIndex(2); ui.SetSiblingIndex(3);

            if (!road.TryGetComponent<RoadPillars>(out var pillars)) pillars = road.gameObject.AddComponent<RoadPillars>();
            Set(road, ("_pillars", pillars));

            var tip = Node(road.transform, "RoadTip"); if (!tip.TryGetComponent<RoadTipMarker>(out var marker)) marker = tip.gameObject.AddComponent<RoadTipMarker>();
            Set(marker, ("road", road), ("halo", Child(tip, "Halo", PaintedArtBuilder.Spr("Fx/glow"), 18)), ("dot", Child(tip, "Dot", PaintedArtBuilder.Spr("Fx/dot"), 19)), ("reachBar", Child(tip, "ReachBar", PaintedArtBuilder.Spr("Fx/bar"), 18)),
                ("lessonBrush", Child(tip, "LessonBrush", AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ClearSky/UI_Sky_Brush.png"), 31)), ("lessonLine", Child(tip, "LessonLine", PaintedArtBuilder.Spr("Fx/bar"), 30)));

            var particle = SavePrefab("Particle", g => { var sr = g.AddComponent<SpriteRenderer>(); sr.sortingOrder = 20; var p = g.AddComponent<SimpleParticle>(); Set(p, ("_sr", sr)); return p; });
            Set(particles, ("particlePrefab", particle), ("puffSprite", PaintedArtBuilder.Spr("Fx/puff")));

            var sfx = Node(sound.transform, "Effects"); var voices = new AudioSource[12]; for (int i = 0; i < voices.Length; i++) voices[i] = Source(sfx, "Voice " + (i + 1), false);
            var so = new SerializedObject(sound); var arr = so.FindProperty("voices"); arr.arraySize = voices.Length; for (int i = 0; i < voices.Length; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = voices[i]; so.ApplyModifiedPropertiesWithoutUndo();
            Transform engine = Node(sound.transform, "Engine"), music = Node(sound.transform, "Music");
            Set(sound, ("bank", AssetDatabase.LoadAssetAtPath<SoundBankSO>("Assets/Resources/Audio/SoundBank.asset")), ("engineIdle", Source(engine, "Idle loop", true)), ("engineDrive", Source(engine, "Drive loop", true)),
                ("_drawSource", Source(sound.transform, "Drawing", false)), ("_voSource", Source(sound.transform, "Announcer", false)), ("_musicA", Source(music, "Music A", true)), ("_musicB", Source(music, "Music B", true)));

            Set(game, ("_cam", Camera.main), ("_road", road), ("_background", background), ("_soundManager", sound), ("_particleManager", particles), ("_pickupRoot", pickups), ("_tipMarker", marker));
            EditorSceneManager.MarkSceneDirty(game.gameObject.scene); EditorSceneManager.SaveScene(game.gameObject.scene);
            Debug.Log("[Setup] Main scene wired and grouped");
        }

        private static Transform Root(string name) { var g = GameObject.Find("/" + name); return (g != null ? g : new GameObject(name)).transform; }
        private static void Under(Transform parent, params Transform[] kids) { foreach (var k in kids) if (k.parent != parent) k.SetParent(parent, true); }
        private static Transform Node(Transform parent, string name) { var t = parent.Find(name); if (t == null) { t = new GameObject(name).transform; t.SetParent(parent, false); } return t; }
        private static AudioSource Source(Transform parent, string name, bool loop)
        {
            var t = Node(parent, name); if (!t.TryGetComponent<AudioSource>(out var s)) s = t.gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false; s.loop = loop; s.spatialBlend = 0f; s.dopplerLevel = 0f; return s;
        }
    }
}
