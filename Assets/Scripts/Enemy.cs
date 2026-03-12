using System;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static readonly List<Enemy> ActiveEnemies = new List<Enemy>();
    public static event Action<Enemy> OnEnemyDied;

    private static readonly Vector2 BasePosition = Vector2.zero;
    private const float REACH_THRESHOLD = 0.1f;

    private float _maxHealth;
    private float _currentHealth;
    private float _speed;
    private float _damage;
    private bool _isDead;
    private HealthBar _healthBar;
    private HitFlash _hitFlash;
    private DeathEffect _deathEffect;

    public void Initialize(float health, float speed, float damage)
    {
        _maxHealth = health;
        _currentHealth = health;
        _speed = speed;
        _damage = damage;
        _isDead = false;

        _healthBar ??= GetComponent<HealthBar>();
        _hitFlash ??= GetComponent<HitFlash>();
        _deathEffect ??= GetComponent<DeathEffect>();

        _healthBar?.SetFill(1f);
        _healthBar?.SetColor(Color.green);
        _hitFlash?.ResetColor();
        _deathEffect?.ResetVisuals();

        if (!ActiveEnemies.Contains(this))
            ActiveEnemies.Add(this);
    }

    void Update()
    {
        if (_isDead) return;
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        transform.position = Vector2.MoveTowards(
            transform.position, BasePosition, _speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, BasePosition) < REACH_THRESHOLD)
        {
            Base.Instance?.TakeDamage(_damage);
            Deactivate();
        }
    }

    public void TakeDamage(float amount)
    {
        if (_isDead || _currentHealth <= 0f) return;

        _currentHealth -= amount;
        float percent = Mathf.Clamp01(_currentHealth / _maxHealth);

        _healthBar?.SetFill(percent);
        _healthBar?.SetColor(Color.Lerp(Color.red, Color.green, percent));
        _hitFlash?.Flash();

        DamageNumber.Spawn(transform.position, amount, Color.yellow);

        if (_currentHealth <= 0f)
        {
            _isDead = true;
            OnEnemyDied?.Invoke(this);

            // Remove from active list immediately so wave-clear checks don't hang
            ActiveEnemies.Remove(this);

            if (_deathEffect != null)
                _deathEffect.Play(() => gameObject.SetActive(false));
            else
                gameObject.SetActive(false);
        }
    }

    private void Deactivate()
    {
        _isDead = true;
        gameObject.SetActive(false);
    }

    void OnDisable()
    {
        ActiveEnemies.Remove(this);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        ActiveEnemies.Clear();
        OnEnemyDied = null;
    }
}
