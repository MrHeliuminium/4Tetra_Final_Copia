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

    private void OnTriggerEnter(Collider other)
    {
        TryAttackPlayer(other.gameObject);
    }

    private void OnTriggerStay(Collider other)
    {
        TryAttackPlayer(other.gameObject);
    }

    private void TryAttackPlayer(GameObject target)
    {
        if (target.CompareTag("Player") && profile != null)
        {

            if (Time.time >= nextAttackTime)
            {
                PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();

                if (playerHealth != null)
                {

                    playerHealth.TakeDamage(profile.enemyDamage);

                    nextAttackTime = Time.time + profile.attackCooldown;

                    Debug.Log($"{profile.enemyName} bit the player! Next attack in {profile.attackCooldown}s.");
                }
            }
        }
    }
}
