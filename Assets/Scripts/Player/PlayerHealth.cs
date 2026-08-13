using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 1000;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
        if (GameUI.Instance != null) GameUI.Instance.UpdateHealthDisplay(currentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (GameDirector.Instance != null && GameDirector.Instance.CurrentState != GameState.Spawning)
            return;

        currentHealth -= amount;
        Debug.Log($"<color=red>Player Hit!</color> Lost {amount} HP. Remaining Health: {currentHealth}/{maxHealth}");

        if (GameUI.Instance != null) GameUI.Instance.UpdateHealthDisplay(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        Debug.Log("<color=red><b>The player has fallen!</b></color>");

        if (GameDirector.Instance != null)
        {
            GameDirector.Instance.SetPlayerDead();
        }
    }
}
