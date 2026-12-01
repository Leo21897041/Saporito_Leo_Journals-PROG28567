using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Components")]
    public Rigidbody2D rb;
    public BoxCollider2D bc;

    [Header("Input")]
    public Vector2 directionalInput;

    [Header("Speed")]
    public float moveSpeed;

    [Header("Player State")]
    public float lookDirection;
    private bool isMoving;
    public enum FacingDirection
    {
        left, right
    }
    public enum CharacterState
    {
        idle, walking, jumping, dead
    }
    public CharacterState CurrentState { get; private set; } = CharacterState.idle;
    [Header("Ground Check")]
    public float groundCheckOffset;
    public Vector2 groundCheckSize;
    public LayerMask groundCheckMask;
    private bool isGrounded;

    [Header("Jumping")]
    public float apexHeight;
    public float apexTime;
    public float jumpVelocity;
    public float gravity;
    public float coyoteTimerProgress;
    public float coyoteTime;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        bc = GetComponent<BoxCollider2D>();

        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
        jumpVelocity = 2 * apexHeight / apexTime;
    }

    void FixedUpdate()
    {

        Vector2 playerInput = new Vector2(directionalInput.x, 0f);

        // The input from the player needs to be determined and
        // then passed in the to the MovementUpdate which should
        // manage the actual movement of the character.

        MovementUpdate(playerInput);
    }

    private void MovementUpdate(Vector2 playerInput)
    {
/*        if (playerInput.x == 0f)
        {
            velocity.x = 0f;
        }
        else
        {
            velocity.x += acceleration * Time.fixedDeltaTime * playerInput.x;
        }

        velocity.x = Mathf.Clamp(velocity.x, -maxSpeed, maxSpeed);

        rb.linearVelocity = new Vector2(velocity.x, rb.linearVelocity.y);*/
        
        rb.linearVelocity = new Vector2(playerInput.x * moveSpeed, rb.linearVelocity.y);
    }

    private void Update()
    {
        if (CurrentState == CharacterState.dead) { return; }

        if (isGrounded && directionalInput.x != 0f)
            CurrentState = CharacterState.walking;
        else if (isGrounded)
            CurrentState = CharacterState.idle;
        else
            CurrentState = CharacterState.jumping;

        if (!isGrounded && coyoteTimerProgress <= coyoteTime)
        {
            coyoteTimerProgress += Time.deltaTime;
        }
        if (isGrounded)
        {
            coyoteTimerProgress = 0f;
        }
    }

    public bool IsWalking()
    {
        isMoving = directionalInput.x != 0f;
        return isMoving;
    }

    public FacingDirection GetFacingDirection()
    {
        if (directionalInput.x != 0f)
        {
            lookDirection = Mathf.Sign(directionalInput.x);
        }

        if (lookDirection > 0f) 
        {
            return FacingDirection.right;
        }

        return FacingDirection.left;
    }

    public bool IsGrounded()
    {
        isGrounded = Physics2D.OverlapBox(transform.position + Vector3.down * groundCheckOffset, groundCheckSize, 0, groundCheckMask);

        /*RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, bc.bounds.extents.y + belowPlayer, layer);
        isGrounded = hit.collider != null;*/
        /*        print(hit.collider);
        print(bc.bounds.extents.y + belowPlayer);

        Debug.DrawRay(transform.position, Vector2.down * (bc.bounds.extents.y + belowPlayer), Color.magenta);*/

        return isGrounded;
    }
/*    public bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position - new Vector3(0f, bc.bounds.size.y, 0f), Vector2.down);
        
        if (hit.collider != null)
        {
            print(hit.collider);
            print(hit.distance);
            Debug.DrawRay(transform.position - new Vector3(0f, bc.bounds.size.y, 0f), Vector2.down * 1.5f, Color.magenta);
            
            isGrounded = hit.distance <= 0f;        
        }

        return isGrounded;
    }*/
    public void OnMove(InputAction.CallbackContext context)
    {
        directionalInput = context.ReadValue<Vector2>();
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded || context.performed && coyoteTimerProgress <= coyoteTime)
        {
            Jump();
        }
    }
    public void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y - jumpVelocity * gravity);
    }
}
