using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int baseHealth = 5;

    private PlayerStats stats;
    private int currentHealth;

    private int MaxHealth => baseHealth + stats.MaxHealthBonus;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        currentHealth = MaxHealth;
    }

    public void TakeDamage(int damage)
    {
        damage = Mathf.Max(1, damage - stats.Armour); // armour reduces it, never below 1
        currentHealth -= damage;
        Debug.Log("Health: " + currentHealth + "/" + MaxHealth);

        if (currentHealth <= 0) Die();
    }

    private void Die()
    {
        Debug.Log("Player died");
        // later: reload the scene to start a new run
    }
}