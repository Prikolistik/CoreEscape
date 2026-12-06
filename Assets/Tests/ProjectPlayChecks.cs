#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

namespace CoreEscape
{
    internal sealed class ProjectPlayChecks : MonoBehaviour
    {
        private Keyboard keyboard;
        private Mouse mouse;
        private static GameObject Find(string name) =>
            GameObject.Find(name) ?? throw new InvalidOperationException("Не найден объект " + name);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartChecks()
        {
            if (!Environment.GetCommandLineArgs().Contains("CoreEscape.ProjectChecks.Play"))
                return;
            var runner = new GameObject("ProjectPlayChecks");
            DontDestroyOnLoad(runner);
            runner.AddComponent<ProjectPlayChecks>();
        }

        private void Awake()
        {
            Application.logMessageReceived += AbortOnException;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= AbortOnException;
            if (keyboard != null && keyboard.added)
                InputSystem.RemoveDevice(keyboard);
            if (mouse != null && mouse.added)
                InputSystem.RemoveDevice(mouse);
        }

        private void AbortOnException(string message, string stack, LogType type)
        {
            if (stack.Contains("UnityEditor.Search.SearchInit.IndexationOnStartup"))
                return;
            if (type == LogType.Exception || type == LogType.Assert)
                EditorApplication.delayCall += () => EditorApplication.Exit(1);
        }

        private static void Require(bool result, string title)
        {
            if (!result)
                throw new InvalidOperationException("CORE ESCAPE CHECK FAILED: " + title);
            Debug.Log("CORE ESCAPE CHECK PASS: " + title);
        }

        private void Keys(params Key[] keys)
        {
            keyboard.MakeCurrent();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        }

