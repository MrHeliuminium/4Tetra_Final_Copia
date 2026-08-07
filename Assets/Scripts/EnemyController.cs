using Mono.Cecil;
using UnityEngine;

public class EnemyController : MonoBehaviour //Se definen los comportamientos del enemigo contra el jugador.
{
    public EnemyProfile profile; //Los datos de el SO EnemyProfile se trasladan a profile para poder ser usados aqui.

    private int healthCurrent;

    public Rigidbody enemyRigidbody;

    public Transform playerPosition;

    public void Start()
    {
        enemyRigidbody = GetComponent<Rigidbody>();

        InitializeEnemy();

        playerPosition = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Change from Update to FixedUpdate for Physics operations
    public void FixedUpdate()
    {
        if (playerPosition == null) return;

        // 1. Calculate the direction vector toward the player
        Vector3 direction = playerPosition.position - transform.position;

        // 2. Clear the Y axis so the enemy doesn't try to fly or tilt
        direction.y = 0f;

        // 3. Normalize the vector so the speed is consistent regardless of distance
        Vector3 movementDirection = direction.normalized;

        // 4. Set velocity directly on the X and Z axes, keeping existing gravity/Y velocity
        enemyRigidbody.linearVelocity = new Vector3(
            movementDirection.x * profile.enemySpeed,
            enemyRigidbody.linearVelocity.y,
            movementDirection.z * profile.enemySpeed
        );

        // 5. Optional: Make the enemy rotate to look at the player
        if (movementDirection != Vector3.zero)
        {
            transform.forward = movementDirection;
        }
    }

    void InitializeEnemy()
    {
        if (profile == null) return;

        healthCurrent = profile.healthMax;
        gameObject.name = profile.enemyName;

        Debug.Log($"Un {profile.enemyName} ha aparecido. Su salud es {healthCurrent} y su velocidad es {profile.enemySpeed}");
    }
}
