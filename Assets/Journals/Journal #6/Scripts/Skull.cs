using UnityEngine;

public class Skull : MonoBehaviour
{
    [Header("References")]
    public BoxCollider2D bc;
    public Rigidbody2D rb;

    [Header("Speed")]
    public Vector2 velocity;
    private float gravity;
    public float apexHeight = 3f;
    public float apexTime = 0.5f;
    public float horizontalLaunchSpeed = 5f;
    public float verticalLaunchSpeed;

    [Header("Ground Check")]
    public bool isGrounded;
    public float groundCheckOffset;
    public Vector2 groundCheckSize;
    public LayerMask groundCheckMask;
    [Header("Side Hit Check")]
    public bool hitWall;
    public Vector2 leftHitCheck;
    public Vector2 rightHitCheck;
    public float leftHitCheckOffset;
    public float rightHitCheckOffset;
    [Header("Top Hit Check")]
    public bool hitTop;
    public Vector2 topHitCheck;
    public float topHitCheckOffset;
    [Header("Friction")]
    public float maxSpeed;    
    public float decelerationTime;
    public float deceleration;
    public LayerMask frictionMask;

    void Start()
    {
        bc = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();

        verticalLaunchSpeed = 2 * apexHeight / apexTime;
        gravity = -2 * apexHeight / (Mathf.Pow(apexTime, 2));

        deceleration = maxSpeed / decelerationTime;
    }

    // Update is called once per frame
    void Update()
    {
        GroundCheck();
        HitWallCheck();
        TopHitCheck();
    }
    private void FixedUpdate()
    {
        if (hitTop)
        {
            velocity.y = 0f;
        }

        if (!isGrounded)
        {
            velocity.y += gravity * Time.fixedDeltaTime;
        }
        else
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, deceleration * Time.fixedDeltaTime);
        }

        if (hitWall)
        {
            velocity.x = 0f;
        }



        rb.linearVelocity = velocity;
    }
    private void GroundCheck()
    {
        isGrounded = Physics2D.OverlapBox(
            new Vector2(transform.position.x, transform.position.y + groundCheckOffset),
            groundCheckSize,
            0,
            frictionMask);
    }

    public void LaunchUpdate(int direction)
    {
        velocity = new Vector2(horizontalLaunchSpeed * direction, verticalLaunchSpeed);
    }
    private void HitWallCheck()
    {
        hitWall = Physics2D.OverlapBox(new Vector2(transform.position.x - leftHitCheckOffset, transform.position.y), leftHitCheck, 0, groundCheckMask) ||
            Physics2D.OverlapBox(new Vector2(transform.position.x + rightHitCheckOffset, transform.position.y), rightHitCheck, 0, groundCheckMask);
    }
    private void TopHitCheck()
    {
        hitTop = Physics2D.OverlapBox(new Vector2(transform.position.x, transform.position.y + topHitCheckOffset), topHitCheck, 0, groundCheckMask);            
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(new Vector2(transform.position.x, transform.position.y + groundCheckOffset), groundCheckSize);

        Gizmos.DrawWireCube(new Vector2(transform.position.x - leftHitCheckOffset, transform.position.y), leftHitCheck);
        Gizmos.DrawWireCube(new Vector2(transform.position.x + rightHitCheckOffset, transform.position.y), rightHitCheck);
        Gizmos.DrawWireCube(new Vector2(transform.position.x, transform.position.y + topHitCheckOffset), topHitCheck);
    }
}
