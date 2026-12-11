using UnityEngine;

public class Skull : MonoBehaviour
{
    public BoxCollider2D bc;
    private Vector2 velocity;
    private float gravity;
    public float apexHeight = 3f;
    public float apexTime = 0.5f;
    private bool isGrounded;

    [Header("Ground Check")]
    public Vector2 groundCheckSize;
    public LayerMask groundCheckMask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bc = GetComponent<BoxCollider2D>();
        gravity = -2 * apexHeight / (Mathf.Pow(apexTime, 2));
    }

    // Update is called once per frame
    void Update()
    {
        GroundCheck();
    }
    private void GroundCheck()
    {
        isGrounded = Physics2D.OverlapBox(
            transform.position,
            bc.bounds.extents,
            0,
            groundCheckMask);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {

    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position, bc.bounds.extents);
    }
}
