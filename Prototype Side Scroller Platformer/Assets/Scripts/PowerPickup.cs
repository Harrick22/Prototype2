using UnityEngine;

public class PowerPickup : MonoBehaviour
{
    [SerializeField] private PowerUpData data;

    private bool collected;

    // Called by the spawner so one prefab can become any power-up.
    public void Setup(PowerUpData newData)
    {
        data = newData;
        GetComponent<SpriteRenderer>().sprite = data.icon;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || data == null) return;

        PlayerStats stats = other.GetComponentInParent<PlayerStats>();
        if (stats == null) return;

        PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();
        if (data.slot >= 0 && inventory != null)
        {
            if (!inventory.AddItem(data.id, data.icon, data.slot)) return;
        }

        collected = true;
        stats.Apply(data);
        Destroy(gameObject);
    }
}