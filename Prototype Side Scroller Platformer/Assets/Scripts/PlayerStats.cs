using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public float SpeedMultiplier { get; private set; } = 1f;
    public float JumpMultiplier { get; private set; } = 1f;
    public float DamageMultiplier { get; private set; } = 1f;
    public int Armour { get; private set; }
    public int MaxHealthBonus { get; private set; }

    public readonly List<PowerUpData> Collected = new List<PowerUpData>();

    public void Apply(PowerUpData p)
    {
        Collected.Add(p);

        switch (p.type)
        {
            case PowerUpType.Speed: SpeedMultiplier = Mathf.Min(SpeedMultiplier + p.amount, 2f); break;
            case PowerUpType.JumpHeight: JumpMultiplier += p.amount; break;
            case PowerUpType.Damage: DamageMultiplier += p.amount; break;
            case PowerUpType.Armour: Armour += Mathf.RoundToInt(p.amount); break;
            case PowerUpType.MaxHealth: MaxHealthBonus += Mathf.RoundToInt(p.amount); break;
        }
    }
}