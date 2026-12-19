using System.Collections;
using UnityEngine;

/// <summary>
/// Responsive 2D platformer controller:
/// - horizontal run with instant camera-friendly acceleration smoothing
/// - coyote time + jump buffering (feels good, easy to explain)
/// - damage with brief invincibility + knockback, fall respawn
/// - drives the Animator (Speed / VerticalVelocity / Grounded / Hurt)
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12.5f;
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundRadius = 0.25f;
    public LayerMask groundLayer;

    [Header("Health")]
    public int maxHealth = 3;
    public float invincibleSeconds = 1.2f;
    public float fallKillY = -12f;

    public int Health { get; private set; }
    public bool IsDead { get; private set; }

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float moveInput;
    private float lastGroundedTime;
    private float jumpPressedTime = -10f;
    private float invincibleUntil;
    private Vector3 respawnPoint;
    private int facing = 1;

    private static readonly int SpeedParam = Animator.StringToHash("Speed");
    private static readonly int VerticalParam = Animator.StringToHash("VerticalVelocity");
    private static readonly int GroundedParam = Animator.StringToHash("Grounded");
    private static readonly int HurtParam = Animator.StringToHash("Hurt");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        Health = maxHealth;
        respawnPoint = transform.position;
    }

    private void Start()
    {
        if (UIManager.Instance != null) UIManager.Instance.RefreshHUD();
    }

    private void Update()
    {
        if (IsDead) return;

        moveInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetButtonDown("Jump"))
            jumpPressedTime = Time.time;

        bool grounded = IsGrounded();
        if (grounded) lastGroundedTime = Time.time;

        if (animator != null)
        {
            animator.SetFloat(SpeedParam, Mathf.Abs(moveInput));
            animator.SetFloat(VerticalParam, rb.velocity.y);
            animator.SetBool(GroundedParam, grounded);
        }

        if (transform.position.y < fallKillY)
            FallDownPit();

        // Blink while invincible so the player can see the feedback.
        if (spriteRenderer != null)
        {
            bool invincible = Time.time < invincibleUntil;
            spriteRenderer.enabled = !invincible || Mathf.FloorToInt(Time.time * 12f) % 2 == 0;
        }
    }

    private void FixedUpdate()
    {
        if (IsDead) return;

        // Smooth horizontal velocity, keep vertical physics untouched.
        float targetVelocityX = moveInput * moveSpeed;
        rb.velocity = new Vector2(
            Mathf.Lerp(rb.velocity.x, targetVelocityX, 0.35f),
            rb.velocity.y);

        // Flip the sprite to face the run direction.
        if (moveInput > 0.01f) facing = 1;
        else if (moveInput < -0.01f) facing = -1;
        if (spriteRenderer != null)
        {
            Vector3 s = spriteRenderer.transform.localScale;
            s.x = Mathf.Abs(s.x) * facing;
            spriteRenderer.transform.localScale = s;
        }

        // Jump with coyote time + input buffer.
        bool canJump = Time.time - lastGroundedTime <= coyoteTime;
        bool buffered = Time.time - jumpPressedTime <= jumpBufferTime;
        if (canJump && buffered)
        {
            jumpPressedTime = -10f;
            lastGroundedTime = -10f;
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySfx(AudioManager.Instance.jumpSfx);
        }
    }

    public bool IsGrounded()
    {
        if (groundCheck == null) return false;
        return Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
    }

    /// <summary>Called by enemies when stomped and by springs.</summary>
    public void Bounce(float force)
    {
        rb.velocity = new Vector2(rb.velocity.x, force);
    }

    public void TakeDamage(Vector2 fromPosition)
    {
        if (IsDead || Time.time < invincibleUntil) return;

        Health--;
        invincibleUntil = Time.time + invincibleSeconds;
        if (UIManager.Instance != null) UIManager.Instance.RefreshHUD();
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySfx(AudioManager.Instance.hurtSfx);

        if (Health <= 0)
        {
            Die();
            return;
        }

        if (animator != null)
        {
            animator.SetTrigger(HurtParam);
            StartCoroutine(ClearHurtAfter(0.25f));
        }

        float knockDir = transform.position.x >= fromPosition.x ? 1f : -1f;
        rb.velocity = new Vector2(knockDir * 5f, 7f);
    }

    private IEnumerator ClearHurtAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (animator != null) animator.ResetTrigger(HurtParam);
    }

    public void Heal(int amount)
    {
        Health = Mathf.Min(maxHealth, Health + amount);
        if (UIManager.Instance != null) UIManager.Instance.RefreshHUD();
    }

    private void FallDownPit()
    {
        Health--;
        if (UIManager.Instance != null) UIManager.Instance.RefreshHUD();
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySfx(AudioManager.Instance.hurtSfx);

        if (Health <= 0)
        {
            Die();
            return;
        }
        rb.velocity = Vector2.zero;
        transform.position = respawnPoint;
        invincibleUntil = Time.time + invincibleSeconds;
    }

    private void Die()
    {
        IsDead = true;
        rb.velocity = Vector2.zero;
        rb.simulated = false;
        if (animator != null) animator.SetTrigger(HurtParam);
        if (GameManager.Instance != null) GameManager.Instance.PlayerDied();
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
}
