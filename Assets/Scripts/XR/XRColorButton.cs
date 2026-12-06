using UnityEngine;

namespace CoreEscape
{
    public sealed class XRColorButton : MonoBehaviour
    {
        [SerializeField] private Renderer targetRenderer;
        [SerializeField] private Material activeMaterial;
        private Material normalMaterial;
        private bool active;

        private void Awake() => normalMaterial = targetRenderer.sharedMaterial;

        public void ChangeColor()
        {
            active = !active;
            targetRenderer.sharedMaterial = active ? activeMaterial : normalMaterial;
        }
    }
}
