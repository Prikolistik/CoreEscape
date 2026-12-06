using System;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

namespace CoreEscape
{
    public static partial class ProjectGenerator
    {
        public static void UpdateTeacherScenes()
        {
            ReadMaterials();
            MakeNetwork();
            UpdateTeacherXr();
        }

        public static void UpdateTeacherXr()
        {
            ReadMaterials();
            const string oldPath = Scenes + "XRDemo.unity";
            const string newPath = Scenes + "VR_01.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(newPath) == null)
            {
                string error = AssetDatabase.MoveAsset(oldPath, newPath);
                if (!string.IsNullOrEmpty(error))
                    throw new InvalidOperationException(error);
            }
            var scene = EditorSceneManager.OpenScene(newPath);
            ConfigureXrWorkstations(GameObject.Find("XRLab").transform, GameObject.Find("XR Origin"),
                GameObject.Find("XR Interaction Manager").GetComponent<XRInteractionManager>());
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            ConfigurePlayer();
            AssetDatabase.SaveAssets();
        }

        private static void ConfigureXrWorkstations(Transform room, GameObject origin, XRInteractionManager manager)
        {
            if (room.Find("TeleportPoints") != null)
            {
                foreach (var text in room.GetComponentsInChildren<Text>())
                    if (text.transform.parent.name == "Label")
                        FormatXrLabel(text);
                return;
            }

            var provider = origin.AddComponent<TeleportationProvider>();
            provider.mediator = origin.GetComponent<LocomotionMediator>();
            foreach (var ray in origin.GetComponentsInChildren<XRRayInteractor>())
                ray.raycastMask = (1 << 9) | 1;

            var floorObject = room.Find("Floor").gameObject;
            floorObject.name = "TeleportationFloor";
            var area = floorObject.AddComponent<TeleportationArea>();
            ConfigureTeleport(area);
            var points = Node("TeleportPoints", room).transform;
            Vector3[] locations = { new Vector3(-2.6f, 0, -0.75f), new Vector3(2.6f, 0, -0.75f), new Vector3(-1.95f, 0, 1.65f) };
            for (int i = 0; i < locations.Length; i++)
            {
                var point = Node($"TeleportPoint_{i + 1:00}", points, locations[i]).transform;
                var marker = Shape(PrimitiveType.Cylinder, "Plate", point, Vector3.up * 0.045f,
                    new Vector3(0.65f, 0.035f, 0.65f), trim, true);
                var anchor = marker.AddComponent<TeleportationAnchor>();
                anchor.teleportAnchorTransform = point;
                ConfigureTeleport(anchor);
                XrLabel(point, $"ТОЧКА {i + 1:00}", new Vector3(0, 0.13f, 0.18f), 0.56f);
            }

            var lab = Node("ControlStation", room, new Vector3(-1.48f, 0, 0.12f)).transform;
            Block("Cabinet", lab, new Vector3(0, 0.52f, 0), new Vector3(1.02f, 1.04f, 0.45f), dark);
            var colorButton = Block("ColorButton", lab, new Vector3(-0.26f, 1.17f, -0.22f),
                new Vector3(0.27f, 0.22f, 0.15f), crystal);
            var color = colorButton.AddComponent<XRColorButton>();
            Set(color, "targetRenderer", colorButton.GetComponent<Renderer>());
            Set(color, "activeMaterial", green);
            UnityEventTools.AddVoidPersistentListener(MakeXrButton(colorButton).selectEntered, color.ChangeColor);
            XrLabel(lab, "ЦВЕТ", new Vector3(-0.26f, 0.91f, -0.234f), 0.4f);

            var spawnButton = Block("SpawnButton", lab, new Vector3(0.26f, 1.17f, -0.22f),
                new Vector3(0.27f, 0.22f, 0.15f), trim);
            var spawner = Node("SimpleSpawner", lab).AddComponent<XRSimpleSpawner>();
            var spawnPoint = Node("SpawnPoint", room, new Vector3(-2.17f, 1.39f, -0.1f));
            Block("SpawnPad", room, new Vector3(-2.17f, 0.57f, -0.1f), new Vector3(0.43f, 1.14f, 0.42f), metal);
            Set(spawner, "spawnPoint", spawnPoint.transform);
            Set(spawner, "spawnPrefab", MakeXrSpawnPrefab());
            UnityEventTools.AddVoidPersistentListener(MakeXrButton(spawnButton).selectEntered, spawner.SpawnObject);
            XrLabel(lab, "СОЗДАТЬ", new Vector3(0.26f, 0.91f, -0.234f), 0.45f);

            var tips = room.Find("Controls/SimulatorControls")?.GetComponent<Text>();
            if (tips != null)
                tips.text = "Space — правая рука, G — выбор и захват\n3 — сдвиг руки, отпустите G для телепорта";
            var readout = room.Find("GeneratorReadout/Status")?.GetComponent<Text>();
            if (readout != null)
                readout.fontSize = 31;

            void ConfigureTeleport(BaseTeleportationInteractable target)
            {
                target.interactionManager = manager;
                target.teleportationProvider = provider;
                target.teleportTrigger = BaseTeleportationInteractable.TeleportTrigger.OnSelectExited;
            }

            XRSimpleInteractable MakeXrButton(GameObject button)
            {
                button.layer = 9;
                var interaction = button.AddComponent<XRSimpleInteractable>();
                interaction.interactionManager = manager;
                return interaction;
            }
        }

        private static void XrLabel(Transform parent, string message, Vector3 position, float width)
        {
            var panel = WorldCanvas(parent, "Label", position, width, 0.19f);
            FormatXrLabel(Label(panel, "Text", message, Vector2.zero, panel.sizeDelta, 14, Ink));
        }

        private static void FormatXrLabel(Text text)
        {
            text.fontSize = 14;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
        }

        private static GameObject MakeXrSpawnPrefab()
        {
            var cube = Block("XRTestCube", null, Vector3.zero, Vector3.one * 0.29f, green);
            cube.layer = 9;
            cube.AddComponent<Rigidbody>().mass = 0.3f;
            var grab = cube.AddComponent<XRGrabInteractable>();
            grab.throwOnDetach = false;
            grab.movementType = XRBaseInteractable.MovementType.Kinematic;
            SavePrefab(cube);
            return LoadPrefab("XRTestCube");
        }
    }
}
