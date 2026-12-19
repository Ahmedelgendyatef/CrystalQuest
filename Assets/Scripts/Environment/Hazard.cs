using UnityEngine;

/// <summary>Spikes / saw blades / lava: touching damages the player.</summary>
[RequireComponent(typeof(Collider2D))]
public class Hazard : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        var player = other.GetComponent<PlayerController>();
        if (player != null)
            player.TakeDamage(transform.position);
    }
}
