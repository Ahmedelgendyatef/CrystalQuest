using UnityEngine;

/// <summary>
/// Kinematic moving platform ping-ponging between its start point and
/// start + travel using Rigidbody2D.MovePosition (physics-friendly,
/// carries the player standing on it).
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    public Vector3 travel = new Vector3(4f, 0f, 0f);
    public float speed = 0.8f;
    public float phase = 0f;

    private Rigidbody2D rb;
    private Vector3 startPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        startPosition = transform.position;
    }

    private void FixedUpdate()
    {
        float k = 0.5f + 0.5f * Mathf.Sin(Time.time * speed + phase);
        Vector3 target = startPosition + travel * k;
        Vector2 delta = (Vector2)target - rb.position;
        rb.velocity = delta / Mathf.Max(Time.fixedDeltaTime, 0.0001f);
        rb.MovePosition(target);
    }
}
