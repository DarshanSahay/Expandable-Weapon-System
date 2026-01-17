using UnityEngine;

/// <summary>
/// Class responsible for handling player movement based on Input recieved from PlayerInput Class.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Rigidbody rb;

    private void OnEnable()
    {
        playerInput.onMovementInput += HandleMovement;
    }

    private void HandleMovement(float horizontal, float vertical)
    {
        Vector3 movement = new(horizontal, 0f, vertical);

        if (movement.sqrMagnitude > 1f)
            movement.Normalize();

        Vector3 delta = movement * moveSpeed * Time.deltaTime;

        rb.MovePosition(rb.position + delta);
    }
}
