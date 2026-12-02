using UnityEngine;

namespace CoreEscape
{
    public sealed class ExitZone : MonoBehaviour
    {
        [SerializeField] private GameManager game;

        private void OnTriggerStay(Collider other)
        {
            if (other.TryGetComponent<PlayerController>(out _))
                game.TryExit();
        }
    }
}
