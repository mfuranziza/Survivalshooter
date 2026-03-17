using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [Header("Shooting")]
    [SerializeField] private float fireRate = 0.3f;
    private float nextFireTime = 0f;

    [Header("Score")]
    private int score = 0;

    public event Action<int, int> OnHealthChanged;
    public event Action<int> OnScoreChanged;
    public event Action OnPlayerDied;

    void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.CurrentState != GameState.PLAYING) return;
        HandleShooting();
    }

    private void HandleShooting()
    {
        if (Time.time < nextFireTime) return;

        bool inputDetected = false;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                if (UnityEngine.EventSystems.EventSystem.current != null &&
                    !UnityEngine.EventSystems.EventSystem.current
                    .IsPointerOverGameObject(touch.fingerId))
                {
                    inputDetected = true;
                }
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (UnityEngine.EventSystems.EventSystem.current != null &&
                !UnityEngine.EventSystems.EventSystem.current
                .IsPointerOverGameObject())
            {
                inputDetected = true;
            }
        }

        if (!inputDetected) return;

        Shoot();
        nextFireTime = Time.time + fireRate;
    }

    private void Shoot()
{
    if (PoolManager.Instance == null) return;

    Camera mainCamera = Camera.main;
    if (mainCamera == null) return;

    // Raycast from center of screen to find what we are aiming at
    Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
    Vector3 targetPoint;

    if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        targetPoint = hit.point;
    else
        targetPoint = ray.GetPoint(100f);

    Vector3 spawnPosition = mainCamera.transform.position +
                            mainCamera.transform.forward * 0.5f;

    Vector3 direction = (targetPoint - spawnPosition).normalized;
    Quaternion spawnRotation = Quaternion.LookRotation(direction);

    GameObject bullet = PoolManager.Instance.Get(
        "PlayerBullet",
        spawnPosition,
        spawnRotation
    );

    if (bullet == null) return;

    if (AudioManager.Instance != null)
        AudioManager.Instance.PlaySFX(AudioManager.Instance.playerShootClip);

    Debug.Log("PlayerController: Shot fired toward " + targetPoint);
}

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        Debug.Log("PlayerController: Took " + amount +
                  " damage, health now " + currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.playerDeathClip);

        OnPlayerDied?.Invoke();

        if (GameManager.Instance != null)
            GameManager.Instance.TransitionToGAMEOVER();

        Debug.Log("PlayerController: Player died");
    }

    public void AddScore(int amount)
    {
        score += amount;
        OnScoreChanged?.Invoke(score);
        Debug.Log("PlayerController: Score is now " + score);
    }

    public int GetScore()
    {
        return score;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }
}