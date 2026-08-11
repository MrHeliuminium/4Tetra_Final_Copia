using UnityEngine;

[CreateAssetMenu(fileName = "EnemyProfile", menuName = "Scriptable Objects/EnemyProfile")]
public class EnemyProfile : ScriptableObject //Se declaran los enemigos y sus estadisticas.
{
    public string enemyName;
    public EnemyType enemyType;
    public float enemySpeed;
    public int healthMax;
    public int enemyDamage;
    public float attackCooldown = 1.5f;
    public GameObject enemyPrefab;
}

public enum EnemyType
{
    Undead_Regular,
    Undead_Hunter,
    Undead_Smoker,
    Undead_Boomer,
    Undead_Tank,
    Undead_Witch,
}
