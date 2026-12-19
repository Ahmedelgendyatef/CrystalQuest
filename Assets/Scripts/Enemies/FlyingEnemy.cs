using UnityEngine;

/// <summary>
/// Flying enemy (bee): horizontal patrol + sine-wave hover, no gravity.
/// </summary>
public class FlyingEnemy : EnemyBase
{
    public float patrolSpeed = 2.2f;
    public float patrolRange = 3f;
    public float hoverAmplitude = 0.35f;
    public float hoverSpeed = 3f;

    private Vector3 startPosition;
    private bool movingRight;

    protected override void Awake()
    {
        base.Awake();
        startPosition = transform.position;
    }

    protected override void MoveBehaviour()
    {
        float minX = startPosition.x - patrolRange;
        float maxX = startPosition.x + patrolRange;

        if (transform.position.x <= minX) movingRight = true;
        else if (transform.position.x >= maxX) movingRight = false;

        int dir = movingRight ? 1 : -1;
        FaceDirection(dir);

        float hover = Mathf.Sin(Time.time * hoverSpeed) * hoverAmplitude;
        Vector2 target = new Vector2(
            startPosition.x + (movingRight ? 1 : -1) *
                ((transform.position.x - startPosition.x) * dir + patrolSpeed * Time.fixedDeltaTime),
            startPosition.y + hover);
        // Simpler stable patrol: move toward the current end point.
        target.x = transform.position.x + dir * patrolSpeed * Time.fixedDeltaTime;
        target.x = Mathf.Clamp(target.x, minX, maxX);
        rb.MovePosition(target);
    }
}
