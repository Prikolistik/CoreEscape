#if CORE_ESCAPE_MIRROR_CHECK
using System;
using System.Collections;
using System.IO;
using System.Linq;
using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace CoreEscape
{
    internal sealed class MirrorProcessCheck : MonoBehaviour
    {
        internal static bool Active { get; private set; }
        private Keyboard keyboard;
        private bool host;
        private NetworkPlayerController local;
        private NetworkPlayerController remote;
        private bool sawRun;
        private bool sawJump;
        private Vector3 remoteStart;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Launch()
        {
            string[] args = Environment.GetCommandLineArgs();
            if (!args.Contains("-mirror-check-host") && !args.Contains("-mirror-check-client"))
                return;
            Active = true;
            var check = new GameObject("MirrorProcessCheck").AddComponent<MirrorProcessCheck>();
            check.host = args.Contains("-mirror-check-host");
        }

        private IEnumerator Start()
        {
            var manager = NetworkManager.singleton;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            keyboard = InputSystem.AddDevice<Keyboard>();
            foreach (var device in InputSystem.devices.OfType<Keyboard>())
                if (device != keyboard)
                    InputSystem.DisableDevice(device);
            if (host)
                manager.StartHost();
            else
                manager.StartClient();

            float connectDeadline = Time.realtimeSinceStartup + 20f;
            while (Time.realtimeSinceStartup < connectDeadline && (local == null || remote == null))
            {
                var players = FindObjectsByType<NetworkPlayerController>(FindObjectsSortMode.None);
                local = players.FirstOrDefault(player => player.isLocalPlayer);
                remote = players.FirstOrDefault(player => !player.isLocalPlayer);
                yield return null;
            }
            if (local == null || remote == null)
            {
                Fail("expected two distinct network players");
                yield break;
            }

            bool oneCamera = local.GetComponentInChildren<Camera>() != null &&
                remote.GetComponentInChildren<Camera>() == null &&
                FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length == 1;
            if (!oneCamera || !remote.GetComponent<Rigidbody>().isKinematic)
            {
                Fail("camera, listener or Rigidbody ownership mismatch");
                yield break;
            }
            remoteStart = remote.transform.position;
            Vector3 localStart = local.transform.position;
            yield return Observe(host ? 0.35f : 2.3f);

            Keys(Key.W);
            yield return Observe(0.7f);
            Keys(Key.W, Key.LeftShift, Key.Space);
            yield return Observe(0.34f);
            Keys();
            yield return Observe(host ? 3.3f : 1.5f);

            float localDistance = local == null ? 0f : Vector3.Distance(local.transform.position, localStart);
            float remoteDistance = remote == null ? 0f : Vector3.Distance(remote.transform.position, remoteStart);
            if (localDistance < 2.5f || remoteDistance < 2.5f || !sawRun || !sawJump)
            {
                Fail($"local travel={localDistance:F2}, remote travel={remoteDistance:F2}, run SyncVar={sawRun}, jump SyncVars={sawJump}");
                yield break;
            }
            Debug.Log($"CORE ESCAPE MIRROR PASS: {(host ? "Host" : "Client")}, local {local.netId} at {local.transform.position}, " +
                $"remote {remote.netId} at {remote.transform.position}, remote moving/running/grounded/vertical speed received.");
            string screenshot = Path.Combine(Application.dataPath, "..", host ? "host.png" : "client.png");
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                ScreenCapture.CaptureScreenshot(screenshot);
            yield return new WaitForSecondsRealtime(3f);
            Application.Quit(0);
        }

        private IEnumerator Observe(float seconds)
        {
            float stop = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < stop)
            {
                if (remote != null)
                {
                    sawRun |= remote.IsMoving && remote.IsRunning;
                    sawJump |= !remote.IsGrounded && remote.VerticalSpeed > 0.5f;
                }
                yield return null;
            }
        }

        private void Keys(params Key[] keys)
        {
            keyboard.MakeCurrent();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        }

        private static void Fail(string message)
        {
            Debug.LogError("CORE ESCAPE MIRROR FAIL: " + message);
            Application.Quit(1);
        }
    }
}
#endif
