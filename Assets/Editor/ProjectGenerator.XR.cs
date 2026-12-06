using System.Collections.Generic;
using System.IO;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using UnityEngine.XR.OpenXR.Features.Interactions;

namespace CoreEscape
{
    public static partial class ProjectGenerator
    {
        private const string XrFolder = "Assets/XR";

        private static void MakeXrPrefab()
        {
            GameObject pickup = Gem("XRCrystal");
            pickup.layer = 9;
            pickup.transform.localScale = Vector3.one * 0.53f;
            var collider = pickup.AddComponent<MeshCollider>();
            collider.sharedMesh = crystalMesh;
            collider.convex = true;
            var body = pickup.AddComponent<Rigidbody>();
            body.mass = 0.35f;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            var grab = pickup.AddComponent<XRGrabInteractable>();
            grab.throwOnDetach = false;
            grab.movementType = XRBaseInteractable.MovementType.Kinematic;
            SavePrefab(pickup);
        }

        private static void MakeXr()
        {
            ConfigureOpenXr();
            NewScene();
            InputActionAsset controls = CreateXrControls();
            Lighting();
            var room = Node("XRLab").transform;
            Block("Floor", room, new Vector3(0, -0.15f, 0), new Vector3(8, 0.3f, 8), floor);
            Block("North", room, new Vector3(0, 1.65f, 4), new Vector3(8, 3.3f, 0.25f), wall);
            Block("South", room, new Vector3(0, 1.65f, -4), new Vector3(8, 3.3f, 0.25f), wall);
            Block("West", room, new Vector3(-4, 1.65f, 0), new Vector3(0.25f, 3.3f, 8), wall);
            Block("East", room, new Vector3(4, 1.65f, 0), new Vector3(0.25f, 3.3f, 8), wall);
            Ceiling(room, 8f, 8f, 3.38f);
            Block("BackLight", room, new Vector3(0, 2.92f, 3.84f), new Vector3(6, 0.08f, 0.045f), lightStrip, false);
            Block("OverheadFixture", room, new Vector3(0, 3.21f, 0.95f), new Vector3(3.2f, 0.11f, 0.28f), lightStrip, false);
            Crate(room, -2.72f, 2.75f);
            Crate(room, 2.74f, 2.75f);

            var manager = Node("XR Interaction Manager").AddComponent<XRInteractionManager>();
            var originObject = Node("XR Origin", null, new Vector3(0, 0, -1.5f));
            var offset = Node("Camera Offset", originObject.transform, Vector3.up * 1.62f);
            Camera xrCamera = CameraAt(offset.transform, Vector3.zero, Quaternion.identity);
            var origin = originObject.AddComponent<XROrigin>();
            origin.Camera = xrCamera;
            origin.CameraFloorOffsetObject = offset;
            origin.CameraYOffset = 1.62f;
            SetPose(xrCamera.gameObject, controls, "Head");
            var capsule = originObject.AddComponent<CharacterController>();
            capsule.height = 1.62f;
            capsule.radius = 0.22f;
            capsule.center = new Vector3(0, 0.82f, 0);
            originObject.AddComponent<InputActionManager>().actionAssets = new List<InputActionAsset> { controls };
            originObject.AddComponent<XRBodyTransformer>().xrOrigin = origin;
            var mediator = originObject.AddComponent<LocomotionMediator>();
            var move = originObject.AddComponent<ContinuousMoveProvider>();
            move.mediator = mediator;
            move.moveSpeed = 1.6f;
            move.leftHandMoveInput.inputActionReference = XrReference(controls, "Left/Move");
            var rayMaterial = Asset(new Material(Shader.Find("Sprites/Default")), XrFolder + "/Ray.mat");
            MakeHand(offset.transform, controls, manager, rayMaterial, true);
            MakeHand(offset.transform, controls, manager, rayMaterial, false);

            Block("CrystalStand", room, new Vector3(0.13f, 0.665f, 0.12f), new Vector3(0.49f, 1.33f, 0.49f), dark);
            Block("CrystalPlate", room, new Vector3(0.13f, 1.337f, 0.12f), new Vector3(0.64f, 0.045f, 0.64f), metal);
            var pickup = Instance("XRCrystal", new Vector3(0.13f, 1.615f, 0.12f));
            var grab = pickup.GetComponent<XRGrabInteractable>();
            grab.interactionManager = manager;

            Transform station = Node("Generator", room, new Vector3(1.02f, 0, 0.15f)).transform;
            Block("Cabinet", station, new Vector3(0, 0.64f, 0), new Vector3(0.74f, 1.28f, 0.69f), dark);
            var status = Block("Indicator", station, new Vector3(0, 1.075f, -0.354f), new Vector3(0.32f, 0.11f, 0.021f), danger, false);
            Shape(PrimitiveType.Cylinder, "Receptacle", station, new Vector3(0, 1.29f, 0), new Vector3(0.48f, 0.041f, 0.48f), trim, true);
            GameObject socketObject = Node("CrystalSocket", station, new Vector3(0, 1.57f, 0));
            var trigger = socketObject.AddComponent<SphereCollider>();
            trigger.radius = 0.36f;
            trigger.isTrigger = true;
            var socket = socketObject.AddComponent<XRSocketInteractor>();
            socket.interactionManager = manager;
            socket.attachTransform = socketObject.transform;
            socket.showInteractableHoverMeshes = false;
            var billboard = WorldCanvas(room, "GeneratorReadout", new Vector3(0.55f, 2.45f, 3.81f), 4.8f, 0.61f);
            Box(billboard, "Screen", new Vector2(0.5f, 0.5f), Vector2.zero, billboard.sizeDelta, Panel);
            Text statusText = Label(billboard, "Status", "Установите кристалл в генератор", Vector2.zero, billboard.sizeDelta, 40, Ink);
            var helper = WorldCanvas(room, "Controls", new Vector3(0.55f, 1.68f, 3.79f), 5.9f, 0.72f);
            Text shortcut = Label(helper, "SimulatorControls", "Симулятор: Space — правая рука, G — захват\n3 включает перемещение руки клавишами",
                Vector2.zero, helper.sizeDelta, 31, Ink);
            shortcut.gameObject.SetActive(false);
            GameObject simulator = MakeSimulator(xrCamera.transform);

            var demo = Node("XRDemo").AddComponent<XRDemo>();
            Set(demo, "socket", socket);
            Set(demo, "requiredCrystal", grab);
            Set(demo, "indicator", status.GetComponent<Renderer>());
            Set(demo, "activeMaterial", green);
            Set(demo, "sound", Source(station.gameObject, Clip("Activation"), true));
            Set(demo, "message", statusText);
            Set(demo, "simulatorHint", shortcut);
            Set(demo, "simulator", simulator);
            ConfigureXrWorkstations(room, originObject, manager);
            SaveScene("VR_01");
        }

