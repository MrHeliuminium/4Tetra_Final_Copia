using System.Collections;
using UnityEngine;
// MANDATORY: This namespace allows us to interact with Unity's scene loading systems
using UnityEngine.SceneManagement;

public enum GameState
{
    Spawning,
    Waiting,
    Finished
}

public class GameDirector : MonoBehaviour
{
    public static GameDirector Instance { get; private set; }

    [Header("State Machine Management")]
    public GameState CurrentState = GameState.Spawning;

    [Header("Victory Conditions")]
    public int enemiesKilledToWin = 15;
    private int totalEnemiesKilled = 0;

    private bool isCountingDown = false;

    private void Awake()
    {
        // Setup Singleton architecture safely
        if (Instance == null)
        {
            Instance = this;
            // DONT destroy this object on scene reload if you want it to persist,
            // but since we want a complete fresh reset of ALL data, we let it reload naturally.
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Debug.Log($"<color=cyan>[STATE START]: Initialized Game state to {CurrentState}</color>");

        // Initial draw ticks on frame one layout entry
        if (GameUI.Instance != null)
        {
            GameUI.Instance.UpdateScoreDisplay(totalEnemiesKilled, enemiesKilledToWin);
            GameUI.Instance.UpdateCountdownDisplay(""); // Hidden initially
        }
    }

    private void Update()
    {
        switch (CurrentState)
        {
            case GameState.Spawning:
                CheckWinCondition();
                break;

            case GameState.Waiting:
                HandlePlayerDefeatLoop();
                break;

            case GameState.Finished:
                HandleVictoryLoop();
                break;
        }
    }

    public void RegisterEnemyKilled()
    {
        if (CurrentState != GameState.Spawning) return;

        totalEnemiesKilled++;

        // UPDATE SCORE TEXT ON THE CANVAS SCREEN
        if (GameUI.Instance != null) GameUI.Instance.UpdateScoreDisplay(totalEnemiesKilled, enemiesKilledToWin);

        if (totalEnemiesKilled >= enemiesKilledToWin)
        {
            TransitionToState(GameState.Finished);
        }
    }

    private void CheckWinCondition()
    {
        if (totalEnemiesKilled >= enemiesKilledToWin)
        {
            TransitionToState(GameState.Finished);
        }
    }

    public void SetPlayerDead()
    {
        if (CurrentState == GameState.Spawning)
        {
            TransitionToState(GameState.Waiting);
        }
    }

    public void TransitionToState(GameState newState)
    {
        CurrentState = newState;
        Debug.Log($"<color=cyan>[STATE START]: Switched to {newState} State</color>");

        switch (newState)
        {
            case GameState.Spawning:
                totalEnemiesKilled = 0;
                Time.timeScale = 1f;
                if (GameUI.Instance != null) GameUI.Instance.UpdateCountdownDisplay(""); // Hide text
                break;

            case GameState.Waiting:
                if (GameUI.Instance != null) GameUI.Instance.UpdateCountdownDisplay("<color=red>DEFEAT</color>\nPress 'R' to Restart");
                break;

            case GameState.Finished:
                if (GameUI.Instance != null) GameUI.Instance.UpdateCountdownDisplay("<color=green>VICTORY!</color>\nPress 'R' to Replay");
                break;
        }
    }

    private void HandlePlayerDefeatLoop()
    {
        if (Input.GetKeyDown(KeyCode.R) && !isCountingDown)
        {
            StartCoroutine(ResetWithCountdownRoutine());
        }
    }

    private void HandleVictoryLoop()
    {
        if (Input.GetKeyDown(KeyCode.R) && !isCountingDown)
        {
            StartCoroutine(ResetWithCountdownRoutine());
        }
    }

    // --- COROUTINE COUNTDOWN & FULL SCENE RELOAD ---
    private IEnumerator ResetWithCountdownRoutine()
    {
        isCountingDown = true;

        int countdownSeconds = 3;
        while (countdownSeconds > 0)
        {
            // RENDERS THE TEMPORAL SECOND TICK TO THE USER SCREEN CANVAS
            if (GameUI.Instance != null)
                GameUI.Instance.UpdateCountdownDisplay($"Restarting in:\n<size=80>{countdownSeconds}</size>");

            yield return new WaitForSeconds(1f);
            countdownSeconds--;
        }

        if (GameUI.Instance != null) GameUI.Instance.UpdateCountdownDisplay("LOADING...");
        isCountingDown = false;

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }
}
