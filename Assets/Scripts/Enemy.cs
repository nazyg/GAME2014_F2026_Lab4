using UnityEngine;

// base class for every enemy
// next lab i can make new enemies (frog, eagle...) by extending this and only writing Move()
public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected int damage = 1;

    protected Rigidbody2D rb;
    protected SpriteRenderer spriteRenderer;
    protected PlayerDetection detection;   // optional, only enemies that need to see the player have it

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        detection = GetComponent<PlayerDetection>();
    }

    protected virtual void FixedUpdate()
    {
        Move();
    }

    // every enemy moves in its own way
    protected abstract void Move();

    // touching the player hurts him (stay so it works again after the invincible time)
    protected virtual void OnTriggerStay2D(Collider2D other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player != null)
        {
            player.TakeDamage(damage, transform.position);
        }
    }

    // same thing for enemies with a solid collider (like the frog)
    protected virtual void OnCollisionStay2D(Collision2D collision)
    {
        PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();
        if (player != null)
        {
            player.TakeDamage(damage, transform.position);
        }
    }
}
