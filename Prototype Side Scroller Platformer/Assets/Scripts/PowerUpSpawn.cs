using UnityEngine;

public class PowerUpSpawn : MonoBehaviour
{
    [SerializeField] private PowerPickup pickupPrefab;
    [SerializeField] private PowerUpData[] pool;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField, Range(0f, 1f)] private float spawnChance = 0.7f;

    private void Start()
    {
        if (pool.Length == 0) return;

        foreach (Transform point in spawnPoints)
        {
            if (Random.value > spawnChance) continue; // some points stay empty

            PowerPickup pickup = Instantiate(pickupPrefab, point.position, Quaternion.identity);
            pickup.Setup(pool[Random.Range(0, pool.Length)]);
        }
    }
}