using System;
using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace CoreEscape
{
    public static partial class ProjectGenerator
    {
        private const string Scenes = "Assets/Scenes/";
        private const string Prefabs = "Assets/Prefabs/";
        private const string Materials = "Assets/Materials/";
        private const string Animations = "Assets/Animations/";
        private const string Audio = "Assets/Audio/";
        private const int ActorLayer = 8;

        private static Material wall, floor, dark, metal, trim, crystal, danger, green, lightStrip, particle;
        private static Mesh crystalMesh;

        [MenuItem("Tools/CORE ESCAPE/Generate Project")]
        public static void Generate()
        {
            if (!Application.isBatchMode &&
                (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() ||
                 !EditorUtility.DisplayDialog("CORE ESCAPE",
                    "Пересоздать стандартные сцены и префабы CORE ESCAPE? Изменения в этих ресурсах будут заменены.",
                    "Пересоздать", "Отмена")))
                return;

            foreach (string folder in new[] { Scenes, Prefabs, Materials, Animations, Audio, "Assets/Models" })
                Directory.CreateDirectory(folder);

            AssetDatabase.Refresh();
            MakeMaterials();
            MakeAudio();
            MakePrefabs();
            MakeMenu();
            MakeGameplay();
            MakeResults();
            MakeNetwork();
            MakeXr();
            ConfigurePlayer();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(Scenes + "MainMenu.unity");
            Debug.Log("CORE ESCAPE: generated five scenes and project assets.");
        }

        private static void ConfigurePlayer()
        {
            PlayerSettings.productName = "CORE ESCAPE";
            PlayerSettings.companyName = "Core Escape";
            PlayerSettings.runInBackground = true;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            EditorBuildSettings.scenes = Array.ConvertAll(
                new[] { "MainMenu", "Gameplay", "Results", "NetworkDemo", "XRDemo" },
                name => new EditorBuildSettingsScene(Scenes + name + ".unity", true));
        }

        private static void MakeMaterials()
        {
            wall = Paint("Wall", "#363B42");
            floor = Paint("Floor", "#626970");
            dark = Paint("Equipment", "#23282E");
            metal = Paint("Metal", "#73828D", 0.48f);
            trim = Paint("SafetyStripe", "#BD8F48");
            crystal = Paint("Crystal", "#39B9CF", 0.3f, 0.55f);
            danger = Paint("Danger", "#C94C42", 0.2f, 0.45f);
            green = Paint("Active", "#71B687", 0.2f, 0.55f);
            lightStrip = Paint("LightStrip", "#ADD9E2", 0f, 0.75f);
            particle = Asset(new Material(Shader.Find("Legacy Shaders/Particles/Additive")), Materials + "CollectParticles.mat");

            var mesh = new Mesh { name = "Crystal Facets" };
            const int sides = 6;
            var vertices = new Vector3[sides * 6];
            var indices = new int[vertices.Length];
            for (int i = 0; i < sides; i++)
            {
                float a = i * 2f * Mathf.PI / sides;
                float b = (i + 1) * 2f * Mathf.PI / sides;
                Vector3 first = new Vector3(Mathf.Cos(a), 0.04f, Mathf.Sin(a)) * 0.34f;
                Vector3 second = new Vector3(Mathf.Cos(b), 0.04f, Mathf.Sin(b)) * 0.34f;
                int j = i * 6;
                vertices[j] = Vector3.up * 0.57f;
                vertices[j + 1] = second;
                vertices[j + 2] = first;
                vertices[j + 3] = Vector3.down * 0.45f;
                vertices[j + 4] = first;
                vertices[j + 5] = second;
            }
            for (int i = 0; i < indices.Length; i++)
                indices[i] = i;
            mesh.vertices = vertices;
            mesh.triangles = indices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            crystalMesh = Asset(mesh, "Assets/Models/CrystalFacets.asset");
        }

        private static Material Paint(string name, string hex, float smoothness = 0.15f, float glow = 0f)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            var material = new Material(Shader.Find("Standard")) { color = color, name = name };
            material.SetFloat("_Glossiness", smoothness);
            if (glow > 0f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * glow);
            }
            return Asset(material, Materials + name + ".mat");
        }

        private static T Asset<T>(T value, string path) where T : Object
        {
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(value, path);
                return value;
            }
            EditorUtility.CopySerialized(value, existing);
            Object.DestroyImmediate(value);
            EditorUtility.SetDirty(existing);
            return existing;
        }

        private static void MakeAudio()
        {
            Tone("Collect", 0.32f, 620, 1050, 0.37f);
            Tone("Hurt", 0.32f, 185, 90, 0.45f);
            Tone("Door", 0.9f, 168, 74, 0.5f);
            Tone("Robot", 1f, 84, 84, 0.15f, true);
            Tone("Activation", 0.48f, 440, 900, 0.32f);
            AssetDatabase.Refresh();
        }

        private static void Tone(string name, float seconds, float start, float end, float volume, bool loop = false)
        {
            const int sampleRate = 22050;
            int count = Mathf.RoundToInt(seconds * sampleRate);
            using var writer = new BinaryWriter(File.Create(Audio + name + ".wav"));
            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + count * 2);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(sampleRate);
            writer.Write(sampleRate * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            writer.Write(count * 2);
            double phase = 0;
            for (int i = 0; i < count; i++)
            {
                float progress = (float)i / count;
                float envelope = loop ? 0.73f + 0.27f * Mathf.Cos(progress * 4f * Mathf.PI) :
                    Mathf.Min(1f, progress * 35f) * Mathf.Pow(1f - progress, 1.65f);
                double waveform = Math.Sin(phase) * 0.78 + Math.Sin(phase * 2) * 0.22;
                writer.Write((short)(short.MaxValue * volume * envelope * waveform));
                phase += Mathf.Lerp(start, end, progress) * (2 * Math.PI / sampleRate);
            }
        }

        private static AudioClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>(Audio + name + ".wav");

        private static void MakePrefabs()
        {
            NewScene();
            GameObject player = Node("Player");
            player.layer = ActorLayer;
            var body = player.AddComponent<Rigidbody>();
            body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            var capsule = player.AddComponent<CapsuleCollider>();
            capsule.center = Vector3.up * 0.9f;
            capsule.height = 1.8f;
            capsule.radius = 0.34f;
            Camera eyes = CameraAt(player.transform, new Vector3(0, 1.61f, 0), Quaternion.identity);
            var health = player.AddComponent<Health>();
            Set(health, "feedback", Source(player, null));
            Set(health, "hurtSound", Clip("Hurt"));
            Set(player.AddComponent<PlayerController>(), "eyes", eyes.transform);
            SavePrefab(player);

            GameObject effect = Node("CollectEffect");
            var particles = effect.AddComponent<ParticleSystem>();
            var main = particles.main;
            main.duration = 0.35f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.63f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.065f, 0.15f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.3f, 3.2f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.12f, 0.65f, 0.85f), new Color(0.63f, 0.95f, 1f));
            main.gravityModifier = 0.22f;
            main.loop = false;
            main.stopAction = ParticleSystemStopAction.Destroy;
            var emission = particles.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 27) });
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.14f;
            effect.GetComponent<ParticleSystemRenderer>().sharedMaterial = particle;
            SavePrefab(effect);

            GameObject pickup = Gem("Crystal");
            pickup.AddComponent<SphereCollider>().isTrigger = true;
            var pickupLogic = pickup.AddComponent<Crystal>();
            Set(pickupLogic, "collectEffect", LoadPrefab("CollectEffect").GetComponent<ParticleSystem>());
            Set(pickupLogic, "collectSound", Clip("Collect"));
            SavePrefab(pickup);

            var enemy = Robot("Enemy", danger);
            enemy.layer = ActorLayer;
            var robotCollider = enemy.AddComponent<CapsuleCollider>();
            robotCollider.center = Vector3.up * 0.55f;
            robotCollider.height = 1.1f;
            robotCollider.radius = 0.37f;
            var agent = enemy.AddComponent<NavMeshAgent>();
            agent.height = 1.15f;
            agent.radius = 0.37f;
            agent.stoppingDistance = 1.08f;
            agent.acceleration = 12f;
            agent.angularSpeed = 360f;
            agent.enabled = false;
            var brain = enemy.AddComponent<EnemyAI>();
            Float(brain, "speed", 3f);
            Integer(brain, "sightObstacles", 1);
            var motor = Source(enemy, Clip("Robot"), true, true);
            motor.volume = 0.55f;
            motor.maxDistance = 9f;
            SavePrefab(enemy);

            var gate = Node("Door");
            var slab = Block("Slab", gate.transform, new Vector3(0, 1.65f, 0), new Vector3(3.2f, 3.3f, 0.32f), metal);
            Block("Latch", slab.transform, new Vector3(0, 0, -0.78f), new Vector3(0.56f, 0.1f, 0.18f), dark, false);
            var status = Block("Indicator", gate.transform, new Vector3(1.98f, 2.12f, -0.27f), new Vector3(0.2f, 0.32f, 0.15f), danger, false);
            var animator = gate.AddComponent<Animator>();
            animator.runtimeAnimatorController = MakeDoorAnimation();
            var gateLogic = gate.AddComponent<DoorController>();
            Set(gateLogic, "animator", animator);
            Set(gateLogic, "indicator", status.GetComponent<Renderer>());
            Set(gateLogic, "activeMaterial", green);
            Set(gateLogic, "source", Source(gate, Clip("Door"), true));
            SavePrefab(gate);

            SavePrefab(Block("Wall", null, Vector3.zero, Vector3.one, wall));
            SavePrefab(Robot("RemotePlayer", crystal));
            MakeXrPrefab();
        }

        private static AnimatorController MakeDoorAnimation()
        {
            var closed = MakeDoorClip("DoorClosed", 1.65f, 1.65f);
            var open = MakeDoorClip("DoorOpen", 1.65f, 5.2f);
            string path = Animations + "Door.controller";
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (controller != null)
                return controller;
            controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter("Open", AnimatorControllerParameterType.Bool);
            var graph = controller.layers[0].stateMachine;
            var idle = graph.AddState("Closed", new Vector3(260, 100, 0));
            idle.motion = closed;
            graph.defaultState = idle;
            var opened = graph.AddState("Opening", new Vector3(470, 100, 0));
            opened.motion = open;
            var transition = idle.AddTransition(opened);
            transition.hasExitTime = false;
            transition.duration = 0f;
            transition.AddCondition(AnimatorConditionMode.If, 0, "Open");
            return controller;
        }

        private static AnimationClip MakeDoorClip(string name, float from, float to)
        {
            var clip = new AnimationClip { name = name, frameRate = 60 };
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("Slab", typeof(Transform), "m_LocalPosition.y"),
                AnimationCurve.EaseInOut(0f, from, 1.17f, to));
            return Asset(clip, Animations + name + ".anim");
        }

        private static void MakeGameplay()
        {
            NewScene();
            Lighting();
            GameObject lab = Node("Laboratory");
            var root = lab.transform;
            Block("Floor", root, new Vector3(0, -0.16f, 0), new Vector3(25, 0.32f, 25), floor);
            Wall(root, 0, -12.5f, 25, 0.3f, "SouthWall");
            Wall(root, -12.5f, 0, 0.3f, 25, "WestWall");
            Wall(root, 12.5f, 0, 0.3f, 25, "EastWall");
            Wall(root, -7.065f, 12.5f, 10.87f, 0.3f, "NorthWallLeft");
            Wall(root, 7.065f, 12.5f, 10.87f, 0.3f, "NorthWallRight");
            Block("ExitFloor", root, new Vector3(0, -0.16f, 14), new Vector3(3.25f, 0.32f, 3), floor);
            Wall(root, -1.65f, 14, 0.2f, 3.1f, "ExitWallLeft");
            Wall(root, 1.65f, 14, 0.2f, 3.1f, "ExitWallRight");
            Wall(root, 0, 15.55f, 3.4f, 0.2f, "ExitBack");
            Wall(root, -5.7f, -4.4f, 7.6f, 0.45f, "WestDivider");
            Wall(root, 5.9f, 2.0f, 8.2f, 0.45f, "EastDivider");
            Wall(root, -5.7f, 5.2f, 0.45f, 7.1f, "LabPartition");
            Wall(root, 5.2f, -5.85f, 0.45f, 5.3f, "ServicePartition");
            Ceiling(root, 25f, 25f, 3.78f);
            for (int i = 0; i < 5; i++)
            {
                float z = -10 + i * 5;
                Block("OverheadConduit", root, new Vector3(0, 3.63f, z), new Vector3(24.8f, 0.17f, 0.27f), dark, false);
                foreach (float x in new[] { -8f, 0f, 8f })
                    Block("OverheadFixture", root, new Vector3(x, 3.53f, z), new Vector3(2.2f, 0.07f, 0.23f), lightStrip, false);
            }
            Block("NorthSafetyRail", root, new Vector3(7.05f, 0.28f, 12.31f), new Vector3(10.5f, 0.1f, 0.07f), trim, false);
            Block("SouthDividerBase", root, new Vector3(-5.7f, 0.29f, -4.65f), new Vector3(7.58f, 0.22f, 0.055f), dark, false);
            Block("EastDividerBase", root, new Vector3(5.9f, 0.29f, 1.75f), new Vector3(8.18f, 0.22f, 0.055f), dark, false);
            for (int i = 0; i < 5; i++)
            {
                float x = -10 + i * 5;
                Block("FloorSeam", root, new Vector3(x, 0.002f, 0), new Vector3(0.027f, 0.004f, 24.7f), metal, false);
                Block("SouthLamp", root, new Vector3(x, 2.65f, -12.3f), new Vector3(2.6f, 0.07f, 0.1f), lightStrip, false);
                Block("NorthLamp", root, new Vector3(x, 2.65f, 12.3f), new Vector3(2.6f, 0.07f, 0.1f), lightStrip, false);
                for (int stripe = 0; stripe < 3; stripe++)
                    Block("RouteStripe", root, new Vector3(-1.07f + stripe * 1.07f, 0.014f, x),
                        new Vector3(0.52f, 0.018f, 0.12f), trim, false);
            }
            Crate(root, -9.1f, -10.2f);
            Crate(root, 9.5f, -7.4f);
            Crate(root, 9.3f, 7.7f);
            Crate(root, -9.9f, 8f);
            Workbench(root, -10.4f, 2.3f);
            Workbench(root, 9.7f, -2.2f);
            WallSign(root, "ВЫХОД", new Vector3(0, 3.95f, 12.25f), 1.7f, 0.32f);
            WallSign(root, "ЛАБОРАТОРИЯ  01", new Vector3(-7.3f, 2.08f, -4.65f), 2.9f, 0.32f);
            WallSign(root, "СЕКТОР  02", new Vector3(7.5f, 2.08f, 1.75f), 2.1f, 0.32f);

            var surface = lab.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.BuildNavMesh();
            surface.navMeshData = Asset(surface.navMeshData, "Assets/Models/LaboratoryNavMesh.asset");

            var person = Instance("Player", new Vector3(0, 0.02f, -10)).GetComponent<Health>();
            var bot = Instance("Enemy", new Vector3(7.8f, 0.02f, 5.2f)).GetComponent<EnemyAI>();
            var patrol = Node("PatrolPoints").transform;
            SetArray(bot, "patrolPoints", Points(patrol, "Patrol", 0,
                (7.8f, 5.2f), (8.5f, 10), (-2.6f, 9.9f), (-9.3f, 5.8f),
                (-2.6f, 0), (-1.6f, -8.7f), (8.8f, -3.4f), (1.3f, 4.2f)));
            Set(bot, "player", person);
            var door = Instance("Door", new Vector3(0, 0, 12.48f)).GetComponent<DoorController>();
            Block("DoorHeader", root, new Vector3(0, 3.52f, 12.48f), new Vector3(3.86f, 0.33f, 0.68f), dark, false);
            var spawner = Node("CrystalSpawner").AddComponent<CrystalSpawner>();
            var markers = Node("SpawnPoints").transform;
            SetArray(spawner, "spawnPoints", Points(markers, "Spawn", 0.92f,
                (-8.9f, -7.2f), (-2.4f, -8.2f), (6.6f, -10.2f), (8.4f, -4.8f),
                (0.25f, -1.9f), (-8.2f, 0.4f), (-9.2f, 9.7f), (-2.65f, 7),
                (3.15f, 9.3f), (9.5f, 4.4f)));
            Set(spawner, "crystalPrefab", LoadPrefab("Crystal").GetComponent<Crystal>());

            var game = Node("GameManager").AddComponent<GameManager>();
            var exit = Node("ExitZone", null, new Vector3(0, 1, 14.25f));
            var trigger = exit.AddComponent<BoxCollider>();
            trigger.size = new Vector3(3, 2, 1.65f);
            trigger.isTrigger = true;
            Set(exit.AddComponent<ExitZone>(), "game", game);
            Set(game, "spawner", spawner);
            Set(game, "player", person);
            Set(game, "exitDoor", door);
            Set(game, "ui", MakeHud());
            SaveScene("Gameplay");
        }

        private static void Wall(Transform parent, float x, float z, float width, float depth, string name)
        {
            var segment = Instance("Wall", new Vector3(x, 1.85f, z), parent);
            segment.name = name;
            segment.transform.localScale = new Vector3(width, 3.7f, depth);
        }

        private static void Ceiling(Transform parent, float width, float depth, float height)
        {
            var roof = Block("Ceiling", parent, new Vector3(0, height, 0), new Vector3(width, 0.18f, depth), wall, false);
            roof.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        }

        private static void Crate(Transform parent, float x, float z)
        {
            var box = Node("StorageCrate", parent, new Vector3(x, 0, z)).transform;
            Block("Case", box, new Vector3(0, 0.55f, 0), new Vector3(1.22f, 1.1f, 1.15f), dark);
            foreach (float spread in new[] { -0.38f, 0.38f })
                Block("Brace", box, new Vector3(spread, 0.55f, -0.59f), new Vector3(0.1f, 0.96f, 0.045f), metal, false);
            Block("Mark", box, new Vector3(0, 0.81f, -0.595f), new Vector3(0.32f, 0.07f, 0.025f), trim, false);
        }

        private static void Workbench(Transform parent, float x, float z)
        {
            var bench = Node("Instrumentation", parent, new Vector3(x, 0, z)).transform;
            Block("Cabinet", bench, new Vector3(0, 0.65f, 0), new Vector3(1.3f, 1.3f, 0.65f), dark);
            Block("Countertop", bench, new Vector3(0, 1.29f, 0), new Vector3(1.46f, 0.14f, 0.78f), metal);
            Block("Screen", bench, new Vector3(0, 1.6f, 0.22f), new Vector3(0.77f, 0.42f, 0.11f), dark, false);
            Block("ScreenGlow", bench, new Vector3(0, 1.62f, 0.156f), new Vector3(0.63f, 0.27f, 0.021f), crystal, false);
            for (int i = 0; i < 4; i++)
                Block("Vent", bench, new Vector3(0, 0.32f + i * 0.09f, -0.333f), new Vector3(0.57f, 0.03f, 0.02f), metal, false);
        }

        private static Transform[] Points(Transform parent, string name, float height, params (float x, float z)[] positions)
        {
            var result = new Transform[positions.Length];
            for (int i = 0; i < positions.Length; i++)
                result[i] = Node($"{name}{i + 1:00}", parent, new Vector3(positions[i].x, height, positions[i].z)).transform;
            return result;
        }

        private static GameObject Gem(string name)
        {
            GameObject gem = Node(name);
            gem.AddComponent<MeshFilter>().sharedMesh = crystalMesh;
            gem.AddComponent<MeshRenderer>().sharedMaterial = crystal;
            return gem;
        }

        private static GameObject Robot(string name, Material visor)
        {
            GameObject robot = Node(name);
            Shape(PrimitiveType.Cylinder, "Base", robot.transform, new Vector3(0, 0.22f, 0), new Vector3(0.88f, 0.17f, 0.87f), dark, false);
            Block("Body", robot.transform, new Vector3(0, 0.56f, 0), new Vector3(0.65f, 0.44f, 0.61f), metal, false);
            Block("Head", robot.transform, new Vector3(0, 0.93f, 0.08f), new Vector3(0.52f, 0.31f, 0.43f), dark, false);
            Block("Visor", robot.transform, new Vector3(0, 0.95f, 0.31f), new Vector3(0.39f, 0.078f, 0.03f), visor, false);
            Block("RearMarker", robot.transform, new Vector3(0, 0.58f, -0.315f), new Vector3(0.2f, 0.09f, 0.03f), visor, false);
            return robot;
        }

        private static void Lighting()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.6f, 0.66f);
            RenderSettings.skybox = null;
            var sun = Node("OverheadLight").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(0.86f, 0.93f, 1f);
            sun.intensity = 0.94f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(53f, -32f, 0f);
        }

        private static Camera CameraAt(Transform parent, Vector3 position, Quaternion rotation)
        {
            GameObject holder = Node("Main Camera", parent, position);
            holder.tag = "MainCamera";
            holder.transform.localRotation = rotation;
            var camera = holder.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.055f, 0.08f, 0.1f);
            camera.fieldOfView = 68;
            camera.nearClipPlane = 0.04f;
            camera.farClipPlane = 100;
            holder.AddComponent<AudioListener>();
            return camera;
        }

        private static AudioSource Source(GameObject gameObject, AudioClip clip, bool spatial = false, bool loop = false)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.playOnAwake = loop;
            source.loop = loop;
            source.spatialBlend = spatial ? 1f : 0f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.maxDistance = 16f;
            source.dopplerLevel = 0.1f;
            return source;
        }

        private static GameObject Node(string name, Transform parent = null, Vector3 position = default)
        {
            var result = new GameObject(name);
            result.transform.SetParent(parent, false);
            result.transform.localPosition = position;
            return result;
        }

        private static GameObject Block(string name, Transform parent, Vector3 position, Vector3 scale,
            Material material, bool solid = true) => Shape(PrimitiveType.Cube, name, parent, position, scale, material, solid);

        private static GameObject Shape(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale,
            Material material, bool solid)
        {
            GameObject result = GameObject.CreatePrimitive(type);
            result.name = name;
            result.transform.SetParent(parent, false);
            result.transform.localPosition = position;
            result.transform.localScale = scale;
            result.GetComponent<Renderer>().sharedMaterial = material;
            if (!solid)
                Object.DestroyImmediate(result.GetComponent<Collider>());
            return result;
        }

        private static void Set(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Float(Object target, string field, float value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Integer(Object target, string field, int value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).intValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetArray(Object target, string field, Object[] values)
        {
            var serialized = new SerializedObject(target);
            var array = serialized.FindProperty(field);
            array.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void NewScene() => EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        private static void SaveScene(string name) => EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), Scenes + name + ".unity");
        private static GameObject LoadPrefab(string name) => AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + name + ".prefab");

        private static void SavePrefab(GameObject root)
        {
            PrefabUtility.SaveAsPrefabAsset(root, Prefabs + root.name + ".prefab");
            Object.DestroyImmediate(root);
        }

        private static GameObject Instance(string name, Vector3 position, Transform parent = null)
        {
            var result = (GameObject)PrefabUtility.InstantiatePrefab(LoadPrefab(name));
            result.transform.SetParent(parent, false);
            result.transform.localPosition = position;
            return result;
        }
    }
}
