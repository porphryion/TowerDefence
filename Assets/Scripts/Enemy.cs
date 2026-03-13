using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    // All currently active enemies — used by CursorAoE and towers
    public static readonly List<Enemy> ActiveEnemies = new List<Enemy>();

    [Header("Stats")]
    public float maxHealth = 100f;
    public float moveSpeed = 2f;
    public float damage = 10f;

    [Header("Health Bar")]
    public float healthBarWidth = 0.8f;
    public float healthBarHeight = 0.08f;
    public Vector3 healthBarOffset = new Vector3(0f, 0.65f, 0f);

    private float _currentHealth;
    private EnemySpawner _spawner;
    private Transform _fillTransform;
    private SpriteRenderer _fillRenderer;

    private Vector2 BasePosition => Base.Instance != null ? (Vector2)Base.Instance.transform.position : Vector2.zero;
    private static Sprite _sharedSprite;

    void Awake()
    {
        EnsureSprite();
        BuildHealthBar();
    }

    void OnEnable()  => ActiveEnemies.Add(this);
    void OnDisable() => ActiveEnemies.Remove(this);

    // ── Init ──────────────────────────────────────────────────────────────────

    static void EnsureSprite()
    {
        if (_sharedSprite != null) return;
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        _sharedSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }

    void BuildHealthBar()
    {
        // Dark background
        GameObject bg = new GameObject("HB_BG");
        bg.transform.SetParent(transform);
        bg.transform.localPosition = healthBarOffset;
        bg.transform.localScale = new Vector3(healthBarWidth, healthBarHeight, 1f);
        SpriteRenderer bgSr = bg.AddComponent<SpriteRenderer>();
        bgSr.sprite = _sharedSprite;
        bgSr.color = new Color(0.15f, 0.15f, 0.15f);
        bgSr.sortingOrder = 2;

        // Colored fill
        GameObject fill = new GameObject("HB_Fill");
        fill.transform.SetParent(transform);
        fill.transform.localPosition = healthBarOffset;
        fill.transform.localScale = new Vector3(healthBarWidth, healthBarHeight, 1f);
        _fillRenderer = fill.AddComponent<SpriteRenderer>();
        _fillRenderer.sprite = _sharedSprite;
        _fillRenderer.color = Color.green;
        _fillRenderer.sortingOrder = 3;
        _fillTransform = fill.transform;
    }

    public void Initialize(EnemySpawner spawner, float health, float speed, float dmg)
    {
        _spawner = spawner;
        maxHealth = health;
        _currentHealth = health;
        moveSpeed = speed;
        damage = dmg;
        RefreshHealthBar();
    }

    // ── Update ────────────────────────────────────────────────────────────────

    void Update()
    {
        if (Base.Instance != null && Base.Instance.IsGameOver) return;

        Vector2 target = BasePosition;
        transform.position = Vector2.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
        if (Vector2.Distance(transform.position, target) < 0.3f)
            OnReachBase();
    }

    // ── Damage / Death ────────────────────────────────────────────────────────

    void OnReachBase()
    {
        if (Base.Instance != null)
            Base.Instance.TakeDamage(damage);
        _spawner.ReturnToPool(gameObject);
    }

    public void TakeDamage(float amount)
    {
        _currentHealth = Mathf.Max(0f, _currentHealth - amount);
        RefreshHealthBar();
        if (_currentHealth <= 0f)
            Die();
    }

    void Die()
    {
        if (UpgradeManager.Instance != null)
            UpgradeManager.Instance.AddGold(UpgradeManager.Instance.goldPerKill);
        _spawner.ReturnToPool(gameObject);
    }

    // ── Health bar ────────────────────────────────────────────────────────────

    void RefreshHealthBar()
    {
        if (_fillTransform == null || _fillRenderer == null) return;

        float pct = Mathf.Clamp01(_currentHealth / maxHealth);
        float fillWidth = healthBarWidth * pct;

        Vector3 scale = _fillTransform.localScale;
        scale.x = fillWidth;
        _fillTransform.localScale = scale;

        // Left-anchor: shift so bar shrinks from the right
        Vector3 pos = healthBarOffset;
        pos.x -= (healthBarWidth - fillWidth) * 0.5f;
        _fillTransform.localPosition = pos;

        // Green -> Yellow -> Red
        _fillRenderer.color = Color.Lerp(Color.red, Color.green, pct);
    }
}
