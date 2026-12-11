using UnityEngine;

public class Skull : MonoBehaviour
{
    [Header("References")]
    public BoxCollider2D bc;
    public Rigidbody2D rb;

    [Header("Speed")]
    private Vector2 velocity;
    private float gravity;
    public float apexHeight = 3f;
    public float apexTime = 0.5f;
    public float horizontalLaunchSpeed = 5f;
    public float verticalLaunchSpeed;

    [Header("Ground Check")]
    private bool isGrounded;
    public Vector2 groundCheckSize;
    public LayerMask groundCheckMask;

    void Start()
    {
        bc = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();

        verticalLaunchSpeed = 2 * apexHeight / apexTime;
        gravity = -2 * apexHeight / (Mathf.Pow(apexTime, 2));
    }

    // Update is called once per frame
    void Update()
    {
        GroundCheck();
    }
    private void FixedUpdate()
    {
        if(!isGrounded)
        {
            velocity.y += gravity * Time.fixedDeltaTime;
        }
        else
        {
            velocity.y = 0f;
        }

        rb.linearVelocity = velocity;
    }
    private void GroundCheck()
    {
        isGrounded = Physics2D.OverlapBox(
            transform.position,
            bc.bounds.extents,
            0,
            groundCheckMask);
    }

    public void LaunchUpdate()
    {
        velocity = new Vector2(horizontalLaunchSpeed, verticalLaunchSpeed);
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position, bc.bounds.extents);
    }
}
