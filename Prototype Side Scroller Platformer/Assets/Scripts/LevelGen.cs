using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Chunk startChunk;
    [SerializeField] private Chunk[] chunkPrefabs;
    [SerializeField] private float spawnDistance = 30f;
    [SerializeField] private float deleteDistance = 40f;
    [SerializeField] private float minY = -10f;
    [SerializeField] private float maxY = 15f;

    private readonly List<Chunk> chunks = new List<Chunk>();
    private Transform lastEnd;

    private void Start()
    {
        if (startChunk == null || startChunk.endPoint == null)
        {
            Debug.LogError("Start Chunk is missing, or its End Point isn't set.");
            enabled = false;
            return;
        }

        chunks.Add(startChunk);
        lastEnd = startChunk.endPoint;
    }

    private void Update()
    {
        int spawnedThisFrame = 0;

        while (lastEnd.position.x - player.position.x < spawnDistance && spawnedThisFrame < 5)
        {
            if (!SpawnChunk())
            {
                enabled = false; // stop, so it doesn't keep erroring
                break;
            }
            spawnedThisFrame++;
        }

        if (chunks.Count > 1 && player.position.x - chunks[0].transform.position.x > deleteDistance)
        {
            Destroy(chunks[0].gameObject);
            chunks.RemoveAt(0);
        }
    }

    private bool SpawnChunk()
    {
        Chunk prefab = PickChunk();

        if (prefab == null || prefab.endPoint == null)
        {
            Debug.LogError("A chunk prefab has no End Point set.");
            return false;
        }

        if (prefab.endPoint.localPosition.x < 1f)
        {
            Debug.LogError(prefab.name + ": EndPoint must be to the RIGHT of the chunk's start (X greater than 1).");
            return false;
        }

        Chunk chunk = Instantiate(prefab, lastEnd.position, Quaternion.identity);
        chunks.Add(chunk);
        lastEnd = chunk.endPoint;
        return true;
    }

    private Chunk PickChunk()
    {
        if (chunkPrefabs == null || chunkPrefabs.Length == 0) return null;

        List<Chunk> valid = new List<Chunk>();
        foreach (Chunk c in chunkPrefabs)
        {
            if (c == null || c.endPoint == null) continue;
            float newY = lastEnd.position.y + c.HeightChange;
            if (newY >= minY && newY <= maxY) valid.Add(c);
        }

        if (valid.Count == 0)
        {
            foreach (Chunk c in chunkPrefabs)
            {
                if (c != null) valid.Add(c); // safety net
            }
        }

        return valid.Count == 0 ? null : valid[Random.Range(0, valid.Count)];
    }
}