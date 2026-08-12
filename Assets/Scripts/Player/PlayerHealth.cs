using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 1000; // Updated to 1000 starting health points
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
        if (GameUI.Instance != null) GameUI.Instance.UpdateHealthDisplay(currentHealth, maxHealth);
    }

    // Public method that enemies call to deal damage
    public void TakeDamage(int amount)
    {
        // Safety: Do not take damage if the game is already in a non-playable state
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

        // Notify the Game Director to change the state to Waiting (Player Defeated)
        if (GameDirector.Instance != null)
        {
            GameDirector.Instance.SetPlayerDead();
        }
    }
}
