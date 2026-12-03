using UnityEngine;

// lets an enemy "see" the player
// 1. sensing: is the player close enough (inside the detection range)
// 2. LOS: draw a line to the player, if a wall/ground is in the way we cant see him
public class PlayerDetection : MonoBehaviour
{
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private LayerMask obstacleLayer;   // ground tiles block the view

    private Transform player;

    public bool PlayerDetected { get; private set; }
    public Transform Player { get { return player; } }

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        PlayerDetected = false;

        // sensing
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance > detectionRange) return;

        // line of sight
        RaycastHit2D hit = Physics2D.Linecast(transform.position, player.position, obstacleLayer);
        PlayerDetected = (hit.collider == null);
    }

    // yellow circle = range, green line = can see the player, red = blocked
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        if (player != null)
        {
            Gizmos.color = PlayerDetected ? Color.green : Color.red;
            Gizmos.DrawLine(transform.position, player.position);
        }
    }
}
