using UnityEngine;

public class Base : MonoBehaviour
{
    public static Base Instance { get; private set; }

    [Header("Stats")]
    public float maxHealth = 1000f;

    [SerializeField] private float _currentHealth;

    void Awake()
    {
        Instance = this;
        _currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        _currentHealth = Mathf.Max(0f, _currentHealth - amount);
        Debug.Log($"[Base] HP: {_currentHealth:0}/{maxHealth}  (took {amount} damage)");

        if (_currentHealth <= 0f)
            Debug.Log("[Base] Base destroyed! Game Over.");
    }

    public float CurrentHealth => _currentHealth;
    public float HealthPercent => _currentHealth / maxHealth;
}
