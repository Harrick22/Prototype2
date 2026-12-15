using System.Collections;
using UnityEngine;

public class PlayerBoost : MonoBehaviour
{
    public float Multiplier { get; private set; } = 1f;
    private Coroutine current;

    public void Boost(float amount, float seconds)
    {
        if (current != null) StopCoroutine(current); // restart, don't stack
        current = StartCoroutine(Run(amount, seconds));
    }

    private IEnumerator Run(float amount, float seconds)
    {
        Multiplier = amount;
        yield return new WaitForSeconds(seconds);
        Multiplier = 1f;
    }
}