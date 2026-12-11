using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private Image[] icons;

    private readonly HashSet<string> items = new HashSet<string>();

    public bool AddItem(string itemId, Sprite icon, int slot)
    {
        if (slot < 0 || slot >= icons.Length)
        {
            Debug.LogWarning("There is no slot " + slot + " for " + itemId);
            return false;
        }

        items.Add(itemId);
        icons[slot].sprite = icon;
        icons[slot].enabled = true;
        Debug.Log("Sprite: " + (icon != null ? icon.name : "NONE")
    + " | put into: " + icons[slot].name + " inside " + icons[slot].transform.parent.name
    + " | icon ticked: " + icons[slot].gameObject.activeSelf, icons[slot]);
        return true;
    }

    public bool HasKey(string itemId) => items.Contains(itemId);
}