        private static void MakeHand(Transform parent, InputActionAsset controls, XRInteractionManager manager,
            Material rayMaterial, bool left)
        {
            string hand = left ? "Left" : "Right";
            var controller = Node(hand + " Controller", parent, new Vector3(left ? -0.1f : 0.1f, -0.05f, 0.3f));
            SetPose(controller, controls, hand);
            Block("Handle", controller.transform, new Vector3(0, -0.015f, -0.04f), new Vector3(0.07f, 0.08f, 0.15f), dark, false);
            Block("RayEmitter", controller.transform, new Vector3(0, 0, 0.042f), new Vector3(0.05f, 0.047f, 0.036f), lightStrip, false);
            var ray = controller.AddComponent<XRRayInteractor>();
            ray.interactionManager = manager;
            ray.enableUIInteraction = false;
            ray.maxRaycastDistance = 4;
            ray.raycastMask = 1 << 9;
            ray.useForceGrab = true;
            ray.attachTransform = Node("GrabAnchor", controller.transform, new Vector3(0, 0, 0.42f)).transform;
            ray.selectInput.inputActionReferencePerformed = XrReference(controls, hand + "/Select");
            ray.selectInput.inputActionReferenceValue = XrReference(controls, hand + "/Select Value");
            var line = controller.GetComponent<LineRenderer>();
            if (line == null)
                line = controller.AddComponent<LineRenderer>();
            line.sharedMaterial = rayMaterial;
            var visual = controller.AddComponent<XRInteractorLineVisual>();
            visual.lineWidth = 0.009f;
        }

