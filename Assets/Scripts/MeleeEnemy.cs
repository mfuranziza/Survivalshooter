using UnityEngine;

public class MeleeEnemy : EnemyBase
{
    private Animator animator;

    protected override void Start()
    {
        maxHealth = 60f;
        moveSpeed = 3.5f;
        scoreValue = 50;
        damage = 15;
        attackRange = 1.5f;
        attackCooldown = 1.0f;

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

        Vector3 direction = (targetFlat - transform.position).normalized;

        // Only move if we have a valid direction
        if (direction == Vector3.zero) return;

        transform.position += direction * moveSpeed * Time.deltaTime;

        // Face toward player
        transform.rotation = Quaternion.LookRotation(direction);

        if (animator != null)
            animator.SetBool("IsWalking", true);
    }

    protected override void Attack()
    {
        Camera mainCamera = Camera.main;
        Vector3 targetPosition = mainCamera != null ?
                                 mainCamera.transform.position :
                                 (playerTransform != null ?
                                 playerTransform.position : Vector3.zero);

        float distanceToTarget = Vector3.Distance(
            transform.position, targetPosition);

        if (distanceToTarget > attackRange) return;

        if (animator != null)
        {
            animator.SetBool("IsWalking", false);
            animator.SetTrigger("Attack");
        }

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
            player.TakeDamage(damage);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.enemyDamageClip);

        Debug.Log("MeleeEnemy: Attacked player for " + damage + " damage");
    }

    protected override void Die(bool giveScore = true)
    {
        if (animator != null)
            animator.SetTrigger("Die");

        base.Die(giveScore);
    }
}