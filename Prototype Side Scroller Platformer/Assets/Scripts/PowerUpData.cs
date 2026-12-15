using UnityEngine;

public enum PowerUpType { Speed, JumpHeight, Armour, Damage, MaxHealth }

[CreateAssetMenu(menuName = "Roguelike/Power Up")]
public class PowerUpData : ScriptableObject
{
    public string id = "SpeedBoots";
    public Sprite icon;
    public PowerUpType type;
    public float amount = 0.2f; // +20% for speed/jump/damage, +1 point for armour/max health
    public int slot = -1;       // inventory slot number, or -1 for no slot
}
