using UnityEngine;

public class Projectile : MonoBehaviour
{
    private float speed;
    private int damage;

    // Initializer called dynamically by the player script upon instantiation
    public void Launch(Vector3 direction, float launchSpeed, int launchDamage)
    {
        speed = launchSpeed;
        damage = launchDamage;

        // Orient the bullet shell mesh toward its target path
        if (direction != Vector3.zero)
        {
            transform.forward = direction.normalized;
        }

        // Safety: Clean up bullet asset automatically after 4 seconds if it misses everything
        Destroy(gameObject, 4f);
    }

    void Update()
    {
        // Smooth translation forward along the fixed firing vector path
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Intercept anything inheriting from your central EnemyController framework
        EnemyController enemy = other.gameObject.GetComponent<EnemyController>();
        Debug.Log(enemy);
        if (enemy != null)
        {
            // If you implement an enemy health script down the line, apply damage here
            enemy.TakeDamage(damage);

            // Clean up the projectile instantly upon execution impact
            Destroy(gameObject);
        }
    }
}