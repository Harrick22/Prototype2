using TMPro;
using UnityEngine;

public class StatsDisplay : MonoBehaviour
{
    [SerializeField] private PlayerStats stats;

    [Header("Pickups this run")]
    [SerializeField] private TMP_Text speedText;
    [SerializeField] private TMP_Text jumpText;
    [SerializeField] private TMP_Text damageText;
    [SerializeField] private TMP_Text armourText;
    [SerializeField] private TMP_Text healthText;

    [Header("Permanent (shop)")]
    [SerializeField] private TMP_Text permanentSpeedText;
    [SerializeField] private TMP_Text permanentJumpText;

    private void OnEnable()
    {
        Refresh(); // updates every time the panel opens
    }

    public void Refresh()
    {
        if (stats == null) return;

        if (speedText != null) speedText.text = "Speed: +" + Percent(stats.RunSpeedBonus) + "%";
        if (jumpText != null) jumpText.text = "Jump: +" + Percent(stats.RunJumpBonus) + "%";
        if (damageText != null) damageText.text = "Damage: +" + Percent(stats.DamageMultiplier - 1f) + "%";
        if (armourText != null) armourText.text = "Armour: " + stats.Armour;
        if (healthText != null) healthText.text = "Max health: +" + stats.MaxHealthBonus;

        if (permanentSpeedText != null) permanentSpeedText.text = "Permanent speed: +" + Percent(stats.PermanentSpeedBonus) + "%";
        if (permanentJumpText != null) permanentJumpText.text = "Permanent jump: +" + Percent(stats.PermanentJumpBonus) + "%";
    }

    private static int Percent(float bonus)
    {
        return Mathf.RoundToInt(bonus * 100f);
    }
}