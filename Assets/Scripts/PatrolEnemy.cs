using UnityEngine;

// walks left and right on a platform
// turns around when there is no ground in front (edge) or when it hits a wall
// uses raycasts like in the week 10 demo
public class PatrolEnemy : Enemy
{
    [SerializeField] private float speed = 2f;

    [Header("Sensing")]
    [SerializeField] private Transform groundCheck;   // in front of the feet
    [SerializeField] private Transform wallCheck;     // in front of the body
    [SerializeField] private float groundRayLength = 0.6f;
    [SerializeField] private float wallRayLength = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    // the opossum sprite looks left so it starts going left
    private bool facingRight = false;

    protected override void Move()
    {
        Vector2 forward = facingRight ? Vector2.right : Vector2.left;

        bool groundAhead = Physics2D.Raycast(groundCheck.position, Vector2.down, groundRayLength, groundLayer);
        bool wallAhead = Physics2D.Raycast(wallCheck.position, forward, wallRayLength, groundLayer);

        // end of the platform or a wall -> turn around
        if (!groundAhead || wallAhead)
        {
            Flip();
            forward = -forward;
        }

        rb.linearVelocity = new Vector2(forward.x * speed, rb.linearVelocity.y);
    }

    private void Flip()
    {
        facingRight = !facingRight;

        // flip the whole object so the check points move to the other side too
        Vector3 scale = transform.localScale;
        scale.x = -scale.x;
        transform.localScale = scale;
    }

    // draw the rays in the scene view so i can see them
    void OnDrawGizmos()
    {
        if (groundCheck == null || wallCheck == null) return;
        Vector3 forward = transform.localScale.x > 0 ? Vector3.left : Vector3.right;
        Gizmos.color = Color.green;
        Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * groundRayLength);
        Gizmos.color = Color.red;
        Gizmos.DrawLine(wallCheck.position, wallCheck.position + forward * wallRayLength);
    }
}
