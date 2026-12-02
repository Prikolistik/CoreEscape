using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CoreEscape
{
    public static partial class ProjectGenerator
    {
        private static readonly Color Ink = new Color32(231, 240, 244, 255);
        private static readonly Color Muted = new Color32(168, 193, 205, 255);
        private static readonly Color Accent = new Color32(103, 207, 220, 255);
        private static readonly Color Panel = new Color32(19, 30, 39, 242);
        private static readonly Color ButtonFill = new Color32(41, 65, 77, 255);

        private static void MakeMenu()
        {
            NewScene();
            MenuBackdrop();
            Transform ui = CanvasRoot();
            RectTransform panel = Box(ui, "MainPanel", new Vector2(0, 0.5f), new Vector2(54, 0), new Vector2(404, 558), Panel,
                new Vector2(0, 0.5f));
            Label(panel, "Title", "CORE ESCAPE", new Vector2(0, 217), new Vector2(336, 50), 43, Accent);
            Label(panel, "Brief", "Соберите кристаллы и покиньте лабораторию.", new Vector2(0, 155), new Vector2(336, 58), 21, Muted);
            var menu = ui.gameObject.AddComponent<MenuUI>();
            MakeButton(panel, "Play", "Играть", new Vector2(0, 74), menu.Play, true);
            MakeButton(panel, "Network", "Сетевая демонстрация", new Vector2(0, 14), menu.Network);
            MakeButton(panel, "XR", "VR-режим", new Vector2(0, -46), menu.ShowXrInfo);
            MakeButton(panel, "Settings", "Настройки", new Vector2(0, -106), menu.ShowSettings);
            MakeButton(panel, "Quit", "Выход", new Vector2(0, -166), menu.Quit);

            var settings = Box(ui, "SettingsPanel", new Vector2(0.5f, 0.5f), new Vector2(164, -148), new Vector2(350, 220), Panel);
            Label(settings, "Title", "Настройки", new Vector2(0, 73), new Vector2(295, 38), 29, Ink);
            var volume = Volume(settings, 11, menu.SetVolume);
            MakeButton(settings, "Close", "Закрыть", new Vector2(0, -62), menu.ShowSettings, width: 276);
            Set(menu, "settings", settings.gameObject);
            Set(menu, "volume", volume);
            settings.gameObject.SetActive(false);

            var xr = Box(ui, "XRPanel", new Vector2(0.5f, 0.5f), new Vector2(185, 140), new Vector2(392, 211), Panel);
            Label(xr, "Title", "VR-режим", new Vector2(0, 70), new Vector2(330, 36), 28, Ink);
            Label(xr, "Hint", "Запустите отдельную сборку CORE ESCAPE XR из папки Builds/XR.", new Vector2(0, 6), new Vector2(330, 65), 21, Muted);
            MakeButton(xr, "Close", "Закрыть", new Vector2(0, -67), menu.ShowXrInfo, width: 276);
            Set(menu, "xrInfo", xr.gameObject);
            xr.gameObject.SetActive(false);
            SaveScene("MainMenu");
        }

        private static void MakeResults()
        {
            NewScene();
            MenuBackdrop();
            Transform ui = CanvasRoot();
            RectTransform panel = Box(ui, "ResultsPanel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(530, 420), Panel);
            Text title = Label(panel, "Title", "Результаты", new Vector2(0, 142), new Vector2(482, 54), 38, Accent);
            Text details = Label(panel, "Details", "", new Vector2(0, 37), new Vector2(322, 128), 25, Ink);
            var menu = ui.gameObject.AddComponent<MenuUI>();
            Set(menu, "resultTitle", title);
            Set(menu, "resultDetails", details);
            MakeButton(panel, "Retry", "Начать заново", new Vector2(0, -73), menu.Play, true);
            MakeButton(panel, "Menu", "Главное меню", new Vector2(0, -137), menu.MainMenu);
            SaveScene("Results");
        }

        private static void MenuBackdrop()
        {
            Lighting();
            var room = Node("DisplayBay").transform;
            Block("BackdropFloor", room, new Vector3(0, -0.15f, 0), new Vector3(23, 0.3f, 21), floor);
            Block("BackdropWall", room, new Vector3(0, 2.85f, 6.1f), new Vector3(23, 5.7f, 0.45f), wall);
            for (int i = 0; i < 10; i++)
            {
                float x = -10 + 2.2f * i;
                Block("Column", room, new Vector3(x, 2.68f, 5.77f), new Vector3(0.21f, 5.35f, 0.33f), dark);
                Block("WallLamp", room, new Vector3(x + 0.35f, 3.93f, 5.57f), new Vector3(0.07f, 1.27f, 0.055f), lightStrip, false);
            }
            Block("ExhibitStand", room, new Vector3(3.9f, 0.47f, 1), new Vector3(2.82f, 0.94f, 2.8f), dark);
            Block("ExhibitRim", room, new Vector3(3.9f, 0.94f, 1), new Vector3(2.6f, 0.08f, 2.58f), metal);
            GameObject display = Gem("DisplayCrystal");
            display.transform.SetParent(room, false);
            display.transform.position = new Vector3(3.9f, 2.08f, 1f);
            display.transform.localScale = Vector3.one * 2.2f;
            display.transform.rotation = Quaternion.Euler(12, 14, -17);
            var spotlight = Node("DisplayLight", room, new Vector3(3.5f, 3.1f, 0.5f)).AddComponent<Light>();
            spotlight.type = LightType.Point;
            spotlight.range = 5.1f;
            spotlight.color = Accent;
            spotlight.intensity = 2.3f;
            CameraAt(null, new Vector3(-1.9f, 2.65f, -8.8f), Quaternion.Euler(6.5f, 10f, 0));
        }

        private static GameUI MakeHud()
        {
            Transform ui = CanvasRoot();
            var hud = Box(ui, "HUD", new Vector2(0, 1), new Vector2(24, -23), new Vector2(320, 104), Panel, new Vector2(0, 1));
            Text health = Label(hud, "Health", "Здоровье  100 / 100", new Vector2(0, 31), new Vector2(282, 29), 22, Ink, TextAnchor.MiddleLeft);
            var bar = Box(hud, "HealthBar", new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(282, 7), ButtonFill);
            Image fill = Box(bar, "Fill", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(282, 7), Accent).GetComponent<Image>();
            fill.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/UISprite.psd");
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            Text crystals = Label(hud, "Crystals", "Кристаллы  0 / 5", new Vector2(0, -21), new Vector2(282, 28), 21, Accent, TextAnchor.MiddleLeft);
            var hint = Box(ui, "Mission", new Vector2(0.5f, 0), new Vector2(0, 54), new Vector2(541, 46), Panel);
            Text objective = Label(hint, "Objective", "", Vector2.zero, new Vector2(510, 41), 20, Ink);
            Label(ui, "Crosshair", "+", Vector2.zero, new Vector2(40, 35), 24, new Color(1, 1, 1, 0.65f));
            var pause = Box(ui, "PauseOverlay", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(400, 440), Panel);
            var gameUi = ui.gameObject.AddComponent<GameUI>();
            Label(pause, "Title", "Пауза", new Vector2(0, 164), new Vector2(330, 52), 38, Accent);
            MakeButton(pause, "Resume", "Продолжить", new Vector2(0, 90), gameUi.Resume, true);
            MakeButton(pause, "Restart", "Начать заново", new Vector2(0, 30), gameUi.Restart);
            MakeButton(pause, "Menu", "Главное меню", new Vector2(0, -30), gameUi.MainMenu);
            Set(gameUi, "healthText", health);
            Set(gameUi, "healthFill", fill);
            Set(gameUi, "crystalText", crystals);
            Set(gameUi, "objective", objective);
            Set(gameUi, "pausePanel", pause.gameObject);
            Set(gameUi, "volume", Volume(pause, -126, gameUi.SetVolume));
            pause.gameObject.SetActive(false);
            return gameUi;
        }

        private static Transform CanvasRoot()
        {
            var root = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var input = events.GetComponent<InputSystemUIInputModule>();
            if (input.actionsAsset == null)
                input.AssignDefaultActions();
            return root.transform;
        }

        private static RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size,
            Vector2? pivot = null)
        {
            var item = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            item.SetParent(parent, false);
            item.anchorMin = item.anchorMax = anchor;
            item.pivot = pivot ?? new Vector2(0.5f, 0.5f);
            item.anchoredPosition = position;
            item.sizeDelta = size;
            return item;
        }

        private static RectTransform Box(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size,
            Color color, Vector2? pivot = null)
        {
            RectTransform rect = Rect(parent, name, anchor, position, size, pivot);
            rect.gameObject.AddComponent<Image>().color = color;
            return rect;
        }

        private static Text Label(Transform parent, string name, string content, Vector2 position, Vector2 size, int fontSize,
            Color color, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            var text = Rect(parent, name, new Vector2(0.5f, 0.5f), position, size).gameObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.color = color;
            text.text = content;
            text.alignment = alignment;
            text.raycastTarget = false;
            return text;
        }

        private static Button MakeButton(Transform parent, string name, string title, Vector2 position, UnityAction press,
            bool primary = false, float width = 324)
        {
            RectTransform rect = Box(parent, name, new Vector2(0.5f, 0.5f), position, new Vector2(width, 49), primary ? Accent : ButtonFill);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = rect.GetComponent<Image>();
            var colors = button.colors;
            colors.highlightedColor = new Color(0.8f, 1f, 1f);
            colors.pressedColor = new Color(0.66f, 0.86f, 0.91f);
            button.colors = colors;
            Label(rect, "Label", title, Vector2.zero, new Vector2(width - 13, 44), 21, primary ? Panel : Ink);
            UnityEventTools.AddPersistentListener(button.onClick, press);
            return button;
        }

        private static Slider Volume(Transform parent, float y, UnityAction<float> changed)
        {
            Label(parent, "VolumeLabel", "Громкость", new Vector2(0, y + 23), new Vector2(276, 26), 20, Muted);
            var root = Rect(parent, "Volume", new Vector2(0.5f, 0.5f), new Vector2(0, y - 9), new Vector2(264, 28));
            Box(root, "Track", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(264, 7), ButtonFill);
            var range = Rect(root, "HandleRange", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(250, 28));
            var handle = Box(range, "Handle", new Vector2(1f, 0.5f), Vector2.zero, new Vector2(15, 23), Accent);
            var slider = root.gameObject.AddComponent<Slider>();
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.handleRect = handle;
            slider.value = 1f;
            UnityEventTools.AddPersistentListener(slider.onValueChanged, changed);
            return slider;
        }

        private static InputField MakeInput(Transform parent, string name, string value, Vector2 position, float width)
        {
            var bg = Box(parent, name, new Vector2(0.5f, 0.5f), position, new Vector2(width, 39), ButtonFill);
            var field = bg.gameObject.AddComponent<InputField>();
            field.targetGraphic = bg.GetComponent<Image>();
            field.textComponent = Label(bg, "Text", "", Vector2.zero, new Vector2(width - 17, 36), 20, Ink, TextAnchor.MiddleLeft);
            field.characterLimit = 15;
            field.text = value;
            return field;
        }

        private static void WallSign(Transform parent, string title, Vector3 position, float width, float height)
        {
            Block("Sign", parent, position + Vector3.forward * 0.01f, new Vector3(width, height + 0.07f, 0.045f), dark, false);
            RectTransform rect = WorldCanvas(parent, "SignLabel", position - Vector3.forward * 0.03f, width, height);
            Label(rect, "Text", title, Vector2.zero, rect.sizeDelta, 32, Ink);
        }

        private static RectTransform WorldCanvas(Transform parent, string name, Vector3 position, float width, float height)
        {
            var panel = new GameObject(name, typeof(RectTransform), typeof(Canvas));
            var rect = panel.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.localPosition = position;
            rect.localScale = Vector3.one * 0.008f;
            rect.sizeDelta = new Vector2(width, height) / 0.008f;
            panel.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            return rect;
        }
    }
}
