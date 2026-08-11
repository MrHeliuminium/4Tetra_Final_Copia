using UnityEngine;

public class HunterController : EnemyController
{
    public float leapRange = 5f;
    private bool isLeaping = false;

    protected override void FixedUpdate()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, playerPosition.position);

        if (distanceToPlayer <= leapRange && !isLeaping)
        {
            StartCoroutine(LeapAttack());
        }

        if (!isLeaping)
        {
            base.FixedUpdate();
        }
    }

    System.Collections.IEnumerator LeapAttack()
    {
        isLeaping = true;

        enemyRigidbody.linearVelocity = Vector3.zero;
        yield return new WaitForSeconds(0.3f);

        Vector3 leapDir = (playerPosition.position - transform.position).normalized;
        leapDir.y = 0f;
        enemyRigidbody.AddForce(leapDir * profile.enemySpeed * 3f, ForceMode.Impulse);

        yield return new WaitForSeconds(0.5f);
        isLeaping = false;
    }
}