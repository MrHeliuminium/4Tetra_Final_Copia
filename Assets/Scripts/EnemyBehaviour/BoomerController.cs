using UnityEngine;

public class BoomerController : EnemyController
{
    public float explosionRadius = 3f;

    protected override void FixedUpdate()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, playerPosition.position);

        if (distanceToPlayer <= explosionRadius)
        {
            Explode();
        }
        else
        {
            base.FixedUpdate();
        }
    }

    void Explode()
    {
        Debug.Log($"{profile.enemyName} exploded and dealt AOE damage!");
        Destroy(gameObject);
    }
}