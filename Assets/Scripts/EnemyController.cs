using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public EnemyProfile profile;
    protected int healthCurrent; // Changed to protected so child classes can see it
    protected Rigidbody enemyRigidbody;
    protected Transform playerPosition;

    public void Start()
    {
        enemyRigidbody = GetComponent<Rigidbody>();
        InitializeEnemy();
        playerPosition = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // "virtual" allows child scripts to change this behavior
    protected virtual void FixedUpdate()
    {
        MoveTowardsPlayer();
    }

    // Move the base movement logic into its own reusable function
    protected void MoveTowardsPlayer()
    {
        if (playerPosition == null) return;

        Vector3 direction = (playerPosition.position - transform.position);
        direction.y = 0f;

        Vector3 movementDirection = direction.normalized;
        enemyRigidbody.linearVelocity = new Vector3(
            movementDirection.x * profile.enemySpeed,
            enemyRigidbody.linearVelocity.y,
            movementDirection.z * profile.enemySpeed
        );

        if (movementDirection != Vector3.zero) transform.forward = movementDirection;
    }

    void InitializeEnemy()
    {
        if (profile == null) return;
        healthCurrent = profile.healthMax;
        gameObject.name = profile.enemyName;
    }
}
