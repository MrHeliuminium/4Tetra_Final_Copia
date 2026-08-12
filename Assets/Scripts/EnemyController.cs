using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public EnemyProfile profile;
    protected int healthCurrent;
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

    protected virtual void FixedUpdate()
    {
        MoveTowardsPlayer();
    }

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

    // --- DAMAGE AND LIFECYCLE MANAGEMENT METHODS ---

    public void TakeDamage(int damageAmount)
    {
        healthCurrent -= damageAmount;
        Debug.Log($"{gameObject.name} took {damageAmount} damage! Current HP: {healthCurrent}");

        if (healthCurrent <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Debug.Log($"{gameObject.name} has been eliminated!");

        if (GameDirector.Instance != null)
        {
            GameDirector.Instance.RegisterEnemyKilled();
        }

        Destroy(gameObject);
    }

    // --- PHYSICAL COLLISION LOGIC ---

    // Automatically triggered by Unity when the player overlaps the zombie's hitbox radius
    private void OnTriggerEnter(Collider other)
    {
        TryAttackPlayer(other.gameObject);
    }

    // Automatically triggered every frame the zombie stays overlapping the player's space
    private void OnTriggerStay(Collider other)
    {
        TryAttackPlayer(other.gameObject);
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
