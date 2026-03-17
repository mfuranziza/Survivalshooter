using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }

    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject meleeEnemyPrefab;
    [SerializeField] private GameObject shooterEnemyPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float waveInterval = 8f;
    [SerializeField] private int initialEnemiesPerWave = 2;
    [SerializeField] private float spawnRadius = 3f;

    private int currentWave = 0;
    private List<GameObject> activeEnemies = new List<GameObject>();
    private Transform spawnCenter;
    private Coroutine spawnCoroutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
{
    if (spawnCenter == null)
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            spawnCenter = player.transform;
            Debug.Log("SpawnManager: Using player as spawn center");
        }
        else
        {
            Debug.LogWarning("SpawnManager: No Player found");
        }
    }

    // Force start spawning for editor testing
    Debug.Log("SpawnManager: Current state is " +
              GameManager.Instance.CurrentState);
}

    void OnEnable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
    }

    void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
    }

    private void HandleGameStateChanged(GameState newState)
    {
        if (newState == GameState.PLAYING)
            StartSpawning();
        else if (newState == GameState.GAME_OVER)
        {
            StopSpawning();
            WipeAllEnemies();
        }
    }

    public void SetSpawnCenter(Transform center)
    {
        if (center == null) return;
        spawnCenter = center;
        Debug.Log("SpawnManager: Spawn center set to " + center.position);
    }

    private void StartSpawning()
    {
        currentWave = 0;

        if (meleeEnemyPrefab == null)
        {
            Debug.LogError("SpawnManager: MeleeEnemy prefab not assigned");
            return;
        }

        if (shooterEnemyPrefab == null)
        {
            Debug.LogError("SpawnManager: ShooterEnemy prefab not assigned");
            return;
        }

        if (spawnCoroutine != null)
            StopCoroutine(spawnCoroutine);

        spawnCoroutine = StartCoroutine(SpawnWaves());
    }

    private void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    private IEnumerator SpawnWaves()
{
    yield return new WaitForSeconds(2f);

    while (GameManager.Instance != null &&
           GameManager.Instance.CurrentState == GameState.PLAYING)
    {
        currentWave++;

        Debug.Log("SpawnManager: Wave " + currentWave + " starting");

        // Always spawn at least one of each type
        SpawnSpecificEnemy(false); // melee
        yield return new WaitForSeconds(0.8f);
        SpawnSpecificEnemy(true);  // shooter
        yield return new WaitForSeconds(0.8f);

        // Spawn extras based on wave number
        int extraCount = currentWave / 3;
        for (int i = 0; i < extraCount; i++)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(0.8f);
        }

        yield return new WaitForSeconds(waveInterval);
    }
}

    private void SpawnEnemy()
{
    float shooterChance = currentWave >= 5 ? 0.5f : 0.3f;
    bool spawnShooter = Random.value <= shooterChance;
    GameObject prefab = spawnShooter ? shooterEnemyPrefab : meleeEnemyPrefab;

    if (prefab == null)
    {
        Debug.LogError("SpawnManager: Prefab is null");
        return;
    }

    Camera mainCamera = Camera.main;
    Vector3 center = spawnCenter != null ? spawnCenter.position : Vector3.zero;
    Vector3 forward = Vector3.forward;

    if (mainCamera != null)
    {
        forward = mainCamera.transform.forward;
        forward.y = 0;
        forward.Normalize();
    }

    float randomAngle = Random.Range(-45f, 45f);
    Quaternion rot = Quaternion.AngleAxis(randomAngle, Vector3.up);
    Vector3 spawnDirection = rot * forward;

    float groundY = spawnCenter != null ? spawnCenter.position.y : 0f;
groundY += 0f; // Adjust this value if enemies float or sink into ground

    Vector3 spawnPos = new Vector3(
        center.x + spawnDirection.x * spawnRadius,
        groundY,
        center.z + spawnDirection.z * spawnRadius
    );

    GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);
    if (enemy == null) return;

    activeEnemies.Add(enemy);
    Debug.Log("SpawnManager: Spawned " + enemy.name + " at " + spawnPos);
}

private void SpawnSpecificEnemy(bool isShooter)
{
    GameObject prefab = isShooter ? shooterEnemyPrefab : meleeEnemyPrefab;

    if (prefab == null)
    {
        Debug.LogError("SpawnManager: Prefab is null for isShooter=" + isShooter);
        return;
    }

    Camera mainCamera = Camera.main;
    Vector3 center = spawnCenter != null ? spawnCenter.position : Vector3.zero;
    Vector3 forward = Vector3.forward;

    if (mainCamera != null)
    {
        center = mainCamera.transform.position;
        forward = mainCamera.transform.forward;
        forward.y = 0;
        forward.Normalize();
    }

    float randomAngle = Random.Range(-45f, 45f);
    Quaternion rot = Quaternion.AngleAxis(randomAngle, Vector3.up);
    Vector3 spawnDirection = rot * forward;
    float groundY = spawnCenter != null ? spawnCenter.position.y : 0f;

    Vector3 spawnPos = new Vector3(
        center.x + spawnDirection.x * spawnRadius,
        groundY,
        center.z + spawnDirection.z * spawnRadius
    );

    GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);
    if (enemy == null) return;

    activeEnemies.Add(enemy);
    Debug.Log("SpawnManager: Spawned " + enemy.name + " at " + spawnPos);
}
    public void OnEnemyDied(GameObject enemy)
    {
        if (enemy == null) return;
        if (activeEnemies.Contains(enemy))
            activeEnemies.Remove(enemy);
    }

    private void WipeAllEnemies()
    {
        List<GameObject> toWipe = new List<GameObject>(activeEnemies);

        foreach (GameObject enemy in toWipe)
        {
            if (enemy == null) continue;
            EnemyBase eb = enemy.GetComponent<EnemyBase>();
            if (eb != null)
                eb.ForceKill();
            else
                Destroy(enemy);
        }

        activeEnemies.Clear();
    }

    public int GetActiveEnemyCount() => activeEnemies.Count;
    public int GetCurrentWave() => currentWave;
}