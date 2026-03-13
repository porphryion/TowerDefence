using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject enemyPrefab;

    [Header("Wave Settings")]
    [Tooltip("Enemies spawned in wave 1.")]
    public int initialEnemiesPerWave = 10;
    [Tooltip("Enemy count multiplier per wave. ~1.2 reaches 10,000 around wave 40.")]
    public float waveScaleMultiplier = 1.2f;
    [Tooltip("Seconds of pause between waves.")]
    public float timeBetweenWaves = 5f;
    [Tooltip("Seconds between individual spawns within a wave.")]
    public float spawnInterval = 0.1f;

    [Header("Enemy Stats — Wave 1 Base Values")]
    public float baseHealth = 50f;
    public float baseSpeed = 2f;
    public float baseDamage = 10f;

    [Header("Enemy Stats — Growth Per Wave")]
    public float healthPerWave = 15f;
    public float speedPerWave = 0.05f;
    public float damagePerWave = 2f;

    [Header("Pool Settings")]
    public int initialPoolSize = 200;

    [Header("Runtime Info (read-only)")]
    [SerializeField] private int _currentWave = 0;
    [SerializeField] private int _activeEnemies = 0;

    private Queue<GameObject> _pool = new Queue<GameObject>();
    private Camera _mainCamera;

    void Start()
    {
        _mainCamera = Camera.main;
        InitializePool();
        StartCoroutine(SpawnWaves());
    }

    // ── Pool ─────────────────────────────────────────────────────────────────

    void InitializePool()
    {
        for (int i = 0; i < initialPoolSize; i++)
            AddToPool();
    }

    void AddToPool()
    {
        GameObject obj = Instantiate(enemyPrefab);
        obj.SetActive(false);

        if (obj.GetComponent<Enemy>() == null)
            obj.AddComponent<Enemy>();

        _pool.Enqueue(obj);
    }

    GameObject GetFromPool()
    {
        if (_pool.Count == 0)
            AddToPool();
        return _pool.Dequeue();
    }

    public void ReturnToPool(GameObject enemy)
    {
        enemy.SetActive(false);
        _pool.Enqueue(enemy);
        _activeEnemies--;
    }

    // ── Waves ─────────────────────────────────────────────────────────────────

    IEnumerator SpawnWaves()
    {
        while (true)
        {
            _currentWave++;
            if (Base.Instance != null)
                Base.Instance.ResetFlashCharges();
            int count = Mathf.RoundToInt(initialEnemiesPerWave * Mathf.Pow(waveScaleMultiplier, _currentWave - 1));

            float health = baseHealth + healthPerWave * (_currentWave - 1);
            float speed  = baseSpeed  + speedPerWave  * (_currentWave - 1);
            float dmg    = baseDamage + damagePerWave  * (_currentWave - 1);

            Debug.Log($"[Spawner] Wave {_currentWave} — {count} enemies  HP:{health:0}  SPD:{speed:0.0}  DMG:{dmg:0}");

            for (int i = 0; i < count; i++)
            {
                SpawnEnemy(health, speed, dmg);
                yield return new WaitForSeconds(spawnInterval);
            }

            // Wait for all enemies to die or return to pool
            yield return new WaitUntil(() => _activeEnemies <= 0);

            // Show upgrades after wave 2+
            if (_currentWave >= 2 && UpgradeManager.Instance != null)
            {
                UpgradeManager.Instance.ShowUpgrades();
                yield return new WaitUntil(() => !UpgradeManager.Instance.IsUpgradeActive);
            }

            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    void SpawnEnemy(float health, float speed, float dmg)
    {
        GameObject obj = GetFromPool();
        obj.transform.position = RandomBorderPosition();
        obj.SetActive(true);

        obj.GetComponent<Enemy>().Initialize(this, health, speed, dmg);
        _activeEnemies++;
    }

    // ── Spawn position ────────────────────────────────────────────────────────

    Vector2 RandomBorderPosition()
    {
        float halfH = _mainCamera.orthographicSize;
        float halfW = halfH * _mainCamera.aspect;
        Vector2 cam  = _mainCamera.transform.position;
        const float margin = 0.5f;

        return Random.Range(0, 4) switch
        {
            0 => new Vector2(Random.Range(cam.x - halfW, cam.x + halfW), cam.y + halfH + margin), // top
            1 => new Vector2(Random.Range(cam.x - halfW, cam.x + halfW), cam.y - halfH - margin), // bottom
            2 => new Vector2(cam.x - halfW - margin, Random.Range(cam.y - halfH, cam.y + halfH)),  // left
            _ => new Vector2(cam.x + halfW + margin, Random.Range(cam.y - halfH, cam.y + halfH)),  // right
        };
    }
}
