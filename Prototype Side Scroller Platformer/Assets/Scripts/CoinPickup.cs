using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private int value = 1;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.GetComponentInParent<PlayerStats>() == null)
        {
            return;
        }

        collected = true;
        CoinWallet.Add(value);
        Destroy(gameObject);
    }
}