using System.Collections;
using UnityEngine;

public class SmokerController : EnemyController
{
    [Header("Smoker Distances")]
    public float targetDistance = 8f;     // The ideal distance the Smoker wants to maintain
    public float distanceBuffer = 1f;     // Stopping tolerance to prevent jittering

    [Header("Pull Ability Settings")]
    public float pullCooldown = 5f;        // Seconds between pull attempts
    public float pullForce = 15f;         // How hard the player is yanked
    public float pullRange = 12f;         // Maximum range the ability can reach

    private bool isPulling = false;
    private float nextPullTime;

    protected override void FixedUpdate()
    {
        if (playerPosition == null) return;

        float currentDistance = Vector3.Distance(transform.position, playerPosition.position);

        // Run ability timer if not currently channeling a pull
        if (!isPulling && Time.time >= nextPullTime && currentDistance <= pullRange)
        {
            StartCoroutine(ExecutePullSequence());
            return;
        }

        // If currently pulling, lock position and do not move
        if (isPulling)
        {
            enemyRigidbody.linearVelocity = new Vector3(0f, enemyRigidbody.linearVelocity.y, 0f);
            return;
        }

        // Handle distance-keeping movement
        MaintainDistance(currentDistance);
    }

    private void MaintainDistance(float currentDistance)
    {
        Vector3 directionToPlayer = (playerPosition.position - transform.position);
        directionToPlayer.y = 0f;
        Vector3 movementDirection = Vector3.zero;

        // Too close: Back away from the player
        if (currentDistance < (targetDistance - distanceBuffer))
        {
            movementDirection = -directionToPlayer.normalized;
        }
        // Too far: Move closer toward the player
        else if (currentDistance > (targetDistance + distanceBuffer))
        {
            movementDirection = directionToPlayer.normalized;
        }
        // Inside sweet spot: Stop moving horizontally
        else
        {
            enemyRigidbody.linearVelocity = new Vector3(0f, enemyRigidbody.linearVelocity.y, 0f);
            return;
        }

        // Apply movement velocity based on profile speed
        enemyRigidbody.linearVelocity = new Vector3(
            movementDirection.x * profile.enemySpeed,
            enemyRigidbody.linearVelocity.y,
            movementDirection.z * profile.enemySpeed
        );

        // Always face the player
        if (directionToPlayer != Vector3.zero)
        {
            transform.forward = directionToPlayer.normalized;
        }
    }

    private IEnumerator ExecutePullSequence()
    {
        isPulling = true;
        Debug.Log($"{profile.enemyName} is winding up tongue pull!");

        // Brief freeze/telegraph before the pull happens (good for future animations)
        enemyRigidbody.linearVelocity = Vector3.zero;
        yield return new WaitForSeconds(0.5f);

        // Check distance again to ensure player didn't run away during windup
        if (playerPosition != null && Vector3.Distance(transform.position, playerPosition.position) <= pullRange)
        {
            Debug.Log($"{profile.enemyName} caught the player! Pulling them in!");

            // Look for a Rigidbody or CharacterController on the player to move them
            Rigidbody playerRb = playerPosition.GetComponent<Rigidbody>();
            CharacterController playerCc = playerPosition.GetComponent<CharacterController>();

            // Calculate pull direction vector (from Player to Smoker)
            Vector3 pullDirection = (transform.position - playerPosition.position).normalized;
            pullDirection.y = 0f;

            if (playerRb != null)
            {
                // If your player uses a Rigidbody physics setup
                playerRb.AddForce(pullDirection * pullForce, ForceMode.Impulse);
            }
            else if (playerCc != null)
            {
                // If your player uses a CharacterController setup, apply velocity over a tiny burst loop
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

        // Reset abilities and set next timestamp
        nextPullTime = Time.time + pullCooldown;
        isPulling = false;
    }
}