using Mirror;
using UnityEngine;

namespace CoreEscape
{
    public sealed class MultiplayerPanel : MonoBehaviour
    {
        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(12, Screen.height - 78, 550, 76), GUI.skin.box);
            GUILayout.Label("Mirror · WASD — движение · Shift — бег · Space — прыжок");
            GUILayout.Label("Esc — освободить мышь · правая кнопка — вернуть управление");
            if (Cursor.lockState != CursorLockMode.Locked && GUILayout.Button("Главное меню"))
            {
                var manager = NetworkManager.singleton;
                if (NetworkServer.active && NetworkClient.active)
                    manager.StopHost();
                else if (NetworkClient.active)
                    manager.StopClient();
                else if (NetworkServer.active)
                    manager.StopServer();
                SceneFlow.Load("MainMenu");
            }
            GUILayout.EndArea();
        }
    }
}
