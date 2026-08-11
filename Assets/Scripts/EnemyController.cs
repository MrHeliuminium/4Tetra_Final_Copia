using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public EnemyProfile profile;
    protected int healthCurrent; // Changed to protected so child classes can see it
    protected Rigidbody enemyRigidbody;
    protected Transform playerPosition;
    [Header("Attack Tracking")]
    private float nextAttackTime;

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

    // Automatically triggered by Unity's physics engine when colliders touch
    private void OnCollisionEnter(Collision collision)
    {
        TryAttackPlayer(collision.gameObject);
    }

    private void OnCollisionStay(Collision collision)
    {
        TryAttackPlayer(collision.gameObject);
    }

    private void TryAttackPlayer(GameObject target)
    {
        // 1. Verify the target is the player and the profile asset exists
        if (target.CompareTag("Player") && profile != null)
        {
            // 2. Check if the internal engine clock has passed this enemy's individual cooldown threshold
            if (Time.time >= nextAttackTime)
            {
                PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();

                if (playerHealth != null)
                {
                    // 3. Deal the damage
                    playerHealth.TakeDamage(profile.enemyDamage);

                    // 4. Set the timestamp for the next allowed attack loop
                    nextAttackTime = Time.time + profile.attackCooldown;

                    Debug.Log($"{profile.enemyName} bit the player! Next attack in {profile.attackCooldown}s.");
                }
            }
        }
    }
}
