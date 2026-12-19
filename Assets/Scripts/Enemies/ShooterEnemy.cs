using UnityEngine;

/// <summary>
/// Stationary enemy (barnacle) that faces the player and periodically
/// fires a projectile prefab toward them. Demonstrates Prefab
/// instantiation from gameplay code.
/// </summary>
public class ShooterEnemy : EnemyBase
{
    [Header("Shooting")]
    public GameObject projectilePrefab;
    public Transform muzzle;
    public float fireInterval = 2.4f;
    public float projectileSpeed = 7f;
    public float detectionRange = 8f;

    private float timer;
    private Transform player;

    private static readonly int ShootParam = Animator.StringToHash("Shoot");

    protected override void Awake()
    {
        base.Awake();
        canBeStomped = false; // spiky: touching it always hurts
        timer =Random.Range(0.6f, 1.4f);
    }

    private void Start()
    {
        var found = GameObject.FindWithTag("Player");
        if (found != null) player = found.transform;
    }

    protected override void MoveBehaviour()
    {
        if (player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);
        if (dist > detectionRange) return;

        FaceDirection(player.position.x >= transform.position.x ? 1 : -1);

        timer -= Time.fixedDeltaTime;
        if (timer <= 0f)
        {
            timer = fireInterval;
            Shoot();
        }
    }

    private void Shoot()
    {
        if (projectilePrefab == null || muzzle == null) return;

        GameObject shot = Instantiate(projectilePrefab, muzzle.position, Quaternion.identity);
        var projectile = shot.GetComponent<Projectile>();
        if (projectile != null)
            projectile.Launch(Vector2.right * (facing * projectileSpeed));

        if (animator != null) animator.SetTrigger(ShootParam);
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySfx(AudioManager.Instance.shootSfx);
    }
}
