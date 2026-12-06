using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace CoreEscape
{
    public static partial class ProjectGenerator
    {
        public static void ApplyTeacherRequirements()
        {
            UpdateLaboratory();
            UpdateTeacherScenes();
        }

        [MenuItem("Tools/CORE ESCAPE/Update Laboratory Prefabs and NavMesh")]
        public static void UpdateLaboratory()
        {
            ReadMaterials();
            EditPrefab("Player", ConfigurePlayerPrefab);
            EditPrefab("Enemy", enemy =>
            {
                TuneEnemy(enemy.GetComponent<EnemyAI>());
                ConfigureEnemyPresentation(enemy);
            });

            var scene = EditorSceneManager.OpenScene(Scenes + "Gameplay.unity");
            var laboratory = GameObject.Find("Laboratory");
            ConfigureLabPhysics(laboratory, laboratory.GetComponent<NavMeshSurface>());
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static void ReadMaterials()
        {
            wall = AssetDatabase.LoadAssetAtPath<Material>(Materials + "Wall.mat");
            floor = AssetDatabase.LoadAssetAtPath<Material>(Materials + "Floor.mat");
            dark = AssetDatabase.LoadAssetAtPath<Material>(Materials + "Equipment.mat");
            metal = AssetDatabase.LoadAssetAtPath<Material>(Materials + "Metal.mat");
            trim = AssetDatabase.LoadAssetAtPath<Material>(Materials + "SafetyStripe.mat");
            crystal = AssetDatabase.LoadAssetAtPath<Material>(Materials + "Crystal.mat");
            danger = AssetDatabase.LoadAssetAtPath<Material>(Materials + "Danger.mat");
            green = AssetDatabase.LoadAssetAtPath<Material>(Materials + "Active.mat");
            lightStrip = AssetDatabase.LoadAssetAtPath<Material>(Materials + "LightStrip.mat");
        }

        private static void EditPrefab(string name, System.Action<GameObject> configure)
        {
            string path = Prefabs + name + ".prefab";
            using var scope = new PrefabUtility.EditPrefabContentsScope(path);
            configure(scope.prefabContentsRoot);
        }

        private static void ConfigurePlayerPrefab(GameObject player)
        {
            player.layer = ActorLayer;
            if (player.TryGetComponent(out Rigidbody body))
                Object.DestroyImmediate(body);
            if (player.TryGetComponent(out CapsuleCollider oldCapsule))
                Object.DestroyImmediate(oldCapsule);

            if (!player.TryGetComponent(out CharacterController controller))
                controller = player.AddComponent<CharacterController>();
            controller.center = Vector3.up * 0.9f;
            controller.height = 1.8f;
            controller.radius = 0.34f;
            controller.skinWidth = 0.035f;
            controller.minMoveDistance = 0f;
            var firstTransform = player.transform.Find("Camera_FirstPerson");
            if (firstTransform == null)
                firstTransform = player.transform.Find("Main Camera");
            var first = firstTransform != null ? firstTransform.GetComponent<Camera>() :
                CameraAt(player.transform, Vector3.up * 1.61f, Quaternion.identity);
            first.name = "Camera_FirstPerson";
            var thirdTransform = player.transform.Find("Camera_ThirdPerson");
            var third = thirdTransform != null ? thirdTransform.GetComponent<Camera>() :
                CameraAt(player.transform, new Vector3(0, 2.25f, -3.1f), Quaternion.identity);
            third.name = "Camera_ThirdPerson";
            third.gameObject.SetActive(false);
            var model = player.transform.Find("PlayerModel");
            if (model == null)
            {
                model = Node("PlayerModel", player.transform).transform;
                Shape(PrimitiveType.Capsule, "Suit", model, Vector3.up * 0.73f,
                    new Vector3(0.55f, 0.69f, 0.46f), metal, false);
                Shape(PrimitiveType.Sphere, "Helmet", model, Vector3.up * 1.51f,
                    new Vector3(0.46f, 0.39f, 0.44f), dark, false);
                Block("Visor", model, new Vector3(0, 1.53f, 0.205f),
                    new Vector3(0.27f, 0.10f, 0.07f), crystal, false);
                Block("Pack", model, new Vector3(0, 1.02f, -0.22f),
                    new Vector3(0.34f, 0.39f, 0.20f), dark, false);
            }
            model.gameObject.SetActive(false);
            if (!player.TryGetComponent(out PlayerController control))
                control = player.AddComponent<PlayerController>();
            Set(control, "firstPerson", first);
            Set(control, "thirdPerson", third);
            Set(control, "model", model.gameObject);
        }

        private static void ConfigureLabPhysics(GameObject laboratory, NavMeshSurface surface)
        {
            Transform root = laboratory.transform;
            if (root.Find("RunZone") == null)
            {
                const float width = 7f;
                const float length = 6f;
                var zone = Node("RunZone", root, new Vector3(0, 0f, 0.5f));
                var volume = zone.AddComponent<NavMeshModifierVolume>();
                volume.center = Vector3.up * 0.3f;
                volume.size = new Vector3(width, 1.4f, length);
                volume.area = NavMesh.GetAreaFromName("run");
                for (int i = 0; i < 7; i++)
                {
                    Material mark = i % 2 == 0 ? trim : dark;
                    float x = i - 3;
                    foreach (float z in new[] { -length / 2f, length / 2f })
                        Block("Boundary", zone.transform, new Vector3(x, 0.009f, z),
                            new Vector3(0.96f, 0.011f, 0.12f), mark, false);
                    if (i == 6)
                        continue;
                    foreach (float edge in new[] { -width / 2f, width / 2f })
                        Block("Boundary", zone.transform, new Vector3(edge, 0.009f, x + 0.5f),
                            new Vector3(0.12f, 0.011f, 0.96f), mark, false);
                }
                var sign = WorldCanvas(zone.transform, "RunZoneLabel", new Vector3(-2.05f, 0.014f, -2.61f), 2.55f, 0.34f);
                sign.localRotation = Quaternion.Euler(90f, 0f, 0f);
                Label(sign, "Text", "ЗОНА УСКОРЕНИЯ", Vector2.zero, sign.sizeDelta, 32, Ink);
            }

            surface.BuildNavMesh();
            surface.navMeshData = Asset(surface.navMeshData, "Assets/Models/LaboratoryNavMesh.asset");
            if (GameObject.Find("PhysicsSphere") == null)
            {
                // Сфера находится вне набора коллайдеров, учитываемых при запекании.
                var sphere = Shape(PrimitiveType.Sphere, "PhysicsSphere", null,
                    new Vector3(2.6f, 1.7f, -8.7f), Vector3.one * 0.62f, trim, true);
                sphere.AddComponent<Rigidbody>().collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            }
        }

        private static void ConfigureEnemyPresentation(GameObject enemy)
        {
            Transform visual = enemy.transform.Find("Visual");
            if (visual == null)
            {
                visual = Node("Visual", enemy.transform).transform;
                while (enemy.transform.childCount > 1)
                    enemy.transform.GetChild(0).SetParent(visual, false);
            }
            if (!visual.TryGetComponent(out Animator animator))
                animator = visual.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = MakeGuardAnimator();
            animator.applyRootMotion = false;
            if (!enemy.TryGetComponent(out AudioLowPassFilter filter))
                filter = enemy.AddComponent<AudioLowPassFilter>();
            filter.cutoffFrequency = 1800f;
            Set(enemy.GetComponent<EnemyAI>(), "visualAnimator", animator);
            Set(enemy.GetComponent<EnemyAI>(), "motorFilter", filter);
        }

        private static AnimatorController MakeGuardAnimator()
        {
            AnimationClip idle = GuardClip("Idle", 1.2f, 0.013f, 0f, true);
            AnimationClip move = GuardClip("Move", 0.34f, 0.032f, 0.018f, true);
            AnimationClip attack = GuardClip("Attack", 0.42f, -0.05f, 0.19f, false);
            string path = Animations + "Guard.controller";
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (controller != null)
                return controller;
            controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter("Moving", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            var machine = controller.layers[0].stateMachine;
            var waiting = machine.AddState("Idle", new Vector3(250, 130, 0));
            waiting.motion = idle;
            machine.defaultState = waiting;
            var walking = machine.AddState("Move", new Vector3(475, 130, 0));
            walking.motion = move;
            var striking = machine.AddState("Attack", new Vector3(250, -10, 0));
            striking.motion = attack;
            Transition(waiting.AddTransition(walking), AnimatorConditionMode.If, "Moving");
            Transition(walking.AddTransition(waiting), AnimatorConditionMode.IfNot, "Moving");
            var strike = machine.AddAnyStateTransition(striking);
            strike.canTransitionToSelf = false;
            Transition(strike, AnimatorConditionMode.If, "Attack");
            var done = striking.AddTransition(waiting);
            done.hasExitTime = true;
            done.exitTime = 0.97f;
            done.duration = 0.04f;
            return controller;
        }

        private static void Transition(AnimatorStateTransition transition, AnimatorConditionMode mode, string parameter)
        {
            transition.hasExitTime = false;
            transition.duration = 0.045f;
            transition.AddCondition(mode, 0, parameter);
        }

        private static AnimationClip GuardClip(string name, float length, float rise, float lunge, bool loop)
        {
            var clip = new AnimationClip { name = name, frameRate = 60f };
            foreach (string part in new[] { "Head", "Visor", "ShellDetails/VisorFrame" })
            {
                float y = part == "Head" ? 0.93f : 0.955f;
                float z = part == "Head" ? 0.065f : part == "Visor" ? 0.316f : 0.289f;
                SetCurve(part, "y", y, rise);
                SetCurve(part, "z", z, lunge);
            }
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            return Asset(clip, Animations + "Guard" + name + ".anim");

            void SetCurve(string part, string axis, float original, float delta)
            {
                var curve = new AnimationCurve(new Keyframe(0, original),
                    new Keyframe(length * 0.42f, original + delta), new Keyframe(length, original));
                AnimationUtility.SetEditorCurve(clip,
                    EditorCurveBinding.FloatCurve(part, typeof(Transform), "m_LocalPosition." + axis), curve);
            }
        }
    }
}
