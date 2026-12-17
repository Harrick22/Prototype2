using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    private float permanentSpeed;
    private float permanentJump;
    private float runSpeed;
    private float runJump;

    public float SpeedMultiplier => 1f + permanentSpeed + runSpeed;
    public float JumpMultiplier => 1f + permanentJump + runJump;

    // read by the stats screen
    public float PermanentSpeedBonus => permanentSpeed;
    public float PermanentJumpBonus => permanentJump;
    public float RunSpeedBonus => runSpeed;
    public float RunJumpBonus => runJump;

    public float DamageMultiplier { get; private set; } = 1f;
    public int Armour { get; private set; }
    public int MaxHealthBonus { get; private set; }

    public readonly List<PowerUpData> Collected = new List<PowerUpData>();

    private void Awake()
    {
        RefreshPermanent();
    }

    // Reads the saved shop upgrades. The shop calls this after a purchase.
    public void RefreshPermanent()
    {
        permanentSpeed = PermanentUpgrades.GetBonus(PowerUpType.Speed);
        permanentJump = PermanentUpgrades.GetBonus(PowerUpType.JumpHeight);
    }

    public void Apply(PowerUpData p)
    {
        Collected.Add(p);

        switch (p.type)
        {
            case PowerUpType.Speed: runSpeed += p.amount; break;
            case PowerUpType.JumpHeight: runJump += p.amount; break;
            case PowerUpType.Damage: DamageMultiplier += p.amount; break;
            case PowerUpType.Armour: Armour += Mathf.RoundToInt(p.amount); break;
            case PowerUpType.MaxHealth: MaxHealthBonus += Mathf.RoundToInt(p.amount); break;
        }
    }
}