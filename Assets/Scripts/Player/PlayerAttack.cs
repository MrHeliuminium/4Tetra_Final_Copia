using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Prefab References")]
    public GameObject projectilePrefab; // Drag your bullet asset prefab here
    public Transform firePoint;          // Optional: Empty child object at player's gun barrel tip

    [Header("Weapon Configurations")]
    public int projectileDamage = 25;
    public float projectileSpeed = 20f;
    public float fireCooldown = 0.5f;   // Seconds required to pause between shooting lines

    private float nextFireTime;

    void Update()
    {
        // Block processing threads if the global director flag drops to Dead state
        if (GameDirector.Instance != null && GameDirector.Instance.CurrentState == GameState.Spawning)
            return;

        // Monitor physical hardware input registration ticks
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

        // Use firepoint transform if provided, fallback directly to player core center coordinate position
        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position + transform.forward;

        // Use player character's current pointing orientation direction path
        Vector3 fireDirection = transform.forward;

        // Spawn the mesh structure into active scene lifecycle tracking list space
        GameObject bulletInstance = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);

        // Bind tracking component reference node execution parameters
        Projectile projectileScript = bulletInstance.GetComponent<Projectile>();
        if (projectileScript != null)
        {
            projectileScript.Launch(fireDirection, projectileSpeed, projectileDamage);
        }

        // Append temporal pacing constraint to update the next valid execution timestamp frame target
        nextFireTime = Time.time + fireCooldown;
        Debug.Log("Fired projectile using 'K' key!");
    }
}