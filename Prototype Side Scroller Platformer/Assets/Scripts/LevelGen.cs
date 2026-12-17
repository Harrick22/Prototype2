using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Chunk startChunk;
    [SerializeField] private Chunk[] chunkPrefabs;
    [SerializeField] private float spawnDistance = 60f;
    [SerializeField] private float deleteDistance = 40f;

    [Header("Height control")]
    [SerializeField] private float comfortRange = 3f;         // drifts this far from the start height freely
    [SerializeField] private float maxHeightDifference = 8f;  // never goes further than this above or below it

    private readonly List<Chunk> chunks = new List<Chunk>();
    private Transform lastEnd;
    private float baseY;
    private bool warned;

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
        baseY = lastEnd.position.y; // the level tries to stay around this height
    }

    private void Update()
    {
        int spawnedThisFrame = 0;

        while (lastEnd.position.x - player.position.x < spawnDistance && spawnedThisFrame < 5)
        {
            if (!SpawnChunk())
            {
                enabled = false;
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

        if (prefab.Width < 1f)
        {
            Debug.LogError(prefab.name + ": EndPoint must be to the RIGHT of the chunk's start (X greater than 1).");
            return false;
        }

        Chunk chunk = Instantiate(prefab, lastEnd.position, Quaternion.identity);
        chunks.Add(chunk);
        lastEnd = chunk.endPoint;

        Debug.Log("Spawned " + chunk.name + " | change " + prefab.HeightChange + " | height from start " + (lastEnd.position.y - baseY));
        return true;
    }

    private Chunk PickChunk()
    {
        if (chunkPrefabs == null || chunkPrefabs.Length == 0) return null;

        float offset = lastEnd.position.y - baseY;   // how far above (+) or below (-) the start height

        List<Chunk> allowed = new List<Chunk>();     // stays inside the height limit
        List<Chunk> steering = new List<Chunk>();    // brings the level back toward the start height

        foreach (Chunk c in chunkPrefabs)
        {
            if (c == null || c.endPoint == null) continue;

            float newOffset = offset + c.HeightChange;
            if (Mathf.Abs(newOffset) <= maxHeightDifference) allowed.Add(c);
            if (Mathf.Abs(newOffset) < Mathf.Abs(offset)) steering.Add(c);
        }

        // Too far from the start height: only pick chunks that bring it back
        if (Mathf.Abs(offset) > comfortRange)
        {
            if (steering.Count > 0) return steering[Random.Range(0, steering.Count)];

            if (!warned)
            {
                Debug.LogWarning("The level has drifted away from its start height, but no chunk brings it back. Add chunks that climb (or drop) to match.");
                warned = true;
            }
        }

        if (allowed.Count > 0) return allowed[Random.Range(0, allowed.Count)];

        // Nothing fits at all: pick any chunk so the level doesn't stop
        List<Chunk> any = new List<Chunk>();
        foreach (Chunk c in chunkPrefabs)
        {
            if (c != null && c.endPoint != null) any.Add(c);
        }
        return any.Count == 0 ? null : any[Random.Range(0, any.Count)];
    }
}