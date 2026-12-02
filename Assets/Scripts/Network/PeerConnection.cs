using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

namespace CoreEscape
{
    [Serializable]
    public sealed class PeerPacket
    {
        public string player;
        public string session;
        public int sequence;
        public float x, y, z, yaw;
    }

    public sealed class PeerConnection : IDisposable
    {
        private readonly UdpClient socket;
        private readonly string localPlayer;
        private readonly string remotePlayer;
        private readonly string session = Guid.NewGuid().ToString("N");
        private readonly PeerPacket outgoing = new PeerPacket();
        private readonly PeerPacket incoming = new PeerPacket();
        private readonly IPEndPoint source = new IPEndPoint(IPAddress.Any, 0);
        private string remoteSession;
        private int lastSequence;
        private int nextSequence;

        public PeerConnection(IPAddress address, bool isA)
        {
            LocalPort = isA ? 7777 : 7778;
            Address = address;
            localPlayer = isA ? "A" : "B";
            remotePlayer = isA ? "B" : "A";
            var localAddress = IPAddress.IsLoopback(address) ? IPAddress.Loopback : IPAddress.Any;
            socket = new UdpClient(new IPEndPoint(localAddress, LocalPort));
            try
            {
                socket.Connect(address, isA ? 7778 : 7777);
                socket.Client.Blocking = false;
            }
            catch
            {
                socket.Dispose();
                throw;
            }
        }

        public IPAddress Address { get; }
        public int LocalPort { get; }
        public int Sent { get; private set; }
        public int Received { get; private set; }
        public Vector3 RemotePosition { get; private set; }
        public float RemoteYaw { get; private set; }
        public float LastReception { get; private set; } = -1;

        public void Send(Vector3 position, float yaw)
        {
            outgoing.player = localPlayer;
            outgoing.session = session;
            outgoing.sequence = ++nextSequence;
            outgoing.x = position.x;
            outgoing.y = position.y;
            outgoing.z = position.z;
            outgoing.yaw = yaw;
            byte[] data = Encoding.UTF8.GetBytes(JsonUtility.ToJson(outgoing));
            socket.Send(data, data.Length);
            Sent++;
        }

        public void Poll(float now)
        {
            // Лимит сохраняет плавность кадров даже при накоплении пакетов.
            IPEndPoint endpoint = source;
            for (int i = 0; i < 32 && socket.Client.Poll(0, SelectMode.SelectRead); i++)
            {
                byte[] data = socket.Receive(ref endpoint);
                if (data.Length == 0 || data.Length > 512 || !Decode(data))
                    continue;

                if (incoming.session == remoteSession && incoming.sequence <= lastSequence)
                    continue;
                if (remoteSession != null && incoming.session != remoteSession && now - LastReception < 2.5f)
                    continue;

                remoteSession = incoming.session;
                lastSequence = incoming.sequence;
                RemotePosition = new Vector3(incoming.x, incoming.y, incoming.z);
                RemoteYaw = incoming.yaw;
                LastReception = now;
                Received++;
            }
        }

        private bool Decode(byte[] data)
        {
            incoming.player = incoming.session = null;
            incoming.sequence = 0;
            incoming.x = incoming.y = incoming.z = incoming.yaw = float.NaN;
            try
            {
                JsonUtility.FromJsonOverwrite(Encoding.UTF8.GetString(data), incoming);
            }
            catch (ArgumentException)
            {
                return false;
            }
            return incoming.player == remotePlayer && Guid.TryParseExact(incoming.session, "N", out _) &&
                incoming.sequence > 0 && Mathf.Abs(incoming.x) <= 7 && Mathf.Abs(incoming.z) <= 7 &&
                Mathf.Abs(incoming.y) <= 1 && incoming.yaw >= 0 && incoming.yaw <= 360;
        }

        public void Dispose() => socket.Dispose();
    }
}
