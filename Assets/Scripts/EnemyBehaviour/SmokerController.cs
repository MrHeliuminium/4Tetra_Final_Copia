using System.Collections;
using UnityEngine;

public class SmokerController : EnemyController
{
    [Header("Smoker Distances")]
    public float targetDistance = 8f;
    public float distanceBuffer = 1f;

    [Header("Pull Ability Settings")]
    public float pullCooldown = 5f;
    public float pullForce = 15f;
    public float pullRange = 12f;

    private bool isPulling = false;
    private float nextPullTime;

    protected override void FixedUpdate()
    {
        if (playerPosition == null) return;

        float currentDistance = Vector3.Distance(transform.position, playerPosition.position);

        if (!isPulling && Time.time >= nextPullTime && currentDistance <= pullRange)
        {
            StartCoroutine(ExecutePullSequence());
            return;
        }

        if (isPulling)
        {
            enemyRigidbody.linearVelocity = new Vector3(0f, enemyRigidbody.linearVelocity.y, 0f);
            return;
        }

        MaintainDistance(currentDistance);
    }

    private void MaintainDistance(float currentDistance)
    {
        Vector3 directionToPlayer = (playerPosition.position - transform.position);
        directionToPlayer.y = 0f;
        Vector3 movementDirection = Vector3.zero;

        if (currentDistance < (targetDistance - distanceBuffer))
        {
            movementDirection = -directionToPlayer.normalized;
        }

        else if (currentDistance > (targetDistance + distanceBuffer))
        {
            movementDirection = directionToPlayer.normalized;
        }

        else
        {
            enemyRigidbody.linearVelocity = new Vector3(0f, enemyRigidbody.linearVelocity.y, 0f);
            return;
        }

        enemyRigidbody.linearVelocity = new Vector3(
            movementDirection.x * profile.enemySpeed,
            enemyRigidbody.linearVelocity.y,
            movementDirection.z * profile.enemySpeed
        );

        if (directionToPlayer != Vector3.zero)
        {
            transform.forward = directionToPlayer.normalized;
        }
    }

    private IEnumerator ExecutePullSequence()
    {
        isPulling = true;
        Debug.Log($"{profile.enemyName} is winding up tongue pull!");

        enemyRigidbody.linearVelocity = Vector3.zero;
        yield return new WaitForSeconds(0.5f);

        if (playerPosition != null && Vector3.Distance(transform.position, playerPosition.position) <= pullRange)
        {
            Debug.Log($"{profile.enemyName} caught the player! Pulling them in!");

            Rigidbody playerRb = playerPosition.GetComponent<Rigidbody>();
            CharacterController playerCc = playerPosition.GetComponent<CharacterController>();

            Vector3 pullDirection = (transform.position - playerPosition.position).normalized;
            pullDirection.y = 0f;

            if (playerRb != null)
            {
                playerRb.AddForce(pullDirection * pullForce, ForceMode.Impulse);
            }
            else if (playerCc != null)
            {
                float burstTimer = 0f;
                while (burstTimer < 0.3f)
                {
                    if (playerPosition == null) break;
                    playerCc.Move(pullDirection * pullForce * Time.deltaTime);
                    burstTimer += Time.deltaTime;
                    yield return null;
                }
            }
        }

        nextPullTime = Time.time + pullCooldown;
        isPulling = false;
    }
}