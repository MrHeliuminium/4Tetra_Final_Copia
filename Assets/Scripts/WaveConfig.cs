using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveConfig", menuName = "Scriptable Objects/WaveConfig")]
public class WaveConfig : ScriptableObject
{
    public string waveName = "Horde Wave";
    public int hordeMax;              // Total enemies to spawn
    public float spawnFrecuency = 1f;  // Changed to float for precise sub-second timings (e.g., 0.5s)
    public HordeDifficulty difficulty;

    [Header("Enemy Pool For This Wave")]
    public List<EnemyProfile> allowedEnemies; // Drag your profiles here
}

public enum HordeDifficulty
{
    Easy,
    Normal,
    Advanced,
    Expert,
}