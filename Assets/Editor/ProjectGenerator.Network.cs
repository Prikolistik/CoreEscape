using UnityEngine;

namespace CoreEscape
{
    public static partial class ProjectGenerator
    {
        private static void MakeNetwork()
        {
            NewScene();
            Lighting();
            var room = Node("NetworkRoom", null, new Vector3(3.55f, 0, 0)).transform;
            Block("Floor", room, new Vector3(0, -0.15f, 0), new Vector3(14, 0.3f, 14), floor);
            for (int i = -6; i <= 6; i += 2)
            {
                Block("GridX", room, new Vector3(i, 0.002f, 0), new Vector3(0.026f, 0.004f, 13.95f), metal, false);
                Block("GridZ", room, new Vector3(0, 0.002f, i), new Vector3(13.95f, 0.004f, 0.026f), metal, false);
            }
            Block("North", room, new Vector3(0, 0.36f, 7), new Vector3(14, 0.72f, 0.24f), wall);
            Block("South", room, new Vector3(0, 0.36f, -7), new Vector3(14, 0.72f, 0.24f), wall);
            Block("West", room, new Vector3(-7, 0.36f, 0), new Vector3(0.24f, 0.72f, 14), wall);
            Block("East", room, new Vector3(7, 0.36f, 0), new Vector3(0.24f, 0.72f, 14), wall);
            Camera camera = CameraAt(null, new Vector3(0, 15, -12), Quaternion.Euler(60, 0, 0));
            camera.orthographic = true;
            camera.orthographicSize = 10.1f;
            // Общий корень задаёт сдвиг комнаты на экране. В пакетах храним координаты комнаты.
            var local = Robot("LocalPlayer", green);
            local.transform.SetParent(room, false);
            local.transform.localPosition = new Vector3(-1.7f, 0, 0);
            var remote = Instance("RemotePlayer", new Vector3(1.7f, 0, 0), room);
            remote.SetActive(false);

            Transform ui = CanvasRoot();
            var panel = Box(ui, "NetworkPanel", new Vector2(0, 0.5f), new Vector2(32, 0), new Vector2(387, 558), Panel,
                new Vector2(0, 0.5f));
            var demo = Node("NetworkDemo").AddComponent<NetworkDemo>();
            Label(panel, "Title", "Прямой UDP-обмен", new Vector2(0, 235), new Vector2(338, 42), 31, Accent);
            Label(panel, "Help", "Выберите A и B в двух окнах.\nДвигайте своего робота клавишами WASD.", new Vector2(0, 179),
                new Vector2(339, 65), 18, Muted);
            Label(panel, "AddressLabel", "IPv4 второго клиента", new Vector2(0, 125), new Vector2(313, 24), 18, Ink);
            var ip = MakeInput(panel, "Address", "127.0.0.1", new Vector2(0, 88), 312);
            MakeButton(panel, "ConnectA", "A · 7777", new Vector2(-81, 35), demo.ConnectA, true, 146);
            MakeButton(panel, "ConnectB", "B · 7778", new Vector2(81, 35), demo.ConnectB, width: 146);
            var stats = Label(panel, "Stats", "", new Vector2(0, -71), new Vector2(330, 134), 18, Ink, TextAnchor.UpperLeft);
            MakeButton(panel, "Stop", "Остановить", new Vector2(0, -161), demo.Stop, width: 312);
            MakeButton(panel, "Menu", "Главное меню", new Vector2(0, -224), demo.MainMenu, width: 312);
            Set(demo, "localPlayer", local.transform);
            Set(demo, "remotePlayer", remote.transform);
            Set(demo, "address", ip);
            Set(demo, "stats", stats);
            SaveScene("NetworkDemo");
        }
    }
}
