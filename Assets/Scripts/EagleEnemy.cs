using UnityEngine;

// eagle enemy: flies left and right between two limits
// when it sees the player (PlayerDetection) it dives at him,
// but it never leaves its patrol area
public class EagleEnemy : Enemy
{
    [SerializeField] private float patrolDistance = 4f;  // how far left/right from the start
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 3.5f;

    private Vector2 startPosition;
    private float leftLimit;
    private float rightLimit;
    private bool movingRight = true;

    protected override void Awake()
    {
        base.Awake();
        startPosition = transform.position;
        leftLimit = startPosition.x - patrolDistance;
        rightLimit = startPosition.x + patrolDistance;
    }

    protected override void Move()
    {
        Vector2 target;
        float speed;

        if (detection != null && detection.PlayerDetected)
        {
            // dive at the player but stay inside the limits
            target = detection.Player.position;
            target.x = Mathf.Clamp(target.x, leftLimit, rightLimit);
            speed = chaseSpeed;
        }
        else
        {
            // normal patrol at the start height, turn at the limits
            if (movingRight && rb.position.x >= rightLimit) movingRight = false;
            else if (!movingRight && rb.position.x <= leftLimit) movingRight = true;

            target = new Vector2(movingRight ? rightLimit : leftLimit, startPosition.y);
            speed = patrolSpeed;
        }

        Vector2 newPosition = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);

        // face the way it is flying (sprite looks left)
        float dx = newPosition.x - rb.position.x;
        if (dx > 0.001f) spriteRenderer.flipX = true;
        else if (dx < -0.001f) spriteRenderer.flipX = false;

        rb.MovePosition(newPosition);
    }

    // show the patrol limits in the scene view
    void OnDrawGizmosSelected()
    {
        float y = Application.isPlaying ? startPosition.y : transform.position.y;
        float x = Application.isPlaying ? startPosition.x : transform.position.x;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(new Vector3(x - patrolDistance, y), new Vector3(x + patrolDistance, y));
    }
}
