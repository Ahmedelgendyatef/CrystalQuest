using UnityEngine;

/// <summary>
/// Level exit. Touching it asks the GameManager to complete the level
/// (only succeeds once enough coins were collected, see coinsToWin).
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class GoalFlag : MonoBehaviour
{
    public GameObject celebrationParticlesPrefab;

    private bool triggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        var gm = GameManager.Instance;
        if (gm != null && gm.TryCompleteLevel())
        {
            triggered = true;
            GetComponent<Collider2D>().enabled = false;
            if (celebrationParticlesPrefab != null)
                Instantiate(celebrationParticlesPrefab, transform.position + Vector3.up, Quaternion.identity);
        }
    }
}
