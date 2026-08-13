using UnityEngine;

public class Projectile : MonoBehaviour
{
    private float speed;
    private int damage;

    public void Launch(Vector3 direction, float launchSpeed, int launchDamage)
    {
        speed = launchSpeed;
        damage = launchDamage;

        if (direction != Vector3.zero)
        {
            transform.forward = direction.normalized;
        }
        Destroy(gameObject, 4f);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        EnemyController enemy = other.gameObject.GetComponent<EnemyController>();
        Debug.Log(enemy);
        if (enemy != null)
        {
            enemy.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}