        private static void SetPose(GameObject obj, InputActionAsset controls, string map)
        {
            var driver = obj.AddComponent<TrackedPoseDriver>();
            driver.positionInput = new InputActionProperty(XrReference(controls, map + "/Position"));
            driver.rotationInput = new InputActionProperty(XrReference(controls, map + "/Rotation"));
            driver.trackingStateInput = new InputActionProperty(XrReference(controls, map + "/Tracking State"));
        }

        private static InputActionAsset CreateXrControls()
        {
            string path = XrFolder + "/CoreEscape XR.inputactions";
            if (!File.Exists(path))
            {
                var asset = ScriptableObject.CreateInstance<InputActionAsset>();
                var head = asset.AddActionMap("Head");
                head.AddAction("Position", InputActionType.PassThrough, "<XRHMD>/centerEyePosition", expectedControlLayout: "Vector3");
                head.AddAction("Rotation", InputActionType.PassThrough, "<XRHMD>/centerEyeRotation", expectedControlLayout: "Quaternion");
                head.AddAction("Tracking State", InputActionType.PassThrough, "<XRHMD>/trackingState", expectedControlLayout: "Integer");
                foreach (string hand in new[] { "Left", "Right" })
                {
                    InputActionMap map = asset.AddActionMap(hand);
                    string controller = $"<XRController>{{{hand}Hand}}/";
                    map.AddAction("Position", InputActionType.PassThrough, controller + "devicePosition", expectedControlLayout: "Vector3");
                    map.AddAction("Rotation", InputActionType.PassThrough, controller + "deviceRotation", expectedControlLayout: "Quaternion");
                    map.AddAction("Tracking State", InputActionType.PassThrough, controller + "trackingState", expectedControlLayout: "Integer");
                    var select = map.AddAction("Select", InputActionType.Button, controller + "{GripButton}");
                    select.AddBinding(controller + "{TriggerButton}");
                    select.AddBinding($"<KHRSimpleController>{{{hand}Hand}}/select");
                    var value = map.AddAction("Select Value", InputActionType.Value, controller + "{Grip}", expectedControlLayout: "Axis");
                    value.AddBinding(controller + "{Trigger}");
                    map.AddAction("Move", InputActionType.Value, controller + "{Primary2DAxis}", expectedControlLayout: "Vector2");
                }
                File.WriteAllText(path, asset.ToJson());
                UnityEngine.Object.DestroyImmediate(asset);
                AssetDatabase.ImportAsset(path);
            }
            return AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
        }

        private static GameObject MakeSimulator(Transform camera)
        {
            const string toolkit = "com.unity.xr.interaction.toolkit";
            string packagePath = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/" + toolkit).resolvedPath;
            string source = Path.Combine(packagePath, "Samples~", "XR Device Simulator");
            const string destination = XrFolder + "/Simulator";
            Directory.CreateDirectory(destination);
            foreach (string file in Directory.GetFiles(source, "*.inputactions"))
            {
                string target = Path.Combine(destination, Path.GetFileName(file));
                if (!File.Exists(target))
                    File.Copy(file, target);
            }
            AssetDatabase.Refresh();

            var controls = AssetDatabase.LoadAssetAtPath<InputActionAsset>(destination + "/XR Device Simulator Controls.inputactions");
            var controller = AssetDatabase.LoadAssetAtPath<InputActionAsset>(destination + "/XR Device Controller Controls.inputactions");
            var hand = AssetDatabase.LoadAssetAtPath<InputActionAsset>(destination + "/XR Device Hand Controls.inputactions");
            GameObject obj = Node("XR Device Simulator");
            var sim = obj.AddComponent<XRDeviceSimulator>();
            sim.cameraTransform = camera;
            sim.keyboardXTranslateSpeed = 0.7f;
            sim.keyboardZTranslateSpeed = 0.7f;
            sim.keyboardYTranslateSpeed = 0.45f;
            sim.keyboardBodyTranslateMultiplier = 2.2f;
            sim.deviceSimulatorActionAsset = controls;
            sim.controllerActionAsset = controller;
            sim.handActionAsset = hand;
            foreach (var binding in new (string field, string action)[]
            {
                ("m_KeyboardXTranslateAction", "Keyboard X Translate"), ("m_KeyboardYTranslateAction", "Keyboard Y Translate"),
                ("m_KeyboardZTranslateAction", "Keyboard Z Translate"), ("m_ManipulateLeftAction", "Manipulate Left"),
                ("m_ManipulateRightAction", "Manipulate Right"), ("m_ManipulateHeadAction", "Manipulate Head"),
                ("m_MouseDeltaAction", "Mouse Delta"), ("m_MouseScrollAction", "Mouse Scroll"),
                ("m_RotateModeOverrideAction", "Rotate Mode Override"), ("m_ToggleMouseTransformationModeAction", "Toggle Mouse Transformation Mode"),
                ("m_NegateModeAction", "Negate Mode"), ("m_XConstraintAction", "X Constraint"),
                ("m_YConstraintAction", "Y Constraint"), ("m_ZConstraintAction", "Z Constraint"),
                ("m_ToggleManipulateLeftAction", "Toggle Manipulate Left"), ("m_ToggleManipulateRightAction", "Toggle Manipulate Right"),
                ("m_ToggleManipulateBodyAction", "Toggle Manipulate Body"), ("m_CycleDevicesAction", "Cycle Devices"),
                ("m_StopManipulationAction", "Stop Manipulation"), ("m_ResetAction", "Reset"), ("m_ToggleCursorLockAction", "Toggle Cursor Lock"),
                ("m_ToggleDevicePositionTargetAction", "Toggle Device Position Target"),
                ("m_TogglePrimary2DAxisTargetAction", "Toggle Primary 2D Axis Target"),
                ("m_ToggleSecondary2DAxisTargetAction", "Toggle Secondary 2D Axis Target")
            })
                Set(sim, binding.field, XrReference(controls, binding.action));

            sim.gripAction = XrReference(controller, "Grip");
            sim.triggerAction = XrReference(controller, "Trigger");
            sim.axis2DAction = XrReference(controller, "Axis 2D");
            obj.SetActive(false);
            return obj;
        }

