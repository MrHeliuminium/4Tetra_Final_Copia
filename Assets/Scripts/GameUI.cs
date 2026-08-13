using UnityEngine;
using TMPro;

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

    public void UpdateHealthDisplay(int currentHealth, int maxHealth)
    {
        if (healthText != null)
        {
            healthText.text = $"HP: <color=red>{currentHealth}</color> / {maxHealth}";
        }
    }

    public void UpdateScoreDisplay(int currentKills, int targetKills)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Kills: <color=orange>{currentKills}</color> / {targetKills}";
        }
    }

    public void UpdateCountdownDisplay(string message)
    {
        if (countdownText != null)
        {
            countdownText.text = message;
        }
    }
}
