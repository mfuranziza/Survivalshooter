using UnityEngine;

public class ShooterEnemy : EnemyBase
{
    [SerializeField] private float stopDistance = 5f;
    [SerializeField] private Transform firePoint;
    private Animator animator;

    protected override void Start()
    {
        maxHealth = 100f;
        moveSpeed = 2.0f;
        scoreValue = 100;
        damage = 20;
        attackRange = 8.0f;
        attackCooldown = 2.0f;

        animator = GetComponentInChildren<Animator>();

        base.Start();
    }

    protected override void MoveTowardPlayer()
    {
        Camera mainCamera = Camera.main;
        Vector3 target = mainCamera != null ?
                         mainCamera.transform.position :
                         (playerTransform != null ?
                         playerTransform.position : Vector3.zero);

        // Keep movement on ground level
        Vector3 targetFlat = new Vector3(
            target.x,
            transform.position.y,
            target.z
        );

        float distanceToTarget = Vector3.Distance(
            transform.position, targetFlat);

        Vector3 direction = (targetFlat - transform.position).normalized;

        if (direction == Vector3.zero) return;

        if (distanceToTarget <= stopDistance)
        {
            // Stop moving but keep facing player
            transform.rotation = Quaternion.LookRotation(direction);

            if (animator != null)
                animator.SetBool("IsWalking", false);

            return;
        }

        // Move toward player
        transform.position += direction * moveSpeed * Time.deltaTime;

        // Face toward player
        transform.rotation = Quaternion.LookRotation(direction);

        if (animator != null)
            animator.SetBool("IsWalking", true);
    }

    protected override void Attack()
    {
        if (PoolManager.Instance == null) return;

        Camera mainCamera = Camera.main;
        Vector3 targetPosition = mainCamera != null ?
                                 mainCamera.transform.position :
                                 (playerTransform != null ?
                                 playerTransform.position : Vector3.zero);

        if (animator != null)
            animator.SetTrigger("Attack");

        Transform spawnPoint = firePoint != null ? firePoint : transform;

        // Direction from fire point toward player
        Vector3 direction = (targetPosition - spawnPoint.position).normalized;

        if (direction == Vector3.zero) return;

        Quaternion bulletRotation = Quaternion.LookRotation(direction);

        GameObject bullet = PoolManager.Instance.Get(
            "EnemyBullet",
            spawnPoint.position,
            bulletRotation
        );

        if (bullet == null) return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.enemyShootClip);

        Debug.Log("ShooterEnemy: Fired bullet toward player");
    }

    protected override void Die(bool giveScore = true)
    {
        if (animator != null)
            animator.SetTrigger("Die");

        base.Die(giveScore);
    }
}