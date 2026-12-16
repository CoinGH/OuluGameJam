using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerScript : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    private PlayerInput input;
    private InputAction moveRight;
    private InputAction moveLeft;
    private InputAction moveUp;
    private InputAction moveDown;

    private Rigidbody2D rb;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float jumpCheckRadius = 0.2f;

    void Start()
    {
        input = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody2D>();

        moveUp = input.actions.FindAction("p1up");
        moveDown = input.actions.FindAction("p1down");
        moveRight = input.actions.FindAction("p1right");
        moveLeft = input.actions.FindAction("p1left");
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    private void MovePlayer()
    {
        // Horizontal movement
        float horizontal = 0f;

        if (moveRight.IsPressed())
        {
            horizontal = 1f;
        }
        else if (moveLeft.IsPressed())
        {
            horizontal = -1f;
        }

        rb.linearVelocity = new Vector2(
            horizontal * moveSpeed,
            rb.linearVelocity.y
        );

        
    }

    private void Update()
    {
        // Jump
        if (moveUp.WasPressedThisFrame())
        {
            if (CanJump())
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        // Jump rev
        if (moveDown.WasPressedThisFrame())
        {
            if (CanJump())
                rb.AddForce(Vector2.down * jumpForce, ForceMode2D.Impulse);
        }
    }
    private bool CanJump()
    {
        return Physics2D.OverlapCircle(
            transform.position,
            jumpCheckRadius,
            groundLayer
        );
    }
}