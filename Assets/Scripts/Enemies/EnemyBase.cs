using UnityEngine;

/// <summary>
/// Shared enemy behaviour: subclasses define movement, the base class
/// handles stomp-to-kill vs side-damage, death particles and sound.
/// </summary>
public abstract class EnemyBase : MonoBehaviour
{
    [Header("Enemy")]
    public bool canBeStomped = true;
    public GameObject deathParticlesPrefab;

    protected Rigidbody2D rb;
    protected Animator animator;
    protected SpriteRenderer spriteRenderer;
    protected bool isDead;
    protected int facing = -1; // most sprites face left by default

    protected static readonly int DeadParam = Animator.StringToHash("Dead");

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    protected abstract void MoveBehaviour();

    protected virtual void FixedUpdate()
    {
        if (!isDead) MoveBehaviour();
    }

    protected virtual void FaceDirection(int dir)
    {
        if (dir == 0 || dir == facing) return;
        facing = dir;
        if (spriteRenderer != null)
        {
            Vector3 s = spriteRenderer.transform.localScale;
            s.x = Mathf.Abs(s.x) * facing;
            spriteRenderer.transform.localScale = s;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;
        if (!collision.gameObject.CompareTag("Player")) return;

        var player = collision.gameObject.GetComponent<PlayerController>();
        if (player == null) return;

        bool stomping = canBeStomped
            && player.GetComponent<Rigidbody2D>().velocity.y < -1f
            && collision.transform.position.y > transform.position.y + 0.15f;

        if (stomping)
        {
            Die();
            player.Bounce(9f);
        }
        else
        {
            player.TakeDamage(transform.position);
        }
    }

    protected virtual void Die()
    {
        if (isDead) return;
        isDead = true;

        if (animator != null) animator.SetBool(DeadParam, true);

        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        if (rb != null) rb.velocity = Vector2.zero;

        if (deathParticlesPrefab != null)
            Instantiate(deathParticlesPrefab, transform.position, Quaternion.identity);
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySfx(AudioManager.Instance.stompSfx);

        Destroy(gameObject, 0.45f);
    }
}
