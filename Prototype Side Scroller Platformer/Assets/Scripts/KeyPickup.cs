using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    [SerializeField] private string keyId = "FrontDoor";
    [SerializeField] private int slot = 0;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();
        if (inventory == null) return;

        Sprite icon = GetComponent<SpriteRenderer>().sprite;
        if (!inventory.AddItem(keyId, icon, slot)) return;

        collected = true;
        Destroy(gameObject);
    }
}