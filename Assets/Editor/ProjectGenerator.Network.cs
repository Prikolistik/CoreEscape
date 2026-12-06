using Mirror;
using kcp2k;
using UnityEngine;

namespace CoreEscape
{
    public static partial class ProjectGenerator
    {
        private static void MakeNetwork()
        {
            NewScene();
            Lighting();
            var room = Node("NetworkRoom").transform;
            Block("Floor", room, new Vector3(0, -0.15f, 0), new Vector3(14, 0.3f, 14), floor);
            for (int i = -6; i <= 6; i += 2)
            {
                Block("GridX", room, new Vector3(i, 0.002f, 0), new Vector3(0.026f, 0.004f, 13.95f), metal, false);
                Block("GridZ", room, new Vector3(0, 0.002f, i), new Vector3(13.95f, 0.004f, 0.026f), metal, false);
            }
            Block("North", room, new Vector3(0, 1.65f, 7), new Vector3(14, 3.3f, 0.24f), wall);
            Block("South", room, new Vector3(0, 1.65f, -7), new Vector3(14, 3.3f, 0.24f), wall);
            Block("West", room, new Vector3(-7, 1.65f, 0), new Vector3(0.24f, 3.3f, 14), wall);
            Block("East", room, new Vector3(7, 1.65f, 0), new Vector3(0.24f, 3.3f, 14), wall);
            Block("BarrierWest", room, new Vector3(-4, 0.45f, 2), new Vector3(1.7f, 0.9f, 0.6f), metal);
            Block("BarrierEast", room, new Vector3(4, 0.45f, 2), new Vector3(1.7f, 0.9f, 0.6f), metal);

            var points = Node("SpawnPoints").transform;
            for (int i = 0; i < 3; i++)
                Node($"SpawnPoint_{i + 1:00}", points, new Vector3((i - 1) * 2.4f, 0.06f, -1.6f))
                    .AddComponent<NetworkStartPosition>();

            var holder = Node("NetworkManager");
            var transport = holder.AddComponent<KcpTransport>();
            var manager = holder.AddComponent<NetworkManager>();
            manager.transport = transport;
            manager.dontDestroyOnLoad = false;
            manager.networkAddress = "127.0.0.1";
            manager.playerSpawnMethod = PlayerSpawnMethod.RoundRobin;
            manager.playerPrefab = MakeNetworkPlayer();
            holder.AddComponent<NetworkManagerHUD>();
            holder.AddComponent<MultiplayerPanel>();
            SaveScene("Multiplayer_01");
        }

        private static GameObject MakeNetworkPlayer()
        {
            var player = Robot("NetworkPlayer", crystal);
            player.layer = ActorLayer;
            DetailEnemy(player.transform);
            var capsule = player.AddComponent<CapsuleCollider>();
            capsule.center = Vector3.up * 0.55f;
            capsule.height = 1.1f;
            capsule.radius = 0.38f;
            var body = player.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            player.AddComponent<NetworkIdentity>();
            var sync = player.AddComponent<NetworkTransformUnreliable>();
            sync.syncDirection = SyncDirection.ClientToServer;
            sync.syncScale = false;
            var camera = CameraAt(player.transform, new Vector3(0, 2.25f, -2.35f), Quaternion.Euler(13, 0, 0));
            camera.name = "PlayerCamera";
            camera.gameObject.SetActive(false);
            Set(player.AddComponent<NetworkPlayerController>(), "playerCamera", camera.gameObject);
            SavePrefab(player);
            return LoadPrefab("NetworkPlayer");
        }
    }
}