        private IEnumerator Start()
        {
            yield return null;
            Require(SceneManager.GetActiveScene().name == "MainMenu", "menu scene loads");
            var font = Find("Title").GetComponent<Text>().font;
            font.RequestCharactersInTexture("ЗдоровьеКристаллыЁё", 24);
            Require("ЗдоровьеКристаллыЁё".All(character => font.HasCharacter(character)), "font covers Cyrillic");
            Find("Canvas/MainPanel/Settings").GetComponent<Button>().onClick.Invoke();
            Find("Canvas/SettingsPanel/Volume").GetComponent<Slider>().value = 0.4f;
            Require(Mathf.Approximately(AudioListener.volume, 0.4f), "settings button and volume slider");
            AudioListener.volume = 1;
            Capture("menu");
            Capture("menu-4x3", 1024, 768);
            Find("Canvas/MainPanel/Play").GetComponent<Button>().onClick.Invoke();
            yield return new WaitForSecondsRealtime(0.35f);
            Require(SceneManager.GetActiveScene().name == "Gameplay", "play button loads Gameplay");

            var player = Find("Player").GetComponent<CharacterController>();
            var health = player.GetComponent<Health>();
            var door = Find("Door").GetComponent<DoorController>();
            var enemy = Find("Enemy").GetComponent<NavMeshAgent>();
            var crystals = Find("CrystalSpawner").GetComponentsInChildren<Crystal>();
            Require(health.Current == 100 && crystals.Length == 5 && crystals.Select(c => c.transform.position.x).Distinct().Count() == 5,
                "100 HP and five crystals in distinct slots");

            var path = new NavMeshPath();
            Transform markers = Find("SpawnPoints").transform;
            bool reachable = markers.childCount == 10 && NavMesh.SamplePosition(player.transform.position, out NavMeshHit origin, 1, NavMesh.AllAreas);
            if (reachable)
            {
                NavMesh.SamplePosition(player.transform.position, out origin, 1, NavMesh.AllAreas);
                foreach (Transform marker in markers)
                    reachable &= NavMesh.SamplePosition(marker.position, out NavMeshHit slot, 1.1f, NavMesh.AllAreas) &&
                        NavMesh.CalculatePath(origin.position, slot.position, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete;
            }
            Require(reachable && enemy.isOnNavMesh, "all ten spawn slots reachable on the baked NavMesh");
            var sphere = Find("PhysicsSphere").GetComponent<Rigidbody>();
            Require(!sphere.isKinematic && sphere.useGravity, "physics sphere has gravity and a dynamic Rigidbody");
            var guardAnimation = enemy.GetComponentInChildren<Animator>();
            enemy.ResetPath();
            enemy.isStopped = true;
            yield return new WaitForSeconds(0.55f);
            Require(guardAnimation.GetCurrentAnimatorStateInfo(0).IsName("Idle"),
                $"stationary robot plays Idle (stopped {enemy.isStopped}, velocity {enemy.velocity}, state {guardAnimation.GetCurrentAnimatorStateInfo(0).shortNameHash})");
            enemy.isStopped = false;
            Vector3 robotStart = enemy.transform.position;
            Quaternion spinBefore = crystals[0].transform.rotation;
            yield return new WaitForSeconds(0.75f);
            Require(enemy.hasPath && Vector3.Distance(robotStart, enemy.transform.position) > 0.08f, "robot patrols");
            Require(Quaternion.Angle(spinBefore, crystals[0].transform.rotation) > 20f, "crystal rotates procedurally");
            Require(guardAnimation.GetCurrentAnimatorStateInfo(0).IsName("Move"), "patrolling robot plays Move");
            Require(sphere.position.y < 0.38f && sphere.position.y > 0.27f, "sphere fell and rests on the laboratory collider");
            Require(enemy.GetComponent<AudioSource>().isPlaying, "spatial robot motor plays");
            Capture("gameplay-polished");
            CaptureView("laboratory-exit", new Vector3(0, 1.65f, 7.6f), Quaternion.Euler(4.5f, 0, 0));
            CaptureView("laboratory-workbench", new Vector3(-10.4f, 1.58f, -1.3f), Quaternion.Euler(10f, 0, 0));
            var markings = Find("Laboratory/IndustrialMarkings");
            Require(markings.transform.Find("ExitThreshold").GetComponent<MeshRenderer>().sharedMaterials.Length == 2 &&
                markings.GetComponentsInChildren<Collider>().Length == 0, "hazard stripes do not add physical obstacles");

            Keys(Key.Escape);
            yield return new WaitForSecondsRealtime(0.1f);
            Require(Time.timeScale == 0 && Find("Canvas/PauseOverlay").activeSelf,
                $"Esc pauses physics and opens overlay (key state: {keyboard.escapeKey.isPressed})");
            Keys();
            Find("Canvas/PauseOverlay/Resume").GetComponent<Button>().onClick.Invoke();
            Require(Time.timeScale == 1, "resume button restores time scale");

            Vector3 before = player.transform.position;
            Keys(Key.W);
            yield return new WaitForSeconds(0.32f);
            Require(player.transform.position.z > before.z + 0.8f, "WASD drives the Character Controller");
            Keys();
            yield return new WaitForSeconds(0.08f);
            before = player.transform.position;
            Keys(Key.W, Key.LeftShift);
            yield return new WaitForSeconds(0.32f);
            Require(player.transform.position.z - before.z > 1.65f, "Left Shift increases player's measured travel");
            Keys();
            yield return new WaitForSeconds(0.13f);
            Keys(Key.Space);
            yield return new WaitForSeconds(0.23f);
            Require(!player.isGrounded && player.transform.position.y > 0.65f, "grounded jump with Space raises the player");
            Capture("teacher-jump");
            Keys();
            yield return new WaitForSeconds(0.65f);
            Require(player.isGrounded && player.transform.position.y < 0.12f, "player lands after the jump");
            Keys(Key.T);
            yield return new WaitForSeconds(0.09f);
            Require(Camera.main.name == "Camera_ThirdPerson" && Find("Player/PlayerModel").activeInHierarchy &&
                FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(listener => listener.isActiveAndEnabled) == 1,
                "T activates the third-person model, camera and sole listener");
            Capture("teacher-third-person");
            Relocate(player, new Vector3(0, 0.02f, -11.85f));
            Keys();
            yield return new WaitForSeconds(0.11f);
            Require(Camera.main.transform.position.z > -12.35f && !player.transform.Find("PlayerModel").gameObject.activeSelf,
                "third-person camera stays inside the laboratory without the helmet blocking its view");
            Capture("teacher-camera-wall");
            Keys(Key.T);
            yield return new WaitForSeconds(0.09f);
            Require(Camera.main.name == "Camera_FirstPerson", "T restores first-person view");
            Keys();
            Keys(Key.S);
            yield return new WaitForSeconds(0.5f);
            Require(player.transform.position.z > -12.3f, "player capsule collides with the laboratory wall");
            Keys();
            mouse.MakeCurrent();
            InputSystem.QueueDeltaStateEvent(mouse.delta, new Vector2(70f, -35f));
            yield return new WaitForSeconds(0.13f);
            Require(player.transform.rotation.eulerAngles.y > 6f && player.transform.Find("Camera_FirstPerson").localEulerAngles.x > 3f,
                "mouse input turns player yaw and camera pitch");

            enemy.gameObject.SetActive(false);
            Relocate(player, new Vector3(0, 0.02f, 14.2f));
            yield return new WaitForSeconds(0.15f);
            Require(SceneManager.GetActiveScene().name == "Gameplay" && !door.IsOpen, "closed exit rejects player");
            var firstCrystal = crystals[0];
            Relocate(player, firstCrystal.transform.position - Vector3.up * 0.85f);
            yield return new WaitForSeconds(0.15f);
            Require(firstCrystal == null && Find("Canvas/HUD/Crystals").GetComponent<Text>().text.Contains("1 / 5"),
                "pickup trigger destroys crystal and updates HUD");
            Require(Find("CollectEffect(Clone)").GetComponent<ParticleSystem>().isPlaying, "pickup spawns live particles");
            Require(FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Any(source => source.isPlaying && source.clip != null &&
                source.clip.name == "Collect"), "Collect audio plays on pickup");

            for (int i = 1; i < crystals.Length; i++)
            {
                Relocate(player, crystals[i].transform.position - Vector3.up * 0.85f);
                yield return new WaitForSeconds(0.11f);
            }
            Require(door.GetComponent<AudioSource>().isPlaying, "Door audio plays when the last crystal opens the exit");
            yield return new WaitForSeconds(1.3f);
            Require(door.IsOpen && door.transform.Find("Slab").localPosition.y > 4.9f, "all five pickups open the animated door collider");
            Require(door.transform.Find("Indicator").GetComponent<Renderer>().sharedMaterial.name == "Active",
                "exit indicator turns green");
            Relocate(player, new Vector3(0, 0.02f, 14.2f));
            yield return new WaitForSeconds(0.25f);
            Require(GameSession.Won && GameSession.Crystals == 5 && SceneManager.GetActiveScene().name == "Results",
                "exit triggers victory and carries stats to Results");
            Capture("victory");

            Find("Canvas/ResultsPanel/Retry").GetComponent<Button>().onClick.Invoke();
            yield return new WaitForSeconds(0.25f);
            player = Find("Player").GetComponent<CharacterController>();
            health = player.GetComponent<Health>();
            enemy = Find("Enemy").GetComponent<NavMeshAgent>();
            Require(!GameSession.HasResult && health.Current == 100, "retry clears the previous result");
            Require(enemy.Warp(new Vector3(0, 0, -7.8f)), "guard can enter the central aisle");
            enemy.ResetPath();
            Relocate(player, new Vector3(0, 0.02f, 4.2f));
            yield return new WaitForSeconds(0.4f);
            Require(Vector3.Distance(enemy.destination, player.transform.position) < 0.15f &&
                Mathf.Approximately(enemy.speed, 3f) && Mathf.Abs(enemy.velocity.magnitude - 3f) < 0.45f,
                $"guard pursues across Walkable at 3 m/s (measured {enemy.velocity.magnitude:F2})");
            Capture("teacher-walkable");
            float zoneDeadline = Time.time + 3f;
            while (Time.time < zoneDeadline && enemy.velocity.magnitude < 5.95f)
                yield return null;
            Require(Mathf.Approximately(enemy.speed, 6f) && enemy.velocity.magnitude >= 5.95f &&
                NavMesh.SamplePosition(enemy.nextPosition, out NavMeshHit runHit, 0.6f, NavMesh.AllAreas) &&
                (runHit.mask & (1 << NavMesh.GetAreaFromName("run"))) != 0,
                $"guard crosses into run and accelerates without a warp (measured {enemy.velocity.magnitude:F2})");
            Vector3 zoneView = enemy.transform.position + new Vector3(2.2f, 1.77f, -2.25f);
            CaptureView("teacher-run-zone", zoneView,
                Quaternion.LookRotation(enemy.transform.position + Vector3.up * 0.55f - zoneView));

            enemy.Warp(new Vector3(0, 0, 1.45f));
            enemy.transform.rotation = Quaternion.Euler(0, 188, 0);
            CaptureView("laboratory-guard", new Vector3(0.6f, 1.38f, -0.75f), Quaternion.Euler(16f, -15f, 0));
            Require(enemy.Warp(new Vector3(-5.7f, 0, -3.63f)), "guard can navigate to the west divider");
            Relocate(player, new Vector3(-5.7f, 0.02f, -5.02f));
            yield return new WaitForSeconds(0.3f);
            Require(health.Current == 100, "wall blocks contact damage");
            var filter = enemy.GetComponent<AudioLowPassFilter>();
            float blockedCutoff = filter.cutoffFrequency;
            Require(blockedCutoff < 460f, $"wall lowers the motor cutoff to {blockedCutoff:F0} Hz");
            Relocate(player, enemy.transform.position + Vector3.right * 1.22f);
            yield return new WaitForSeconds(0.2f);
            Require(health.Current == 50 && Find("Canvas/HUD/Health").GetComponent<Text>().text.Contains("50 / 100"),
                "one hit removes exactly 50 HP and refreshes HUD");
            Require(enemy.GetComponentInChildren<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Attack"),
                "robot plays Attack at contact");
            Require(health.GetComponent<AudioSource>().isPlaying && filter.cutoffFrequency > blockedCutoff + 150f,
                "Hurt audio plays and unblocked motor cutoff rises");
            Vector3 eyes = Camera.main.transform.position;
            CaptureView("teacher-guard-attack", eyes,
                Quaternion.LookRotation(enemy.transform.position + Vector3.up * 0.62f - eyes));
            yield return new WaitForSeconds(1.0f);
            Require(GameSession.HasResult && !GameSession.Won && GameSession.Health == 0 &&
                SceneManager.GetActiveScene().name == "Results", "a second guard hit ends the attempt");
            Capture("defeat");

            Find("Canvas/ResultsPanel/Menu").GetComponent<Button>().onClick.Invoke();
            yield return new WaitForSecondsRealtime(0.25f);
            Require(SceneManager.GetActiveScene().name == "MainMenu" && Time.timeScale == 1f, "results can return to menu");
            Find("Canvas/MainPanel/Network").GetComponent<Button>().onClick.Invoke();
            yield return new WaitForSecondsRealtime(0.25f);
            Require(SceneManager.GetActiveScene().name == "Multiplayer_01", "menu opens the Mirror scene");
            SceneFlow.Load("VR_01");
            yield return new WaitForSecondsRealtime(0.75f);
            var socket = Find("CrystalSocket").GetComponent<XRSocketInteractor>();
            var grab = Find("XRCrystal").GetComponent<XRGrabInteractable>();
            var xr = Find("XRDemo").GetComponent<XRDemo>();
            Require(Find("XR Device Simulator").activeSelf && Find("Right Controller").GetComponent<XRRayInteractor>().enabled,
                "XR scene starts Unity simulator and ray interactor");
            Capture("xr");
            var ray = Find("Right Controller").GetComponent<XRRayInteractor>();
            Require(ray.interactablesHovered.Contains(grab), "simulated controller ray hovers the crystal");
            Keys(Key.Space, Key.G);
            yield return new WaitForSecondsRealtime(0.35f);
            Require(ray.interactablesSelected.Contains(grab), "simulated XR grip grabs the crystal");
            Keys(Key.Space, Key.G, Key.Digit3);
            yield return new WaitForSecondsRealtime(0.12f);
            float placementDeadline = Time.unscaledTime + 6f;
            while (Time.unscaledTime < placementDeadline)
            {
                Vector3 shift = socket.transform.position - grab.transform.position;
                if (shift.magnitude < 0.18f)
                    break;
                var input = new List<Key> { Key.Space, Key.G };
                AddDirection(input, shift.x, Key.D, Key.A);
                AddDirection(input, shift.z, Key.W, Key.S);
                AddDirection(input, shift.y, Key.E, Key.Q);
                Keys(input.ToArray());
                yield return new WaitForSecondsRealtime(0.06f);
            }
            Require(Vector3.Distance(socket.transform.position, grab.transform.position) < 0.24f,
                $"simulator keys move the held crystal into the socket (crystal {grab.transform.position}, socket {socket.transform.position})");
            Keys(Key.Space);
            yield return new WaitForSecondsRealtime(0.30f);
            Require(!ray.interactablesSelected.Contains(grab), "simulated controller releases grip");
            Keys();
            Require(xr.Activated && socket.interactablesSelected.Contains(grab), "release in socket activates the generator");
            Require(Find("Generator/Indicator").GetComponent<Renderer>().sharedMaterial.name == "Active" &&
                Find("GeneratorReadout/Status").GetComponent<Text>().text == "Генератор активирован" &&
                Find("Generator").GetComponent<AudioSource>().isPlaying,
                "XR activation updates indicator and message and plays its audio cue");
            Capture("xr-active");
            SceneFlow.Load("VR_01");
            yield return new WaitForSecondsRealtime(0.65f);
            ray = Find("Right Controller").GetComponent<XRRayInteractor>();
            var station = Find("XRLab/ControlStation").transform;
            var colorButton = station.Find("ColorButton").GetComponent<XRSimpleInteractable>();
            yield return AimSimulator(ray, colorButton.transform.position);
            yield return SelectSimulator(ray, colorButton);
            Require(colorButton.GetComponent<Renderer>().sharedMaterial.name == "Active",
                "XR selection event changes the color");
            Vector3 stationView = Camera.main.transform.position;
            CaptureView("teacher-xr-color", stationView,
                Quaternion.LookRotation(station.position + Vector3.up * 1.03f - stationView));
            var spawnButton = station.Find("SpawnButton").GetComponent<XRSimpleInteractable>();
            yield return AimSimulator(ray, spawnButton.transform.position);
            yield return SelectSimulator(ray, spawnButton);
            var created = Find("XRTestCube(Clone)").GetComponent<XRGrabInteractable>();
            yield return AimSimulator(ray, created.transform.position);
            Keys(Key.Space, Key.G);
            yield return new WaitForSecondsRealtime(0.18f);
            Require(ray.interactablesSelected.Contains(created), "spawn button creates a grabbable cube");
            Capture("teacher-xr-spawn-grab");
            Keys(Key.Space);
            yield return new WaitForSecondsRealtime(0.18f);

            var floor = Find("XRLab/TeleportationFloor").GetComponent<TeleportationArea>();
            Transform originRig = Find("XR Origin").transform;
            Vector3 start = originRig.position;
            yield return AimSimulator(ray, new Vector3(1.9f, 0, -0.75f));
            yield return SelectSimulator(ray, floor);
            Require(Vector3.Distance(originRig.position, start) > 0.75f, "select and release teleports across the floor");
            Capture("teacher-xr-floor");

            var anchor = Find("XRLab/TeleportPoints/TeleportPoint_02/Plate").GetComponent<TeleportationAnchor>();
            yield return AimSimulator(ray, anchor.transform.position);
            yield return SelectSimulator(ray, anchor);
            Require(Vector3.Distance(originRig.position, anchor.teleportAnchorTransform.position) < 0.65f,
                "select and release teleports to the second anchor");
            Require(Find("XRLab/TeleportPoints").GetComponentsInChildren<TeleportationAnchor>().Length == 3,
                "XR lab has three configured anchors");
            Capture("teacher-xr-anchor");
            Keys();
            yield return new WaitForSecondsRealtime(0.5f);

            Debug.Log("CORE ESCAPE CHECK: all play checks completed.");
            EditorApplication.Exit(0);
        }

        private static void Relocate(CharacterController player, Vector3 position)
        {
            player.enabled = false;
            player.transform.position = position;
            player.enabled = true;
            Physics.SyncTransforms();
        }

        private static void AddDirection(List<Key> keys, float offset, Key positive, Key negative)
        {
            if (Mathf.Abs(offset) > 0.065f)
                keys.Add(offset > 0 ? positive : negative);
        }

        private IEnumerator AimSimulator(XRRayInteractor ray, Vector3 target)
        {
            Keys(Key.Space, Key.LeftCtrl);
            yield return new WaitForSecondsRealtime(0.08f);
            var simulator = Find("XR Device Simulator").GetComponent<XRDeviceSimulator>();
            for (int attempt = 0; attempt < 4; attempt++)
            {
                Transform hand = ray.rayOriginTransform != null ? ray.rayOriginTransform : ray.transform;
                Vector3 desired = Quaternion.LookRotation(target - hand.position).eulerAngles;
                Vector3 present = hand.eulerAngles;
                float pitch = Mathf.DeltaAngle(present.x, desired.x);
                float yaw = Mathf.DeltaAngle(present.y, desired.y);
                if (Mathf.Abs(pitch) + Mathf.Abs(yaw) < 1f)
                    break;
                float sign = simulator.mouseYRotateInvert ? 1f : -1f;
                InputSystem.QueueDeltaStateEvent(mouse.delta, new Vector2(yaw / simulator.mouseXRotateSensitivity,
                    pitch / (simulator.mouseYRotateSensitivity * sign)));
                yield return new WaitForSecondsRealtime(0.09f);
            }
            Keys(Key.Space);
            yield return new WaitForSecondsRealtime(0.08f);
        }

        private IEnumerator SelectSimulator(XRRayInteractor ray, XRBaseInteractable target)
        {
            Require(ray.interactablesHovered.Contains(target), $"simulated ray hovers {target.name} before selection");
            Keys(Key.Space, Key.G);
            float deadline = Time.realtimeSinceStartup + 0.35f;
            bool selected = false;
            while (Time.realtimeSinceStartup < deadline)
            {
                selected |= ray.interactablesSelected.Contains(target);
                yield return null;
            }
            Require(selected, $"simulated grip selects {target.name} (input {ray.selectInput.ReadIsPerformed()}, " +
                $"keyboard {keyboard.gKey.isPressed}, hovered {string.Join(", ", ray.interactablesHovered.Select(item => item.transform.name))}, " +
                $"selected {string.Join(", ", ray.interactablesSelected.Select(item => item.transform.name))})");
            Keys(Key.Space);
            yield return new WaitForSecondsRealtime(0.22f);
        }

        private static void CaptureView(string name, Vector3 position, Quaternion rotation)
        {
            Transform camera = Camera.main.transform;
            Vector3 oldPosition = camera.position;
            Quaternion oldRotation = camera.rotation;
            try
            {
                camera.SetPositionAndRotation(position, rotation);
                Capture(name);
            }
            finally
            {
                camera.SetPositionAndRotation(oldPosition, oldRotation);
            }
        }

        private static void Capture(string name, int width = 1280, int height = 720)
        {
            Camera camera = Camera.main;
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null || camera == null)
                return;

            var canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None)
                .Where(canvas => canvas.renderMode == RenderMode.ScreenSpaceOverlay).ToArray();
            var target = RenderTexture.GetTemporary(width, height, 24);
            RenderTexture previousTarget = camera.targetTexture;
            RenderTexture previousActive = RenderTexture.active;
            var output = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = target;
                foreach (Canvas canvas in canvases)
                {
                    canvas.renderMode = RenderMode.ScreenSpaceCamera;
                    canvas.worldCamera = camera;
                    canvas.planeDistance = 1;
                }
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                output.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                File.WriteAllBytes($".unity-local/check-{name}.png", output.EncodeToPNG());
            }
            finally
            {
                foreach (Canvas canvas in canvases)
                {
                    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    canvas.worldCamera = null;
                }
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                RenderTexture.ReleaseTemporary(target);
                Destroy(output);
            }
        }
    }
}
#endif
