using UnityEngine;

public class PowerUpSpawn : MonoBehaviour
{
    [SerializeField] private PowerPickup pickupPrefab;
    [SerializeField] private PowerUpData[] pool;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField, Range(0f, 1f)] private float spawnChance = 0.7f;

    private void Start()
    {
        Debug.Log(name + ": pool " + pool.Length + ", points " + spawnPoints.Length + ", prefab " + (pickupPrefab != null));

        if (pool.Length == 0 || pickupPrefab == null) return;

        foreach (Transform point in spawnPoints)
        {
            if (Random.value > spawnChance) continue;

            // 'transform' as the last argument makes the pickup a child of this spawner
            PowerPickup pickup = Instantiate(pickupPrefab, point.position, Quaternion.identity, transform);
            pickup.Setup(pool[Random.Range(0, pool.Length)]);
            Debug.Log("Spawned at " + point.position + ", sprite: " + pickup.GetComponent<SpriteRenderer>().sprite);
        }
    }
}