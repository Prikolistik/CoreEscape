using UnityEngine;

namespace CoreEscape
{
    public sealed class DoorController : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Renderer indicator;
        [SerializeField] private Material activeMaterial;
        [SerializeField] private AudioSource source;
        public bool IsOpen { get; private set; }

        public void Open()
        {
            if (IsOpen)
                return;

            IsOpen = true;
            animator.SetBool("Open", true);
            indicator.sharedMaterial = activeMaterial;
            source.Play();
        }
    }
}
