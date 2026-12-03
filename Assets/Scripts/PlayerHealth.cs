using UnityEngine;

// player health, gets hurt by enemies
// shakes the camera, pushes the player back and blinks for a bit
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invincibleTime = 1f;
    [SerializeField] private Vector2 knockback = new Vector2(6f, 8f);
    [SerializeField] private HealthBar healthBar;

    private int health;
    private float invincibleTimer;
    private PlayerController controller;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        health = maxHealth;
        controller = GetComponent<PlayerController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        healthBar.SetHealth(health, maxHealth);
    }

    void Update()
    {
        if (invincibleTimer > 0f)
        {
            invincibleTimer -= Time.deltaTime;

            // blink red while invincible
            bool red = Mathf.FloorToInt(invincibleTimer * 10f) % 2 == 0;
            spriteRenderer.color = red ? new Color(1f, 0.4f, 0.4f) : Color.white;

            if (invincibleTimer <= 0f) spriteRenderer.color = Color.white;
        }
    }

    public void TakeDamage(int amount, Vector3 hitFrom)
    {
        // just got hit, cant get hit again yet
        if (invincibleTimer > 0f) return;

        health -= amount;
        invincibleTimer = invincibleTime;
        Debug.Log("Player hit! health = " + health);
        SoundManager.Instance.Play(SoundManager.Sound.Hurt);

        // perlin camera shake
        if (CameraShake.Instance != null) CameraShake.Instance.Shake();

        // push away from the enemy
        float dir = transform.position.x < hitFrom.x ? -1f : 1f;
        controller.Knockback(new Vector2(dir * knockback.x, knockback.y));

        // no health left -> back to the last checkpoint with full health
        if (health <= 0)
        {
            controller.Respawn();
            health = maxHealth;
        }

        healthBar.SetHealth(health, maxHealth);
    }
}
