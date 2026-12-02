using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CoreEscape
{
    public sealed class GameUI : MonoBehaviour
    {
        [SerializeField] private Text healthText;
        [SerializeField] private Image healthFill;
        [SerializeField] private Text crystalText;
        [SerializeField] private Text objective;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Slider volume;
        private bool paused;

        private void Start() => volume.SetValueWithoutNotify(AudioListener.volume);

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                SetPaused(!paused);

            if (!paused && Cursor.lockState != CursorLockMode.Locked && Mouse.current != null &&
                Mouse.current.leftButton.wasPressedThisFrame)
                CaptureCursor();
        }

        public void SetHealth(int current, int maximum)
        {
            healthText.text = $"Здоровье  {current} / {maximum}";
            healthFill.fillAmount = (float)current / maximum;
        }

        public void SetCrystals(int count, int required)
        {
            crystalText.text = $"Кристаллы  {count} / {required}";
            objective.text = count >= required ? "Выход открыт. Следуйте к выходу." : "Соберите кристаллы и избегайте робота.";
        }

        public void SetPaused(bool value)
        {
            paused = value;
            pausePanel.SetActive(value);
            Time.timeScale = value ? 0f : 1f;
            if (value)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
                CaptureCursor();
        }

        private static void CaptureCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void Resume() => SetPaused(false);
        public void Restart() => SceneFlow.Load("Gameplay");
        public void MainMenu() => SceneFlow.Load("MainMenu");
        public void SetVolume(float value) => AudioListener.volume = value;
    }
}
