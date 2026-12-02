using System;
using System.Collections;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Management;

namespace CoreEscape
{
    public sealed class XRDemo : MonoBehaviour
    {
        [SerializeField] private XRSocketInteractor socket;
        [SerializeField] private XRGrabInteractable requiredCrystal;
        [SerializeField] private Renderer indicator;
        [SerializeField] private Material activeMaterial;
        [SerializeField] private AudioSource sound;
        [SerializeField] private Text message;
        [SerializeField] private Text simulatorHint;
        [SerializeField] private GameObject simulator;
        private XRManagerSettings xrManager;
        public bool Activated { get; private set; }

        private void OnEnable() => socket.selectEntered.AddListener(Activate);
        private void OnDisable() => socket.selectEntered.RemoveListener(Activate);

        private IEnumerator Start()
        {
            bool simulate = Application.isEditor || Environment.GetCommandLineArgs().Contains("-simulate");
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            // Если OpenXR runtime не зарегистрирован, сразу доступны эмулируемые контроллеры.
            if (!simulate)
                simulate = !HasWindowsRuntime();
#endif
            if (!simulate && XRGeneralSettings.Instance != null)
            {
                xrManager = XRGeneralSettings.Instance.Manager;
                yield return xrManager.InitializeLoader();
                if (xrManager.activeLoader != null)
                {
                    xrManager.StartSubsystems();
                    yield break;
                }
            }

            simulator.SetActive(true);
            simulatorHint.gameObject.SetActive(true);
            Debug.Log("CORE ESCAPE XR: simulator active.");
        }

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        private static bool HasWindowsRuntime()
        {
            if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XR_RUNTIME_JSON")))
                return true;

            const string runtimeKey = @"SOFTWARE\Khronos\OpenXR\1";
            var localMachine = new IntPtr(unchecked((int)0x80000002));
            const uint stringValue = 2;
            var path = new StringBuilder(1024);
            uint size = (uint)path.Capacity * sizeof(char);
            return RegGetValue(localMachine, runtimeKey, "ActiveRuntime", stringValue, IntPtr.Zero, path, ref size) == 0 &&
                System.IO.File.Exists(path.ToString());
        }

        [DllImport("advapi32.dll", EntryPoint = "RegGetValueW", CharSet = CharSet.Unicode)]
        private static extern int RegGetValue(IntPtr key, string subKey, string value, uint flags,
            IntPtr type, StringBuilder data, ref uint dataSize);
#endif

        private void Update()
        {
            if (!Application.isEditor && Keyboard.current != null && Keyboard.current.f10Key.wasPressedThisFrame)
                Application.Quit();
        }

        private void Activate(SelectEnterEventArgs args)
        {
            if (Activated || args.interactableObject != requiredCrystal)
                return;

            Activated = true;
            indicator.sharedMaterial = activeMaterial;
            message.text = "Генератор активирован";
            simulatorHint.gameObject.SetActive(false);
            sound.Play();
            Debug.Log("CORE ESCAPE XR: crystal seated, generator active.");
        }

        private void OnDestroy()
        {
            if (xrManager != null && xrManager.activeLoader != null)
            {
                xrManager.StopSubsystems();
                xrManager.DeinitializeLoader();
            }
        }
    }
}
