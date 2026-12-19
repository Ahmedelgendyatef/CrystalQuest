using UnityEngine;

/// <summary>
/// Enemy projectile prefab logic: flies straight, hurts the player on
/// trigger contact, bursts and destroys itself on the ground or on timeout.
/// Launched by ShooterEnemy via <see cref="Launch"/>.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    public float lifetime = 5f;
    public GameObject impactParticlesPrefab;

    private Rigidbody2D rb;
    private bool spent;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    public void Launch(Vector2 velocity)
    {
        rb.velocity = velocity;
        if (velocity.x < 0f)
        {
            Vector3 s = transform.localScale;
            s.x = -Mathf.Abs(s.x);
            transform.localScale = s;
        }
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (spent) return;

        if (other.CompareTag("Player"))
        {
            var player = other.GetComponent<PlayerController>();
            if (player != null) player.TakeDamage(transform.position);
            Explode();
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Explode();
        }
    }

    private void Explode()
    {
        spent = true;
        if (impactParticlesPrefab != null)
            Instantiate(impactParticlesPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
