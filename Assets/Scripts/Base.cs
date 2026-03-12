using System;
using UnityEngine;

public class Base : MonoBehaviour
{
    public static Base Instance { get; private set; }

    public static event Action<float, float> OnHealthChanged;
    public static event Action OnBaseDestroyed;

    [Header("Stats")]
    [SerializeField] private float baseMaxHealth = 1000f;

    private float maxHealth;
    private float _currentHealth;
    private float _cardHealthBonus;

    public float CurrentHealth => _currentHealth;
    public float MaxHealth => maxHealth;
    public float HealthPercent => _currentHealth / maxHealth;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        maxHealth = baseMaxHealth;
        _currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (_currentHealth <= 0f) return;

        _currentHealth = Mathf.Max(0f, _currentHealth - amount);
        OnHealthChanged?.Invoke(_currentHealth, maxHealth);

        if (_currentHealth <= 0f)
        {
            OnBaseDestroyed?.Invoke();
            GameManager.Instance?.EndGame();
        }
    }

    public void Heal(float amount)
    {
        if (_currentHealth <= 0f) return;
        _currentHealth = Mathf.Min(maxHealth, _currentHealth + amount);
        OnHealthChanged?.Invoke(_currentHealth, maxHealth);
    }

    public void SetCardMaxHealthBonus(float bonus)
    {
        float oldMax = maxHealth;
        _cardHealthBonus = bonus;
        maxHealth = baseMaxHealth + _cardHealthBonus;

        float diff = maxHealth - oldMax;
        if (diff > 0f)
            _currentHealth = Mathf.Min(maxHealth, _currentHealth + diff);
        else
            _currentHealth = Mathf.Min(_currentHealth, maxHealth);

        OnHealthChanged?.Invoke(_currentHealth, maxHealth);
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            OnHealthChanged = null;
            OnBaseDestroyed = null;
        }
    }
}
