using UnityEngine;
using UnityEngine.InputSystem;
using static PlayerController;
using static UnityEditor.Experimental.GraphView.GraphView;
using System;
using System.Collections;

public class PlayerControllerPROF : MonoBehaviour
{
    #region
    //Debug.DrawRay(transform.position, Vector3.down * 1f, Color.red);
    public enum FacingDirection
    {
        left, right
    }
    public enum CharacterState
    {
        idle, walking, jumping, dead, downAttack, sideAttack
    }

    [Header("References")]
    public Rigidbody2D body2D;
    public GameObject leftAttackHitbox;
    public GameObject rightAttackHitbox;

    [Header("Horizontal")]
    public float maxSpeed;
    public float accelerationTime;
    public float decelerationTime;

    [Header("Vertical")]
    public float apexHeight = 3f;
    public float apexTime = 0.5f;

    [Header("Ground Check")]
    public float groundCheckOffset;
    public Vector2 groundCheckSize;
    public LayerMask groundCheckMask;

    public Action OnStateChanged;

    private float acceleration;
    private float deceleration;
    private Vector2 velocity;

    private float gravity;
    private float terminalVelocity;

    private FacingDirection facingDirection = FacingDirection.left;
    public CharacterState CurrentState { get; private set; } = CharacterState.idle;
    private bool isGrounded;

    private Keyboard keyboard;

    #endregion

    [Header("Dash")]
    public float dashSpeed;
    public float dashDuration;
    private float dashProgress;
    public float dashCooldown;
    private Coroutine dashCoroutine;

    [Header("Jump & Double Jump")]
    private bool isJumping;
    private float jumpVelocity;
    private bool jumpOne;
    private bool jumpTwo;

    [Header("Down Attack")]
    public bool isDownAttack;
    private float bounceVelocity;
    public float apexHeightBounce = 3f;
    public float apexTimeBounce = 0.5f;

    [Header("Side Attack")]
    public bool isSideAttack;
    void Start()
    {
        body2D.gravityScale = 0f;

        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;

        gravity = -2 * apexHeight / (Mathf.Pow(apexTime, 2));
        jumpVelocity = 2 * apexHeight / apexTime;
        bounceVelocity = 2 * apexHeightBounce / apexTimeBounce;
        terminalVelocity = -2 * jumpVelocity;

        keyboard = Keyboard.current;
    }

    void Update()
    {
        CheckForGround();
        TouchedGround();

        if (CurrentState == CharacterState.dead) { return; }

        //Move Input
        Vector2 playerInput = new();

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
        {
            playerInput.x += -1;
            facingDirection = FacingDirection.left;
        }
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
        {
            playerInput.x += 1;
            facingDirection = FacingDirection.right;
        }

        //Jump Input
        if (keyboard.spaceKey.wasPressedThisFrame || keyboard.leftAltKey.wasPressedThisFrame)
        {
            isJumping = true;            
        }

        //Dash Input
        if (keyboard.leftShiftKey.wasPressedThisFrame && playerInput.x != 0f && dashCoroutine == null)
        {
            dashCoroutine = StartCoroutine(DashUpdate(playerInput.x));
        }

        //Down Attack Input
        if (keyboard.downArrowKey.isPressed && CurrentState == CharacterState.jumping)
        {
            isDownAttack = true;
        }
        else if(keyboard.downArrowKey.wasReleasedThisFrame)
        {
            isDownAttack = false;
        }

        //Side Attack Input
        if(keyboard.leftCtrlKey.wasPressedThisFrame)
        {
            isSideAttack = true;
            //ChangeState(CharacterState.sideAttack);
        }
        #region

        if (isGrounded && playerInput.x != 0f && CurrentState != CharacterState.walking && !isDownAttack && !isSideAttack)
        {
            ChangeState(CharacterState.walking);
        }
        else if (isGrounded && playerInput.x == 0f && CurrentState != CharacterState.idle && !isDownAttack && !isSideAttack)
        {
            ChangeState(CharacterState.idle);
        }
        else if (isSideAttack && CurrentState != CharacterState.sideAttack && isGrounded)
        {
            ChangeState(CharacterState.sideAttack);
        }
        else if (isDownAttack && CurrentState != CharacterState.downAttack)
        {
            ChangeState(CharacterState.downAttack);
        }
        else if (!isGrounded && !isDownAttack && CurrentState != CharacterState.jumping)
        {
            ChangeState(CharacterState.jumping);
        }

        #endregion

        MovementUpdate(playerInput);

        print(CurrentState);
    }
    private void FixedUpdate()
    {
        if (!isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
            velocity.y = Mathf.Clamp(velocity.y, terminalVelocity, velocity.y);
        }
        else
        {
            velocity.y = 0f;
        }

        if (isJumping == true && !isDownAttack)
        {
            Jump();
            isJumping = false;
        }

        if (isDownAttack && isGrounded)
        {
            DownAttack();
        }

        if (isSideAttack)
        {
            velocity.x = 0f;
        }

        body2D.linearVelocity = velocity;
    }
    private void MovementUpdate(Vector2 playerInput)
    {
        if (playerInput.x != 0)
        {
            velocity.x += acceleration * playerInput.x * Time.deltaTime;
            velocity.x = Mathf.Clamp(velocity.x, -maxSpeed, maxSpeed);
        }
        else
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, deceleration * Time.deltaTime);
        }
    }
    private IEnumerator DashUpdate(float playerInput)
    {
        while (dashProgress < dashDuration)
        {
            velocity = new Vector2(dashSpeed * playerInput, 0f);
            dashProgress += Time.deltaTime;

            yield return null;
        }

        yield return new WaitForSeconds(dashCooldown);

        dashProgress = 0f;
        dashCoroutine = null;
        yield return null;
    }
    private void Jump()
    {
        if (isGrounded && jumpOne)
        {
            jumpOne = false;
            velocity.y = jumpVelocity;
        }
        else if (!isGrounded && jumpTwo)
        {
            jumpTwo = false;
            velocity.y = jumpVelocity;
        }
    }
    private void DownAttack()
    {
        velocity.y = bounceVelocity;
    }
    
    public void EnableAttackHitbox()
    {
        if (facingDirection == FacingDirection.left)
        {
            leftAttackHitbox.SetActive(true);
        }
        else
        {
            rightAttackHitbox.SetActive(true);
        }
    }
    public void DisableAttackHitbox()
    {
        leftAttackHitbox.SetActive(false);
        rightAttackHitbox.SetActive(false);
    }
    public void ResetAttack()
    {
        isSideAttack = false;
    }
    
    private void CheckForGround()
    {
        isGrounded = Physics2D.OverlapBox(
            transform.position + Vector3.down * groundCheckOffset,
            groundCheckSize,
            0,
            groundCheckMask);
    }
    private void TouchedGround()
    {
        if (isGrounded)
        {
            jumpOne = true;
            jumpTwo = true;
        }
    }
    public bool IsWalking()
    {
        return CurrentState == CharacterState.walking;
    }
    public bool IsGrounded()
    {
        return isGrounded;
    }
    public FacingDirection GetFacingDirection()
    {
        return facingDirection;
    }
    private void ChangeState(CharacterState state)
    {
        CurrentState = state;
        OnStateChanged?.Invoke();
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + Vector3.down * groundCheckOffset, groundCheckSize);
    }
}
