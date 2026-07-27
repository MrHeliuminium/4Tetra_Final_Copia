using UnityEngine;

[CreateAssetMenu(fileName = "WaveConfig", menuName = "Scriptable Objects/WaveConfig")]
public class WaveConfig : ScriptableObject
{
    public int hordeMax;
    public int spawnFrecuency;
    public HordeDifficulty difficulty;
}

public enum HordeDifficulty
{
    Easy,
    Normal,
    Advanced,
    Expert,
}
