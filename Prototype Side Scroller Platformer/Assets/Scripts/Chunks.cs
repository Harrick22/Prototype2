using UnityEngine;

public class Chunk : MonoBehaviour
{
    public Transform endPoint;   // drag the EndPoint child in here

    // how much this chunk climbs (+) or drops (-), measured from the chunk's root
    public float HeightChange => endPoint.position.y - transform.position.y;

    // how wide the chunk is, measured the same way
    public float Width => endPoint.position.x - transform.position.x;
}