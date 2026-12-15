using TMPro;
using UnityEngine;

public class StatsDisplay : MonoBehaviour
{
    [SerializeField] private PlayerStats stats;

    [SerializeField] private TMP_Text speedText;
    [SerializeField] private TMP_Text jumpText;
    [SerializeField] private TMP_Text damageText;
    [SerializeField] private TMP_Text armourText;
    [SerializeField] private TMP_Text healthText;

    private void OnEnable()
    {
        Refresh(); // updates every time the panel opens
    }

    public void Refresh()
    {
        if (stats == null) return;

        if (speedText != null) speedText.text = "Speed: +" + Percent(stats.SpeedMultiplier) + "%";
        if (jumpText != null) jumpText.text = "Jump: +" + Percent(stats.JumpMultiplier) + "%";
        if (damageText != null) damageText.text = "Damage: +" + Percent(stats.DamageMultiplier) + "%";
        if (armourText != null) armourText.text = "Armour: " + stats.Armour;
        if (healthText != null) healthText.text = "Max health: +" + stats.MaxHealthBonus;
    }

    private static int Percent(float multiplier)
    {
        return Mathf.RoundToInt((multiplier - 1f) * 100f);
    }
}