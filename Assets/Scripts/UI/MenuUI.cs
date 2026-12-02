using UnityEngine;
using UnityEngine.UI;

namespace CoreEscape
{
    public sealed class MenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject settings;
        [SerializeField] private GameObject xrInfo;
        [SerializeField] private Slider volume;
        [SerializeField] private Text resultTitle;
        [SerializeField] private Text resultDetails;

        private void Start()
        {
            if (resultTitle == null && NetworkLaunch.Role != null)
            {
                Network();
                return;
            }
            if (volume != null)
                volume.SetValueWithoutNotify(AudioListener.volume);
            if (resultTitle == null)
                return;

            if (GameSession.HasResult)
            {
                resultTitle.text = GameSession.Won ? "Эвакуация завершена" : "Эвакуация сорвалась";
                int seconds = Mathf.FloorToInt(GameSession.Seconds);
                resultDetails.text = $"Кристаллы  {GameSession.Crystals} / {GameSession.RequiredCrystals}\n" +
                    $"Здоровье  {GameSession.Health}\nВремя  {seconds / 60:00}:{seconds % 60:00}";
            }
            else
            {
                resultTitle.text = "Результаты";
                resultDetails.text = "Начните новую попытку.";
            }
        }

        public void Play() => SceneFlow.Load("Gameplay");
        public void Network() => SceneFlow.Load("NetworkDemo");
        public void MainMenu() => SceneFlow.Load("MainMenu");
        public void ShowSettings() => settings.SetActive(!settings.activeSelf);
        public void ShowXrInfo() => xrInfo.SetActive(!xrInfo.activeSelf);
        public void SetVolume(float amount) => AudioListener.volume = amount;
        public void Quit() => Application.Quit();
    }
}
