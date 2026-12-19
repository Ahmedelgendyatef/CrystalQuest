using UnityEngine;

/// <summary>
/// Ground enemy that patrols back and forth between two points
/// (start point +/- patrolRange) and flips at each end. Slime / snail.
/// </summary>
public class EnemyPatrol : EnemyBase
{
    public float patrolSpeed = 1.6f;
    public float patrolRange = 2.5f;

    private Vector3 startPosition;
    private bool movingRight;

    protected override void Awake()
    {
        base.Awake();
        startPosition = transform.position;
        movingRight = false;
        FaceDirection(-1);
    }

    protected override void MoveBehaviour()
    {
        float minX = startPosition.x - patrolRange;
        float maxX = startPosition.x + patrolRange;

        if (transform.position.x <= minX) movingRight = true;
        else if (transform.position.x >= maxX) movingRight = false;

        int dir = movingRight ? 1 : -1;
        FaceDirection(dir);

        Vector2 next = rb.position + Vector2.right * (dir * patrolSpeed * Time.fixedDeltaTime);
        rb.MovePosition(next);
    }
}
