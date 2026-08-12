using UnityEngine;
using TMPro; // REQUIRED: Namespace used to control TextMeshPro components

public class GameUI : MonoBehaviour
{
    public static GameUI Instance { get; private set; }

    [Header("TextMeshPro Text Components")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI countdownText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Call this to update the health tracking interface text display
    public void UpdateHealthDisplay(int currentHealth, int maxHealth)
    {
        if (healthText != null)
        {
            healthText.text = $"HP: <color=red>{currentHealth}</color> / {maxHealth}";
        }
    }

    // Call this to update your objective kill progress
    public void UpdateScoreDisplay(int currentKills, int targetKills)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Kills: <color=orange>{currentKills}</color> / {targetKills}";
        }
    }

    // Call this to update or hide the countdown overlay panel string
    public void UpdateCountdownDisplay(string message)
    {
        if (countdownText != null)
        {
            countdownText.text = message;
        }
    }
}
