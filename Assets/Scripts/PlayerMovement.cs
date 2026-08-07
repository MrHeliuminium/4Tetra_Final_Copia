using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    private CharacterController characterController;

    void Start()
    {
        // Automatically fetch the CharacterController on startup
        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // 1. Force the vector to have absolutely 0 vertical velocity
        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ);

        if (moveDirection.magnitude > 1f)
        {
            moveDirection.Normalize();
        }

        // 2. Multiply by speed and time
        Vector3 finalVelocity = moveDirection * moveSpeed * Time.deltaTime;

        // 3. Guarantee that the Y change sent to the CharacterController is strictly zero
        finalVelocity.y = 0f;

        characterController.Move(finalVelocity);
    }
}