using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Moves the player left/right and lets it jump when standing on the ground.
/// Needs a Rigidbody2D on the same GameObject.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpSpeed = 10f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.9f, 0.1f);
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private float moveInput;
    private bool jumpRequested;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update runs once per rendered frame: the right place to read input.
    private void Update()
    {
        ReadInput();
    }

    // FixedUpdate runs at a fixed rate in step with physics: the right place to move a Rigidbody2D.
    private void FixedUpdate()
    {
        CheckGround();
        Move();
        Jump();
    }

    private void ReadInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        moveInput = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) moveInput -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) moveInput += 1f;

        // wasPressedThisFrame is true for one frame only, so we remember it until FixedUpdate uses it.
        if (keyboard.spaceKey.wasPressedThisFrame) jumpRequested = true;
    }

    private void CheckGround()
    {
        // Is any collider on the Ground layer overlapping the small box at the player's feet?
        isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);
    }

    private void Move()
    {
        // Change only the horizontal speed. Keep the vertical speed so gravity still works.
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void Jump()
    {
        if (jumpRequested && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
        }

        // Always clear the request, so pressing Space in mid-air does not jump later on landing.
        jumpRequested = false;
    }

    // Draws the ground check box in the Scene view when the Player is selected.
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }
}
