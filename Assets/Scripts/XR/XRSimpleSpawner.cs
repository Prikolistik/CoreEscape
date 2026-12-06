using UnityEngine;

namespace CoreEscape
{
    public sealed class XRSimpleSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject spawnPrefab;
        [SerializeField] private Transform spawnPoint;
        private GameObject currentObject;

        public void SpawnObject()
        {
            if (currentObject != null)
                Destroy(currentObject);
            currentObject = Instantiate(spawnPrefab, spawnPoint.position, spawnPoint.rotation);
        }
    }
}
