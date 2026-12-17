using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField, Range(0f, 1f)] private float spawnChance = 0.6f;
    [SerializeField] private int minCoins = 1;      // each point makes a short row of coins
    [SerializeField] private int maxCoins = 5;
    [SerializeField] private float spacing = 1f;    // gap between coins in the row

    private void Start()
    {
        if (coinPrefab == null) return;

        foreach (Transform point in spawnPoints)
        {
            if (Random.value > spawnChance) continue;

            int count = Random.Range(minCoins, maxCoins + 1);
            for (int i = 0; i < count; i++)
            {
                Vector3 position = point.position + point.right * (i * spacing);

                // 'transform' as the last argument parents the coin to this spawner,
                // so it's deleted along with the chunk
                Instantiate(coinPrefab, position, Quaternion.identity, transform);
            }
        }
    }
}
