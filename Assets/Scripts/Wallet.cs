using System;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    public static Wallet Instance { get; private set; }

    public static event Action<int> OnMoneyChanged;

    [Header("Economy")]
    [SerializeField] private int startingMoney = 30;
    [SerializeField] private int moneyPerKill = 1;
    [SerializeField] private int waveBaseBonus = 10;
    [SerializeField] private int waveBonusPerWave = 5;

    private int _money;
    private int _currentWave = 1;

    public int Money => _money;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        _money = startingMoney;
    }

    void OnEnable()
    {
        Enemy.OnEnemyDied += OnEnemyKilled;
        GameManager.OnWaveStarted += OnWaveStarted;
        GameManager.OnGameStateChanged += OnGameStateChanged;
    }

    void OnDisable()
    {
        Enemy.OnEnemyDied -= OnEnemyKilled;
        GameManager.OnWaveStarted -= OnWaveStarted;
        GameManager.OnGameStateChanged -= OnGameStateChanged;
    }

    private void OnEnemyKilled(Enemy enemy)
    {
        AddMoney(moneyPerKill);

        if (enemy != null)
        {
            DamageNumber.Spawn(
                enemy.transform.position + Vector3.up * 0.4f,
                moneyPerKill,
                new Color(1f, 0.85f, 0.2f),
                "+$");
        }
    }

    private void OnWaveStarted(int wave)
    {
        _currentWave = wave;
    }

    private void OnGameStateChanged(GameManager.GameState state)
    {
        if (state == GameManager.GameState.Shopping)
        {
            // Wave bonus gold when shop opens
            int bonus = waveBaseBonus + waveBonusPerWave * _currentWave;
            AddMoney(bonus);
        }
    }

    public void AddMoney(int amount)
    {
        _money += amount;
        OnMoneyChanged?.Invoke(_money);
    }

    public bool TrySpend(int amount)
    {
        if (_money < amount) return false;

        _money -= amount;
        OnMoneyChanged?.Invoke(_money);
        return true;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            OnMoneyChanged = null;
        }
    }
}
