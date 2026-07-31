using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    public InputActionReference moveRef, crouchRef, jumpRef;
    Rigidbody2D rb;
    Vector2 moveInput;
    [SerializeField] float moveSpeed, crouchSpeed, jumpSpeed;
    bool jumpRequested = false;
    [Header("Grounded Check")]
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckRadius = 0.2f;
    [SerializeField] LayerMask groundLayer;
    bool isGrounded;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        moveInput = moveRef.action.ReadValue<Vector2>();
        if (jumpRef.action.WasPressedThisFrame())
        {
            jumpRequested = true;
        }

    }
    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        float currentSpeed = crouchRef.action.IsPressed() ? crouchSpeed : moveSpeed;
        rb.linearVelocity = new Vector2(moveInput.x * currentSpeed, rb.linearVelocity.y);
        if (jumpRequested)
        {
            Jump();
            jumpRequested = false;
        }
    }
    public void Jump()
    {
        if(isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
        }
    }
    void OnDrawGizmosSelected()
    {
        if(groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}