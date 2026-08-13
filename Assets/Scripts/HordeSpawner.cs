using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class HordeSpawner : MonoBehaviour
{
    [Header("Wave Schedule")]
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

        StartCoroutine(MasterWaveTimelineRoutine());
    }

    private IEnumerator MasterWaveTimelineRoutine()
    {
        for (int i = 0; i < activeWavesList.Count; i++)
        {
            if (GameDirector.Instance != null && GameDirector.Instance.CurrentState == GameState.Spawning)
                yield break;

            WaveConfig currentWaveAsset = activeWavesList[i];

            Debug.Log($"<color=orange>INCOMING HORDE: {currentWaveAsset.waveName} ({currentWaveAsset.difficulty})</color>");

            yield return StartCoroutine(SpawnActiveWaveRoutine(currentWaveAsset));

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
            if (GameDirector.Instance != null && GameDirector.Instance.CurrentState == GameState.Spawning)
            {
                Debug.Log("Horde Spawner engine shut down safely.");
                yield break;
            }

            Transform chosenPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

            if (wave.allowedEnemies != null && wave.allowedEnemies.Count > 0)
            {
                EnemyProfile chosenProfile = wave.allowedEnemies[Random.Range(0, wave.allowedEnemies.Count)];

                if (chosenProfile != null && chosenProfile.enemyPrefab != null)
                {
                    GameObject spawnedEnemy = Instantiate(chosenProfile.enemyPrefab, chosenPoint.position, chosenPoint.rotation);

                    EnemyTracker tracker = spawnedEnemy.AddComponent<EnemyTracker>();
                    tracker.Initialize(this);

                    spawnedCount++;
                }
            }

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

        }
    }
}