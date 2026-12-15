using UnityEngine;

public class Chunk : MonoBehaviour
{
    public Transform endPoint;                       // drag the EndPoint child in here
    public float HeightChange => endPoint.localPosition.y;
}
