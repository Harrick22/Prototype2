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
    [SerializeField] private float comfortRange = 3f;         
    [SerializeField] private float maxHeightDifference = 8f;  

    private readonly List<Chunk> chunks = new List<Chunk>();
    private Transform lastEnd;
    private float baseY;
    private bool warned;

    private void Start()
    {
        if (startChunk == null || startChunk.endPoint == null)
        {
            
            enabled = false;
            return;
        }

        chunks.Add(startChunk);
        lastEnd = startChunk.endPoint;
        baseY = lastEnd.position.y; 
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
            
            return false;
        }

        if (prefab.Width < 1f)
        {
            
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

        float offset = lastEnd.position.y - baseY;   

        List<Chunk> allowed = new List<Chunk>();     
        List<Chunk> steering = new List<Chunk>();    
        foreach (Chunk c in chunkPrefabs)
        {
            if (c == null || c.endPoint == null) continue;

            float newOffset = offset + c.HeightChange;
            if (Mathf.Abs(newOffset) <= maxHeightDifference) allowed.Add(c);
            if (Mathf.Abs(newOffset) < Mathf.Abs(offset)) steering.Add(c);
        }

        
        if (Mathf.Abs(offset) > comfortRange)
        {
            if (steering.Count > 0) return steering[Random.Range(0, steering.Count)];

            if (!warned)
            {
                
                warned = true;
            }
        }

        if (allowed.Count > 0) return allowed[Random.Range(0, allowed.Count)];

        
        List<Chunk> any = new List<Chunk>();
        foreach (Chunk c in chunkPrefabs)
        {
            if (c != null && c.endPoint != null) any.Add(c);
        }
        return any.Count == 0 ? null : any[Random.Range(0, any.Count)];
    }
}