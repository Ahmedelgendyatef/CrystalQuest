using System.Collections;
using UnityEngine;

/// <summary>Bounce pad: launches the player and squashes its sprite.</summary>
[RequireComponent(typeof(Collider2D))]
public class Spring : MonoBehaviour
{
    public float springForce = 17f;
    public Sprite pressedSprite;

    private SpriteRenderer spriteRenderer;
    private Sprite normalSprite;
    private bool busy;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) normalSprite = spriteRenderer.sprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (busy) return;
        if (!other.CompareTag("Player")) return;

        var player = other.GetComponent<PlayerController>();
        if (player == null) return;

        player.Bounce(springForce);
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySfx(AudioManager.Instance.springSfx);
        StartCoroutine(Squash());
    }

    private IEnumerator Squash()
    {
        busy = true;
        if (spriteRenderer != null && pressedSprite != null)
            spriteRenderer.sprite = pressedSprite;
        yield return new WaitForSeconds(0.15f);
        if (spriteRenderer != null) spriteRenderer.sprite = normalSprite;
        busy = false;
    }
}
