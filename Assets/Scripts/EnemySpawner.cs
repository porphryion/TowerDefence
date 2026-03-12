using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Pool")]
    [SerializeField] private int initialPoolSize = 50;
    [SerializeField] private int maxPoolSize = 500;
    [SerializeField] private int poolBatchSize = 10;

    [Header("Wave Settings")]
    [SerializeField] private int initialEnemiesPerWave = 4;
    [SerializeField] private float waveScaleMultiplier = 1.2f;
    [SerializeField] private float spawnInterval = 0.15f;
    [SerializeField] private float waveCooldown = 2f;
    [SerializeField] private float maxWaitForClear = 10f;

    [Header("Enemy Base Stats")]
    [SerializeField] private float baseHealth = 12f;
    [SerializeField] private float healthPerWave = 3f;
    [SerializeField] private float baseSpeed = 1.0f;
    [SerializeField] private float speedPerWave = 0.06f;
    [SerializeField] private float baseDamage = 10f;
    [SerializeField] private float damagePerWave = 2f;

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

            int enemyCount = Mathf.RoundToInt(
                initialEnemiesPerWave * Mathf.Pow(waveScaleMultiplier, wave - 1));
            float health = baseHealth + healthPerWave * (wave - 1);
            float speed = baseSpeed + speedPerWave * (wave - 1);
            float damage = baseDamage + damagePerWave * (wave - 1);

            for (int i = 0; i < enemyCount; i++)
            {
                var obj = GetFromPool();
                if (obj == null) continue;

                obj.transform.position = GetSpawnPosition();

                var enemy = obj.GetComponent<Enemy>();
                if (enemy == null)
                {
                    obj.SetActive(false);
                    continue;
                }
                enemy.Initialize(health, speed, damage);

                yield return new WaitForSeconds(spawnInterval);
            }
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