        private static InputActionReference XrReference(InputActionAsset asset, string key)
        {
            int slash = key.IndexOf('/');
            string mapName = slash >= 0 ? key.Substring(0, slash) : asset.actionMaps[0].name;
            string actionName = slash >= 0 ? key.Substring(slash + 1) : key;
            var reference = ScriptableObject.CreateInstance<InputActionReference>();
            reference.Set(asset, mapName, actionName);
            string name = asset.name + " " + key.Replace("/", " ");
            return Asset(reference, XrFolder + "/" + name + ".asset");
        }

        private static void ConfigureOpenXr()
        {
            Directory.CreateDirectory(XrFolder);
            AssetDatabase.Refresh();
            string path = XrFolder + "/XRGeneralSettingsPerBuildTarget.asset";
            var platforms = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(path);
            if (platforms == null)
            {
                platforms = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(platforms, path);
            }
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, platforms, true);
            const BuildTargetGroup target = BuildTargetGroup.Standalone;
            if (!platforms.HasManagerSettingsForBuildTarget(target))
                platforms.CreateDefaultManagerSettingsForBuildTarget(target);
            XRGeneralSettings settings = platforms.SettingsForBuildTarget(target);
            settings.InitManagerOnStart = false;
            if (!XRPackageMetadataStore.AssignLoader(settings.Manager, typeof(OpenXRLoader).FullName, target) &&
                !System.Linq.Enumerable.Any(settings.Manager.activeLoaders, loader => loader is OpenXRLoader))
                throw new System.InvalidOperationException("Не удалось назначить OpenXR Loader.");
            EditorUtility.SetDirty(platforms);
            EditorUtility.SetDirty(settings);
            EditorUtility.SetDirty(settings.Manager);

            FeatureHelpers.RefreshFeatures(target);
            OpenXRSettings openXr = OpenXRSettings.GetSettingsForBuildTargetGroup(target);
            foreach (OpenXRFeature feature in openXr.GetFeatures<OpenXRFeature>())
            {
                if (feature is KHRSimpleControllerProfile || feature is OculusTouchControllerProfile ||
                    feature is MetaQuestTouchPlusControllerProfile || feature is ValveIndexControllerProfile ||
                    feature is MicrosoftMotionControllerProfile || feature is HTCViveControllerProfile)
                {
                    feature.enabled = true;
                    EditorUtility.SetDirty(feature);
                }
            }
            AssetDatabase.SaveAssets();
        }
    }
}
