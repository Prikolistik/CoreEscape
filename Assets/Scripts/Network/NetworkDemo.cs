using System.Net;
using System.Net.Sockets;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CoreEscape
{
    public sealed class NetworkDemo : MonoBehaviour
    {
        [SerializeField] private Transform localPlayer;
        [SerializeField] private Transform remotePlayer;
        [SerializeField] private InputField address;
        [SerializeField] private Text stats;
        private PeerConnection peer;
        private float nextSend;
        private bool isA;
        private bool wasActive;
        private string error;

        private void Start()
        {
            Refresh();
            if (NetworkLaunch.Role != null)
                Connect(NetworkLaunch.Role == "A");
        }
        public void ConnectA() => Connect(true);
        public void ConnectB() => Connect(false);

        private void Connect(bool sideA)
        {
            Stop();
            if (!IPAddress.TryParse(address.text.Trim(), out IPAddress host) ||
                host.AddressFamily != AddressFamily.InterNetwork || host.Equals(IPAddress.Any) ||
                host.Equals(IPAddress.Broadcast) || (host.GetAddressBytes()[0] & 0xF0) == 0xE0)
            {
                error = "Введите IPv4-адрес второго компьютера.";
                Refresh();
                return;
            }

            try
            {
                peer = new PeerConnection(host, sideA);
                isA = sideA;
                localPlayer.localPosition = new Vector3(sideA ? -1.7f : 1.7f, 0, 0);
                localPlayer.localRotation = Quaternion.identity;
                nextSend = 0;
                EventSystem.current.SetSelectedGameObject(null);
            }
            catch (SocketException exception)
            {
                error = $"Ошибка открытия UDP: {(int)exception.SocketErrorCode}";
            }
            Refresh();
        }

        private void Update()
        {
            if (peer == null)
                return;
            MoveLocal();
            float now = Time.unscaledTime;
            try
            {
                if (now >= nextSend)
                {
                    nextSend = now + 1f / 15f;
                    peer.Send(localPlayer.localPosition, localPlayer.localEulerAngles.y);
                }
                peer.Poll(now);
                error = null;
            }
            catch (SocketException exception) when (exception.SocketErrorCode == SocketError.WouldBlock ||
                exception.SocketErrorCode == SocketError.ConnectionReset || exception.SocketErrorCode == SocketError.ConnectionRefused)
            {
                // В Windows отсутствие второго клиента иногда возвращает ICMP через UDP-сокет.
            }
            catch (SocketException exception)
            {
                error = $"Ошибка обмена UDP: {(int)exception.SocketErrorCode}";
            }

            bool active = HasRecentPacket();
            if (active != wasActive)
            {
                string role = isA ? "A" : "B";
                string state = active ? "active" : "timeout";
                Debug.Log($"CORE ESCAPE UDP {role}: {state}; sent={peer.Sent}; received={peer.Received}; peer={peer.RemotePosition}");
                wasActive = active;
            }
            remotePlayer.gameObject.SetActive(active);
            if (active)
            {
                remotePlayer.localPosition = peer.RemotePosition;
                remotePlayer.localRotation = Quaternion.Euler(0, peer.RemoteYaw, 0);
            }
            Refresh();
        }

        private void MoveLocal()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || address.isFocused)
                return;
            var direction = new Vector3(
                (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0), 0,
                (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0));
            if (direction.sqrMagnitude == 0)
                return;
            Vector3 position = localPlayer.localPosition + direction.normalized * (4f * Time.unscaledDeltaTime);
            position.x = Mathf.Clamp(position.x, -6.3f, 6.3f);
            position.z = Mathf.Clamp(position.z, -6.3f, 6.3f);
            localPlayer.localPosition = position;
            localPlayer.localRotation = Quaternion.LookRotation(direction);
        }

        private bool HasRecentPacket() => peer != null && peer.Received > 0 && Time.unscaledTime - peer.LastReception < 2.5f;

        private void Refresh()
        {
            if (peer == null)
            {
                stats.text = error ?? "Обмен остановлен.";
                return;
            }
            string status = error ?? (HasRecentPacket() ? "Пакеты поступают" :
                peer.Received > 0 ? "Тайм-аут. Ожидание пакетов…" : "Ожидание первого пакета…");
            string coordinates = peer.Received == 0 ? "—" : $"{peer.RemotePosition.x:F2} · {peer.RemotePosition.y:F2} · {peer.RemotePosition.z:F2}";
            stats.text = $"Локальный: {(isA ? "A" : "B")}   Удалённый: {(isA ? "B" : "A")}\n" +
                $"IPv4 {peer.Address}  ·  Порт {peer.LocalPort}\n{status}\n" +
                $"Отправлено: {peer.Sent}   Получено: {peer.Received}\nКоординаты: {coordinates}";
        }

        public void Stop()
        {
            peer?.Dispose();
            peer = null;
            wasActive = false;
            error = null;
            remotePlayer.gameObject.SetActive(false);
            Refresh();
        }

        public void MainMenu() => SceneFlow.Load("MainMenu");
        private void OnDestroy() => peer?.Dispose();
    }

    public static class NetworkLaunch
    {
        public static string Role { get; } = FindRole(System.Environment.GetCommandLineArgs());

        private static string FindRole(string[] arguments)
        {
            foreach (string argument in arguments)
            {
                if (argument == "-peer-a")
                    return "A";
                if (argument == "-peer-b")
                    return "B";
            }
            return null;
        }
    }
}
