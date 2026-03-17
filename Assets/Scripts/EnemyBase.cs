using UnityEngine;
using System.Collections;

public abstract class EnemyBase : MonoBehaviour
{
    [Header("Stats")]
    protected float maxHealth = 60f;
    protected float moveSpeed = 3f;
    protected int scoreValue = 50;
    protected int damage = 15;
    protected float attackRange = 1.5f;
    protected float attackCooldown = 1f;

    protected float currentHealth;
    protected bool isDead = false;
    protected bool canAttack = true;
    protected Transform playerTransform;

    protected virtual void Start()
    {
        currentHealth = maxHealth;

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
            playerTransform = player.transform;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.enemySpawnClip);
    }

    protected virtual void Update()
    {
        if (isDead) return;
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.CurrentState != GameState.PLAYING) return;

        Camera mainCamera = Camera.main;
        Vector3 targetPosition = mainCamera != null ?
                                 mainCamera.transform.position :
                                 (playerTransform != null ?
                                 playerTransform.position : Vector3.zero);

        float distanceToTarget = Vector3.Distance(
            transform.position, targetPosition);

        if (distanceToTarget <= attackRange)
        {
            if (canAttack)
                StartCoroutine(AttackCoroutine());
        }
        else
        {
            MoveTowardPlayer();
        }
    }

    protected virtual void MoveTowardPlayer()
    {
        Camera mainCamera = Camera.main;
        Vector3 target = mainCamera != null ?
                         mainCamera.transform.position :
                         (playerTransform != null ?
                         playerTransform.position : Vector3.zero);

        Vector3 targetFlat = new Vector3(
            target.x,
            transform.position.y,
            target.z
        );

        Vector3 direction = (targetFlat - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;
        transform.LookAt(targetFlat);
    }

    private IEnumerator AttackCoroutine()
    {
        canAttack = false;
        Attack();
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    protected abstract void Attack();

    public virtual void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        Debug.Log(gameObject.name + " took " + amount +
                  " damage, health remaining: " + currentHealth);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.enemyDamageClip);

        if (currentHealth <= 0f)
            Die();
    }

    protected virtual void Die(bool giveScore = true)
    {
        if (isDead) return;
        isDead = true;

        if (giveScore)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
                player.AddScore(scoreValue);
        }

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.enemyDeathClip);

        if (SpawnManager.Instance != null)
            SpawnManager.Instance.OnEnemyDied(gameObject);

        Destroy(gameObject);
    }

    public void ForceKill()
    {
        Die(false);
    }
}