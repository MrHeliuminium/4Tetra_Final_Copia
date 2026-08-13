using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveConfig", menuName = "Scriptable Objects/WaveConfig")]
public class WaveConfig : ScriptableObject
{
    public string waveName = "Horde Wave";
    public int hordeMax;
    public float spawnFrecuency = 1f;
    public HordeDifficulty difficulty;

    [Header("Enemy Pool For This Wave")]
    public List<EnemyProfile> allowedEnemies;
}

public enum HordeDifficulty
{
    Easy,
    Normal,
    Advanced,
    Expert,
}