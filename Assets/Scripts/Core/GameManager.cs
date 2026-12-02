using UnityEngine;
using UnityEngine.SceneManagement;

namespace CoreEscape
{
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField, Min(1)] private int requiredCrystals = 5;
        [SerializeField] private CrystalSpawner spawner;
        [SerializeField] private Health player;
        [SerializeField] private DoorController exitDoor;
        [SerializeField] private GameUI ui;
        private int target;
        private int collected;
        private float started;
        private bool ended;

        private void Start()
        {
            GameSession.Reset();
            started = Time.time;
            target = Mathf.Clamp(requiredCrystals, 1, spawner.Capacity);
            player.Changed += OnHealthChanged;
            spawner.Spawn(target, this);
            ui.SetHealth(player.Current, player.Maximum);
            ui.SetCrystals(collected, target);
            ui.SetPaused(false);
        }

        private void OnDestroy()
        {
            if (player != null)
                player.Changed -= OnHealthChanged;
        }

        public void CollectCrystal()
        {
            if (ended)
                return;

            collected++;
            ui.SetCrystals(collected, target);
            if (collected == target)
                exitDoor.Open();
        }

        public void TryExit()
        {
            if (exitDoor.IsOpen)
                Finish(true);
        }

        private void OnHealthChanged()
        {
            ui.SetHealth(player.Current, player.Maximum);
            if (player.Current == 0)
                Finish(false);
        }

        private void Finish(bool won)
        {
            if (ended)
                return;

            ended = true;
            GameSession.Complete(won, collected, target, player.Current, Time.time - started);
            SceneFlow.Load("Results");
        }
    }

    public static class SceneFlow
    {
        public static void Load(string scene)
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(scene);
        }
    }
}
