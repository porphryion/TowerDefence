using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Pool")]
    [SerializeField] private int initialPoolSize = 100;
    [SerializeField] private int maxPoolSize = 3000;
    [SerializeField] private int poolBatchSize = 50;

    [Header("Wave Settings")]
    [SerializeField] private int initialEnemiesPerWave = 6;
    [SerializeField] private float waveScaleMultiplier = 1.25f;
    [SerializeField] private float maxWaveDuration = 20f;
    [SerializeField] private float waveCooldown = 1.5f;
    [SerializeField] private float maxWaitForClear = 8f;

    [Header("Burst Spawning")]
    [SerializeField] private int baseBurstSize = 3;
    [SerializeField] private float burstSpawnRadius = 0.4f;

    [Header("Enemy Base Stats")]
    [SerializeField] private float baseHealth = 12f;
    [SerializeField] private float healthPerWave = 3f;
    [SerializeField] private float baseSpeed = 1.0f;
    [SerializeField] private float speedPerWave = 0.06f;
    [SerializeField] private float baseDamage = 10f;
    [SerializeField] private float damagePerWave = 2f;

    [Header("Boss Settings")]
    [SerializeField] private int bossWaveInterval = 5;
    [SerializeField] private float bossHealthMult = 8f;
    [SerializeField] private float bossSpeedMult = 0.5f;
    [SerializeField] private float bossDamageMult = 3f;
    [SerializeField] private float bossScale = 2.5f;
    [SerializeField] private int bossCountBase = 1;
    [SerializeField] private Color bossColor = new Color(0.8f, 0.15f, 0.15f, 1f);

    private readonly List<GameObject> _pool = new List<GameObject>();
    private Camera _mainCamera;
    private Coroutine _spawnCoroutine;

    void Start()
    {
        _mainCamera = Camera.main;
        if (_mainCamera == null)
        {
            Debug.LogError("[EnemySpawner] No MainCamera found!");
            enabled = false;
            return;
        }

        GameManager.OnGameStateChanged += HandleGameStateChanged;
        _spawnCoroutine = StartCoroutine(StartupRoutine());
    }

    void OnDestroy()
    {
        GameManager.OnGameStateChanged -= HandleGameStateChanged;
    }

    private void HandleGameStateChanged(GameManager.GameState state)
    {
        if (state == GameManager.GameState.GameOver && _spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = null;
        }
    }

    private IEnumerator StartupRoutine()
    {
        int created = 0;
        while (created < initialPoolSize)
        {
            int batch = Mathf.Min(poolBatchSize, initialPoolSize - created);
            for (int i = 0; i < batch; i++)
                CreatePooledEnemy();
            created += batch;
            yield return null;
        }

        _spawnCoroutine = StartCoroutine(SpawnWaves());
    }

    private GameObject CreatePooledEnemy()
    {
        var obj = Instantiate(enemyPrefab, transform);
        obj.SetActive(false);

        if (obj.GetComponent<HealthBar>() == null)
            obj.AddComponent<HealthBar>();

        _pool.Add(obj);
        return obj;
    }

    private GameObject GetFromPool()
    {
        foreach (var obj in _pool)
        {
            if (!obj.activeInHierarchy)
            {
                obj.SetActive(true);
                return obj;
            }
        }

        if (_pool.Count >= maxPoolSize)
            return null;

        var newObj = CreatePooledEnemy();
        newObj.SetActive(true);
        return newObj;
    }

    private IEnumerator SpawnWaves()
    {
        int wave = 0;

        while (true)
        {
            if (wave > 0)
            {
                float waited = 0f;
                while (Enemy.ActiveEnemies.Count > 0 && waited < maxWaitForClear)
                {
                    waited += Time.deltaTime;
                    yield return null;
                }

                if (Enemy.ActiveEnemies.Count > 0)
                {
                    for (int i = Enemy.ActiveEnemies.Count - 1; i >= 0; i--)
                        Enemy.ActiveEnemies[i].gameObject.SetActive(false);
                }

                yield return new WaitForSeconds(waveCooldown);

                GameManager.Instance?.EnterShop();

                yield return new WaitUntil(() =>
                    GameManager.Instance == null ||
                    GameManager.Instance.CurrentState != GameManager.GameState.Shopping);
            }

            wave++;
            GameManager.Instance?.StartWave(wave);

            // Expand pool ahead of need
            int enemyCount = Mathf.RoundToInt(
                initialEnemiesPerWave * Mathf.Pow(waveScaleMultiplier, wave - 1));
            yield return StartCoroutine(EnsurePoolSize(enemyCount + 20));

            bool isBossWave = wave % bossWaveInterval == 0;

            float health = baseHealth + healthPerWave * (wave - 1);
            float speed = baseSpeed + speedPerWave * (wave - 1);
            float damage = baseDamage + damagePerWave * (wave - 1);

            // Spawn bosses on boss waves
            if (isBossWave)
            {
                int bossCount = bossCountBase + (wave / bossWaveInterval - 1);
                yield return StartCoroutine(SpawnBosses(bossCount, health, speed, damage));
            }

            // Normal enemies (fewer on boss waves)
            int normalCount = isBossWave ? Mathf.RoundToInt(enemyCount * 0.5f) : enemyCount;

            yield return StartCoroutine(SpawnEnemyBursts(wave, normalCount, health, speed, damage));
        }
    }

    private IEnumerator EnsurePoolSize(int needed)
    {
        while (_pool.Count < needed && _pool.Count < maxPoolSize)
        {
            int batch = Mathf.Min(poolBatchSize, needed - _pool.Count);
            for (int i = 0; i < batch; i++)
                CreatePooledEnemy();
            yield return null;
        }
    }

    private IEnumerator SpawnEnemyBursts(int wave, int enemyCount, float health, float speed, float damage)
    {
        if (enemyCount <= 0) yield break;

        // Burst size grows aggressively with wave
        int burstSize = baseBurstSize + wave;

        // Calculate timing to fit within maxWaveDuration
        int numBursts = Mathf.CeilToInt((float)enemyCount / burstSize);
        float delayBetweenBursts = maxWaveDuration / Mathf.Max(numBursts, 1);

        // Clamp so we don't wait too long between small wave bursts
        delayBetweenBursts = Mathf.Min(delayBetweenBursts, 1.0f);

        int spawned = 0;
        while (spawned < enemyCount)
        {
            Vector2 burstOrigin = GetSpawnPosition();
            int thisGroup = Mathf.Min(burstSize, enemyCount - spawned);

            // Spawn entire burst instantly (no per-enemy delay)
            for (int i = 0; i < thisGroup; i++)
            {
                var obj = GetFromPool();
                if (obj == null) continue;

                Vector2 offset = Random.insideUnitCircle * burstSpawnRadius;
                obj.transform.position = burstOrigin + offset;

                var enemy = obj.GetComponent<Enemy>();
                if (enemy == null)
                {
                    obj.SetActive(false);
                    continue;
                }
                enemy.Initialize(health, speed, damage);
                spawned++;
            }

            // Only wait between bursts, not between individual enemies
            yield return new WaitForSeconds(delayBetweenBursts);
        }
    }

    private IEnumerator SpawnBosses(int count, float baseHp, float baseSpd, float baseDmg)
    {
        for (int i = 0; i < count; i++)
        {
            var obj = GetFromPool();
            if (obj == null) continue;

            obj.transform.position = GetSpawnPosition();
            obj.transform.localScale = Vector3.one * bossScale;

            var enemy = obj.GetComponent<Enemy>();
            if (enemy == null)
            {
                obj.SetActive(false);
                continue;
            }
            enemy.Initialize(baseHp * bossHealthMult, baseSpd * bossSpeedMult, baseDmg * bossDamageMult, true, bossColor);

            yield return new WaitForSeconds(0.3f);
        }
    }

    private Vector2 GetSpawnPosition()
    {
        float camHeight = _mainCamera.orthographicSize;
        float camWidth = camHeight * _mainCamera.aspect;
        Vector2 camPos = _mainCamera.transform.position;
        const float margin = 0.5f;

        int side = Random.Range(0, 4);
        return side switch
        {
            0 => new Vector2(Random.Range(camPos.x - camWidth, camPos.x + camWidth), camPos.y + camHeight + margin),
            1 => new Vector2(Random.Range(camPos.x - camWidth, camPos.x + camWidth), camPos.y - camHeight - margin),
            2 => new Vector2(camPos.x - camWidth - margin, Random.Range(camPos.y - camHeight, camPos.y + camHeight)),
            _ => new Vector2(camPos.x + camWidth + margin, Random.Range(camPos.y - camHeight, camPos.y + camHeight)),
        };
    }
}
