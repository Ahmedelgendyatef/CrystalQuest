using UnityEngine;

/// <summary>
/// One script for every pickup prefab: Coin (1), Gem (5) and Heart (heal).
/// Changing <see cref="kind"/> in the prefab Inspector changes its value,
/// so we only need a single reusable Collectible prefab family.
/// </summary>
public class Collectible : MonoBehaviour
{
    public enum Kind { Coin, Gem, Heart }

    [Header("Pickup")]
    public Kind kind = Kind.Coin;
    public int value = 1;

    [Header("Feedback")]
    public GameObject pickupParticlesPrefab;
    public float spinSpeed = 3f;
    public float bobAmplitude = 0.12f;

    private SpriteRenderer spriteRenderer;
    private float baseY;
    private float phase;
    private Vector3 baseScale;
    private bool collected;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        baseY = transform.position.y;
        phase = Random.Range(0f, 6.28f);
        baseScale = transform.localScale;
    }

    private void Update()
    {
        if (collected) return;
        transform.position = new Vector3(
            transform.position.x,
            baseY + Mathf.Sin(Time.time * 2f + phase) * bobAmplitude,
            transform.position.z);

        if (spriteRenderer != null)
        {
            float squash = Mathf.Abs(Mathf.Cos(Time.time * spinSpeed + phase));
            Vector3 s = spriteRenderer.transform.localScale;
            s.x = baseScale.x * Mathf.Max(0.15f, squash) * Mathf.Sign(baseScale.x == 0 ? 1 : baseScale.x);
            spriteRenderer.transform.localScale = s;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        collected = true;
        var gm = GameManager.Instance;
        var audio = AudioManager.Instance;

        switch (kind)
        {
            case Kind.Coin:
                if (gm != null) gm.AddCoin(value);
                if (audio != null) audio.PlaySfx(audio.coinSfx);
                break;
            case Kind.Gem:
                if (gm != null) gm.AddCoin(value);
                if (audio != null) audio.PlaySfx(audio.gemSfx);
                break;
            case Kind.Heart:
                var player = other.GetComponent<PlayerController>();
                if (player != null) player.Heal(value);
                if (audio != null) audio.PlaySfx(audio.healSfx);
                break;
        }

        if (pickupParticlesPrefab != null)
            Instantiate(pickupParticlesPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
