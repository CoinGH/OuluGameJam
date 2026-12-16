using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Player2Movement : MonoBehaviour
{
    public InputActionAsset controls;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public bool invertControls = false;

    [Header("Rotation Settings")]
    public bool enableJumpRotation = true;
    public float rotationDuration = 0.35f; 
    public float rotationAngle = -90f;    
    
    private bool isRotating = false;      

    private InputAction moveRight;
    private InputAction moveLeft;
    private InputAction moveUp;
    private InputAction moveDown;

    private Rigidbody2D rb;

    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float jumpCheckRadius = 0.2f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        moveUp = controls.FindAction("p2up");
        moveDown = controls.FindAction("p2down");
        moveRight = controls.FindAction("p2right");
        moveLeft = controls.FindAction("p2left");
    }

    void OnEnable()
    {
        moveUp.Enable();
        moveDown.Enable();
        moveLeft.Enable();
        moveRight.Enable();
    }

    void OnDisable()
    {
        moveUp.Disable();
        moveDown.Disable();
        moveLeft.Disable();
        moveRight.Disable();
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    void Update()
    {
        Vector2 upDir = invertControls ? Vector2.down : Vector2.up;
        Vector2 downDir = invertControls ? Vector2.up : Vector2.down;
        Vector2 leftDir = invertControls ? Vector2.right : Vector2.left;
        Vector2 rightDir = invertControls ? Vector2.left : Vector2.right;

        if (Mathf.Abs(Physics2D.gravity.y) > 0.1f)
        {
            if (moveUp.WasPressedThisFrame() && CanJump())
            {
                rb.AddForce(upDir * jumpForce, ForceMode2D.Impulse);
                if (enableJumpRotation && !isRotating) StartCoroutine(RotateDuringJump());
            }

            if (moveDown.WasPressedThisFrame() && CanJump())
            {
                rb.AddForce(downDir * jumpForce, ForceMode2D.Impulse);
                if (enableJumpRotation && !isRotating) StartCoroutine(RotateDuringJump());
            }
        }
        else
        {
            if (moveLeft.WasPressedThisFrame() && CanJump())
            {
                rb.AddForce(leftDir * jumpForce, ForceMode2D.Impulse);
                if (enableJumpRotation && !isRotating) StartCoroutine(RotateDuringJump());
            }

            if (moveRight.WasPressedThisFrame() && CanJump())
            {
                rb.AddForce(rightDir * jumpForce, ForceMode2D.Impulse);
                if (enableJumpRotation && !isRotating) StartCoroutine(RotateDuringJump());
            }
        }
    }

    private void MovePlayer()
    {
        float invertMultiplier = invertControls ? -1f : 1f;

        if (Mathf.Abs(Physics2D.gravity.y) > 0.1f)
        {
            float moveInput = 0f;

            if (moveRight.IsPressed())
                moveInput = 1f;
            else if (moveLeft.IsPressed())
                moveInput = -1f;

            rb.linearVelocity = new Vector2(moveInput * invertMultiplier * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            float moveInput = 0f;

            if (moveUp.IsPressed())
                moveInput = 1f;
            else if (moveDown.IsPressed())
                moveInput = -1f;

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, moveInput * invertMultiplier * moveSpeed);
        }
    }

    public void ChangeSizeAndWeight(float newScale, float newMass)
    {
        transform.localScale = new Vector3(newScale, newScale, 1f);
        rb.mass = newMass;
    }

    private bool CanJump()
    {
        return Physics2D.OverlapCircle(
            transform.position,
            jumpCheckRadius,
            groundLayer
        );
    }

    private IEnumerator RotateDuringJump()
    {
        isRotating = true;
        float elapsedTime = 0f;
        
        Quaternion startRotation = transform.rotation;
        Quaternion targetRotation = startRotation * Quaternion.Euler(0, 0, rotationAngle);

        while (elapsedTime < rotationDuration)
        {
            transform.rotation = Quaternion.Lerp(startRotation, targetRotation, elapsedTime / rotationDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.rotation = targetRotation;
        isRotating = false;
    }
}