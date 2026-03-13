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
    private bool _isBoss;
    private float _slowFactor;
    private float _slowTimer;
    private HealthBar _healthBar;
    private HitFlash _hitFlash;
    private DeathEffect _deathEffect;
    private SpriteRenderer _sr;
    private Color _baseColor = Color.white;

    public bool IsBoss => _isBoss;

    public void Initialize(float health, float speed, float damage, bool isBoss = false, Color? tint = null)
    {
        _maxHealth = health;
        _currentHealth = health;
        _speed = speed;
        _damage = damage;
        _isDead = false;
        _isBoss = isBoss;

        _healthBar ??= GetComponent<HealthBar>();
        _hitFlash ??= GetComponent<HitFlash>();
        _deathEffect ??= GetComponent<DeathEffect>();
        _sr ??= GetComponent<SpriteRenderer>();

        _healthBar?.SetFill(1f);
        _healthBar?.SetColor(Color.green);
        _hitFlash?.ResetColor();
        _deathEffect?.ResetVisuals();

        _slowFactor = 0f;
        _slowTimer = 0f;

        if (!isBoss)
            transform.localScale = Vector3.one;

        _baseColor = tint ?? Color.white;
        if (_sr != null)
            _sr.color = _baseColor;

        if (!ActiveEnemies.Contains(this))
            ActiveEnemies.Add(this);
    }

    void Update()
    {
        if (_isDead) return;
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        // Slow decay
        if (_slowTimer > 0f)
        {
            _slowTimer -= Time.deltaTime;
            if (_slowTimer <= 0f)
            {
                _slowFactor = 0f;
                if (_sr != null) _sr.color = _baseColor;
            }
        }

        float currentSpeed = _speed * (1f - _slowFactor);
        transform.position = Vector2.MoveTowards(
            transform.position, BasePosition, currentSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, BasePosition) < REACH_THRESHOLD)
        {
            Base.Instance?.TakeDamage(_damage);
            Deactivate();
        }
    }

    public void ApplySlow(float factor, float duration)
    {
        _slowFactor = Mathf.Max(_slowFactor, Mathf.Clamp01(factor));
        _slowTimer = Mathf.Max(_slowTimer, duration);

        // Blue tint when slowed
        if (_sr != null)
            _sr.color = Color.Lerp(_baseColor, new Color(0.4f, 0.7f, 1f), _slowFactor);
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
