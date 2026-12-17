using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private int value = 1;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Coin touched by: " + other.name);

        if (collected) return;

        if (other.GetComponentInParent<PlayerStats>() == null)
        {
            Debug.Log("...but it has no PlayerStats on it or its parents, so it was ignored.");
            return;
        }

        collected = true;
        CoinWallet.Add(value);
        Destroy(gameObject);
    }
}