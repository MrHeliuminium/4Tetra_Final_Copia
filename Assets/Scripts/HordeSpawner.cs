using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class HordeSpawner : MonoBehaviour
{
    [Header("Wave Schedule")]
    // Drag your physical WaveConfig ScriptableObject asset files directly into this list
    public List<WaveConfig> activeWavesList;
    public float breakTimeBetweenWaves = 8f;

    [Header("Level Layout")]
    public Transform[] spawnPoints;

    private void Start()
    {
        if (spawnPoints.Length == 0)
        {
            Debug.LogError("HordeSpawner requires at least one transform inside the SpawnPoints array.");
            return;
        }

        // Initiate the master timeline loop coroutine
        StartCoroutine(MasterWaveTimelineRoutine());
    }

    private IEnumerator MasterWaveTimelineRoutine()
    {
        for (int i = 0; i < activeWavesList.Count; i++)
        {
            // STATE CHECK: Halt completely if player died during the wave break time
            if (GameDirector.Instance != null && GameDirector.Instance.CurrentState == GameState.Spawning)
                yield break;

            WaveConfig currentWaveAsset = activeWavesList[i];

            // Format log to output your Enum difficulty colorfully
            Debug.Log($"<color=orange>INCOMING HORDE: {currentWaveAsset.waveName} ({currentWaveAsset.difficulty})</color>");

            // Execute the individual spawning cycle using your asset parameters
            yield return StartCoroutine(SpawnActiveWaveRoutine(currentWaveAsset));

            // State check immediately following the wave completion loop
            if (GameDirector.Instance != null && GameDirector.Instance.CurrentState == GameState.Spawning)
                yield break;

            Debug.Log($"Wave completed! Break period started. Next wave in {breakTimeBetweenWaves} seconds.");
            yield return new WaitForSeconds(breakTimeBetweenWaves);
        }

        Debug.Log("<color=green>VICTORY: You survived all horde waves!</color>");
    }

    private IEnumerator SpawnActiveWaveRoutine(WaveConfig wave)
    {
        int spawnedCount = 0;

        while (spawnedCount < wave.hordeMax)
        {
            // MONITORS THE ENUM PLAYSTATE: Halt loops instantly if the player falls
            if (GameDirector.Instance != null && GameDirector.Instance.CurrentState == GameState.Spawning)
            {
                Debug.Log("Horde Spawner engine shut down safely.");
                yield break;
            }

            // Pick a random location from the layout array
            Transform chosenPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

            // Pick a random enemy from the pool inside your WaveConfig asset file
            if (wave.allowedEnemies != null && wave.allowedEnemies.Count > 0)
            {
                EnemyProfile chosenProfile = wave.allowedEnemies[Random.Range(0, wave.allowedEnemies.Count)];

                if (chosenProfile != null && chosenProfile.enemyPrefab != null)
                {
                    // 1. Spawn the zombie prefab
                    GameObject spawnedEnemy = Instantiate(chosenProfile.enemyPrefab, chosenPoint.position, chosenPoint.rotation);

                    // 2. MANDATORY: Attach the tracking component so the script notices when it dies
                    EnemyTracker tracker = spawnedEnemy.AddComponent<EnemyTracker>();
                    tracker.Initialize(this);

                    spawnedCount++;
                }
            }

            // Read the temporal interval directly from your ScriptableObject parameter
            yield return new WaitForSeconds(wave.spawnFrecuency);
        }
    }

    public class EnemyTracker : MonoBehaviour
    {
        private HordeSpawner spawner;

        public void Initialize(HordeSpawner mainSpawner)
        {
            spawner = mainSpawner;
        }

        void OnDestroy()
        {
            // Safely lets the central architecture know a zombie was cleared from the scene
            // If your spawner script handles wave progression via a custom method, it hooks here.
        }
    }
}