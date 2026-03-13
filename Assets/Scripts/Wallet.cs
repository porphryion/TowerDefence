using System;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    public static Wallet Instance { get; private set; }

    public static event Action<int> OnMoneyChanged;

    [Header("Economy")]
    [SerializeField] private int startingMoney = 30;
    [SerializeField] private int moneyPerKill = 1;
    [SerializeField] private int maxKillGoldPerWave = 15;
    [SerializeField] private int waveBaseBonus = 8;
    [SerializeField] private int waveBonusPerWave = 2;

    private int _money;
    private int _currentWave = 1;
    private int _killGoldThisWave;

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
        // Boss kills always give gold (not capped)
        bool isBoss = enemy != null && enemy.IsBoss;
        int reward = isBoss ? moneyPerKill * 10 : moneyPerKill;

        if (!isBoss)
        {
            if (_killGoldThisWave >= maxKillGoldPerWave)
                reward = 0;
            else
                _killGoldThisWave += reward;
        }

        if (reward > 0)
        {
            AddMoney(reward);

            if (enemy != null)
            {
                DamageNumber.Spawn(
                    enemy.transform.position + Vector3.up * 0.4f,
                    reward,
                    new Color(1f, 0.85f, 0.2f),
                    "+$");
            }
        }

        // Vampiric healing
        if (enemy != null && CardInventory.Instance != null && Base.Instance != null)
        {
            var specials = CardInventory.Instance.ActiveSpecials;
            for (int i = 0; i < specials.Count; i++)
            {
                if (specials[i].Type == SpecialType.VampiricShot)
                {
                    Base.Instance.Heal(specials[i].Value);
                    DamageNumber.Spawn(
                        enemy.transform.position + Vector3.up * 0.6f,
                        specials[i].Value,
                        new Color(0.3f, 1f, 0.4f),
                        "+HP");
                    break;
                }
            }
        }
    }

    private void OnWaveStarted(int wave)
    {
        _currentWave = wave;
        _killGoldThisWave = 0;
    }

    private void OnGameStateChanged(GameManager.GameState state)
    {
        if (state == GameManager.GameState.Shopping)
        {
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
