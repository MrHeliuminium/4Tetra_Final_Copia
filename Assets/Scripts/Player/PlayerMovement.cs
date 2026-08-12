using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Rotation Settings")]
    [Tooltip("How fast the player turns to face their movement direction")]
    public float rotationSpeed = 15f;

    private CharacterController characterController;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        // Read input from WASD or Arrow Keys (-1 to 1)
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // Create a movement vector relative to world space directions
        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ);

        // Normalize vector so diagonal movement isn't faster
        if (moveDirection.magnitude > 1f)
        {
            moveDirection.Normalize();
        }

        // Apply movement over time adjusted by frame rate
        Vector3 finalVelocity = moveDirection * moveSpeed * Time.deltaTime;
        finalVelocity.y = 0f; // Force Y to remain strictly zero

        characterController.Move(finalVelocity);

        // --- NEW: ROTATE PLAYER TOWARDS MOVEMENT DIRECTION ---
        // Only rotate if the player is actively pressing a movement key
        if (moveDirection != Vector3.zero)
        {
            // Calculate the target rotation based on the direction vector
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            // Smoothly interpolate from current rotation to target rotation over time
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}