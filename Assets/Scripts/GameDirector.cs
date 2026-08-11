using UnityEngine;

// Global enum to track the current operational loop of your application
public enum PlayState
{
    Playing,
    Dead
}

public class GameDirector : MonoBehaviour
{
    // Global static reference so your Spawner can check the state from anywhere
    public static GameDirector Instance { get; private set; }

    [Header("Current Status")]
    public PlayState CurrentState = PlayState.Playing;

    private void Awake()
    {
        // Simple singleton setup
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Call this function from your player health script when health drops to 0
    public void SetPlayerDead()
    {
        CurrentState = PlayState.Dead;
        Debug.Log("Game Over: The Player has died. Stopping all horde activity.");
    }
}