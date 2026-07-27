using UnityEngine;

public class EnemyController : MonoBehaviour //Se definen los comportamientos del enemigo contra el jugador.
{
    public EnemyProfile profile; //Los datos de el SO EnemyProfile se trasladan a profile para poder ser usados aqui.

    private int healthCurrent;

    public void Start()
    {
        InitializeEnemy();
    }

    void InitializeEnemy()
    {
        if (profile == null) return;

        healthCurrent = profile.healthMax;
        gameObject.name = profile.enemyName;

        Debug.Log($"Un {profile.enemyName} ha aparecido. Su salud es {healthCurrent} y su velocidad es {profile.enemySpeed}");
    }
}
