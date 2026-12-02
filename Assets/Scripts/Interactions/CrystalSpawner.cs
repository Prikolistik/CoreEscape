using UnityEngine;

namespace CoreEscape
{
    public sealed class CrystalSpawner : MonoBehaviour
    {
        [SerializeField] private Crystal crystalPrefab;
        [SerializeField] private Transform[] spawnPoints;
        public int Capacity => spawnPoints.Length;

        public void Spawn(int count, GameManager game)
        {
            // Перемешиваем первые count позиций. Одна точка используется один раз.
            var available = (Transform[])spawnPoints.Clone();
            for (int i = 0; i < count; i++)
            {
                int chosen = Random.Range(i, available.Length);
                (available[i], available[chosen]) = (available[chosen], available[i]);
                Crystal crystal = Instantiate(crystalPrefab, available[i].position, Quaternion.identity, transform);
                crystal.SetGame(game);
            }
        }
    }
}
