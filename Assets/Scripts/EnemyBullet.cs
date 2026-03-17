using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float lifetime = 4f;
    [SerializeField] private int damage = 20;

    private float spawnTime;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        spawnTime = Time.time;
        if (rb != null)
            rb.linearVelocity = transform.forward * speed;
    }

    void Update()
    {
        if (Time.time - spawnTime >= lifetime)
            ReturnToPool();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<EnemyBase>() != null) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(damage);
            ReturnToPool();
            return;
        }

        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (PoolManager.Instance != null)
            PoolManager.Instance.Return("EnemyBullet", gameObject);
        else
            gameObject.SetActive(false);
    }
}