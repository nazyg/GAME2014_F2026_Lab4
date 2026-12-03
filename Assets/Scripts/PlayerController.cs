using UnityEngine;
using UnityEngine.InputSystem;

// moves the fox with the joystick, jumps with the jump button
// and picks the right animation (idle, run, jump, fall)
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 13f;

    [Header("Controls")]
    [SerializeField] private Joystick joystick;
    [SerializeField] private JumpButton jumpButton;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    // has to match the numbers in the "State" parameter in the animator
    private enum PlayerState { Idle = 0, Run = 1, Jump = 2, Fall = 3 }

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool isGrounded;
    private Vector3 respawnPoint;
    private float controlLockTimer; // after getting hit we cant move for a moment

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // first respawn point is where the player starts
        respawnPoint = transform.position;
    }

    void Update()
    {
        // small circle under the feet to see if we are on the ground (tiles or the box)
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // got knocked back, wait before the controls work again
        if (controlLockTimer > 0f)
        {
            controlLockTimer -= Time.deltaTime;
            UpdateAnimation(0f);
            return;
        }

        // left / right from the joystick
        float x = joystick.Horizontal;

        // keyboard too (A/D or arrows) so i can test on the pc with one mouse
        Keyboard kb = Keyboard.current;
        if (kb != null && x == 0f)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x = -1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x = 1f;
        }
        rb.linearVelocity = new Vector2(x * moveSpeed, rb.linearVelocity.y);

        // turn the fox to the way it is moving
        if (x > 0.01f) spriteRenderer.flipX = false;
        else if (x < -0.01f) spriteRenderer.flipX = true;

        // jump only if we are on the ground
        bool jumpPressed = jumpButton.WasPressed();
        if (kb != null && kb.spaceKey.wasPressedThisFrame) jumpPressed = true; // space = jump

        if (jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            SoundManager.Instance.Play(SoundManager.Sound.Jump);
        }

        UpdateAnimation(x);
    }

    private void UpdateAnimation(float x)
    {
        PlayerState state;

        if (!isGrounded)
        {
            // going up = jump, going down = fall
            if (rb.linearVelocity.y > 0.1f) state = PlayerState.Jump;
            else state = PlayerState.Fall;
        }
        else if (Mathf.Abs(x) > 0.1f)
        {
            state = PlayerState.Run;
        }
        else
        {
            state = PlayerState.Idle;
        }

        animator.SetInteger("State", (int)state);
    }

    // checkpoint calls this
    public void SetCheckpoint(Vector3 point)
    {
        respawnPoint = point;
    }

    // player health calls this when an enemy hits us
    public void Knockback(Vector2 force)
    {
        rb.linearVelocity = force;
        controlLockTimer = 0.3f;
    }

    // dead plane calls this
    public void Respawn()
    {
        transform.SetParent(null); // in case we were standing on a moving platform
        transform.position = respawnPoint;
        rb.linearVelocity = Vector2.zero;
    }

    // so i can see the ground check circle in the scene view
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
