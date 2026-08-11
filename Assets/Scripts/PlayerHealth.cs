using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    // This public method can be called by any enemy that hits the player
    public void TakeDamage(int amount)
    {
        // Don't take damage if the game is already over
        if (GameDirector.Instance != null && GameDirector.Instance.CurrentState == PlayState.Dead)
            return;

        currentHealth -= amount;
        Debug.Log($"Player took {amount} damage! Current Health: {currentHealth}");

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player has fallen!");

        // Notify the central game director state machine
        if (GameDirector.Instance != null)
        {
            GameDirector.Instance.SetPlayerDead();
        }
    }
}