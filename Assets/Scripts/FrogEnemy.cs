using UnityEngine;

// frog enemy: patrols by jumping left and right on its platform
// turns around if the next jump would land off the edge or hit a wall
// if it sees the player it jumps towards him
public class FrogEnemy : Enemy
{
    [SerializeField] private float jumpInterval = 1.5f;
    [SerializeField] private Vector2 jumpForce = new Vector2(2.5f, 8f);

    [Header("Sensing")]
    [SerializeField] private Transform groundCheck;  // under the feet
    [SerializeField] private Transform edgeCheck;    // where the frog would land
    [SerializeField] private float edgeRayLength = 1.5f;
    [SerializeField] private float wallRayLength = 1.5f;
    [SerializeField] private LayerMask groundLayer;

    // has to match the "State" int in the frog animator
    private enum FrogState { Idle = 0, Jump = 1, Fall = 2 }

    private bool facingRight = false;   // sprite looks left
    private float timer;
    private Animator animator;

    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<Animator>();
        timer = jumpInterval;
    }

    protected override void Move()
    {
        bool grounded = Physics2D.OverlapCircle(groundCheck.position, 0.15f, groundLayer);
        UpdateAnimation(grounded);

        if (!grounded) return;

        // stop sliding after landing
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        timer -= Time.fixedDeltaTime;
        if (timer > 0f) return;
        timer = jumpInterval;

        // saw the player -> turn to him
        if (detection != null && detection.PlayerDetected)
        {
            bool playerOnRight = detection.Player.position.x > transform.position.x;
            if (playerOnRight != facingRight) Flip();
        }

        // stay on the platform
        Vector2 forward = facingRight ? Vector2.right : Vector2.left;
        bool groundAhead = Physics2D.Raycast(edgeCheck.position, Vector2.down, edgeRayLength, groundLayer);
        // wall check a bit above the feet
        Vector2 wallOrigin = (Vector2)groundCheck.position + Vector2.up * 0.4f;
        bool wallAhead = Physics2D.Raycast(wallOrigin, forward, wallRayLength, groundLayer);
        if (!groundAhead || wallAhead)
        {
            Flip();
            forward = -forward;
        }

        rb.linearVelocity = new Vector2(forward.x * jumpForce.x, jumpForce.y);
    }

    private void UpdateAnimation(bool grounded)
    {
        FrogState state = FrogState.Idle;
        if (!grounded) state = rb.linearVelocity.y > 0f ? FrogState.Jump : FrogState.Fall;
        animator.SetInteger("State", (int)state);
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x = -scale.x;
        transform.localScale = scale;
    }
}
