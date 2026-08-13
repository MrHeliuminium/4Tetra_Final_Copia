using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Prefab References")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Weapon Configurations")]
    public int projectileDamage = 25;
    public float projectileSpeed = 20f;
    public float fireCooldown = 0.5f;

    private float nextFireTime;

    void Update()
    {
        if (GameDirector.Instance != null && GameDirector.Instance.CurrentState == GameState.Spawning)
            return;
        if (Input.GetKeyDown(KeyCode.K))
        {
            if (Time.time >= nextFireTime)
            {
                FireWeapon();
            }
        }
    }

    void FireWeapon()
    {
        if (projectilePrefab == null)
        {
            Debug.LogError("Please assign a Projectile Prefab to the PlayerAttack component!");
            return;
        }

        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position + transform.forward;

        Vector3 fireDirection = transform.forward;

        GameObject bulletInstance = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);

        Projectile projectileScript = bulletInstance.GetComponent<Projectile>();
        if (projectileScript != null)
        {
            projectileScript.Launch(fireDirection, projectileSpeed, projectileDamage);
        }

        nextFireTime = Time.time + fireCooldown;
        Debug.Log("Fired projectile using 'K' key!");
    }
}