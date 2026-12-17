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
            
            return false;
        }

        items.Add(itemId);
        icons[slot].sprite = icon;
        icons[slot].enabled = true;
       
        return true;
    }

    public bool HasKey(string itemId) => items.Contains(itemId);
}