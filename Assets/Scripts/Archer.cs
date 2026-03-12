using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Archer : MonoBehaviour
{
    public static Archer Instance { get; private set; }

    [Header("Base Stats")]
    [SerializeField] private float baseDamage = 10f;
    [SerializeField] private float baseFireRate = 1f;
    [SerializeField] private float baseCritChance = 0.05f;
    [SerializeField] private float baseCritMult = 1.5f;

    [Header("Arrow")]
    [SerializeField] private float arrowSpeed = 12f;
    [SerializeField] private float arrowLifetime = 3f;
    [SerializeField] private int arrowPoolSize = 80;

    [Header("Multishot Spread")]
    [SerializeField] private float spreadPerArrow = 0.5f;

    // Card bonuses
    private float _bonusFlatDamage;
    private float _bonusDamageMult;
    private float _bonusFireRate;
    private int _bonusExtraArrows;
    private float _bonusCritChance;
    private float _bonusCritMult;
    private int _bonusPierce;
    private float _bonusSplash;

    // Computed (public for HUD display)
    public float EffectiveDamage { get; private set; }
    public float EffectiveFireRate { get; private set; }
    public int EffectiveArrows { get; private set; }
    public float EffectiveCritChance { get; private set; }
    public float EffectiveCritMult { get; private set; }
    public int EffectivePierce { get; private set; }
    public float EffectiveSplash { get; private set; }
    public float EffectiveDPS { get; private set; }

    // Arrow pool
    private readonly List<Arrow> _arrowPool = new List<Arrow>();
    private float _fireTimer;
    private Camera _mainCamera;

    // Arrow sprites (shared)
    private static Sprite _arrowSprite;
    private static Sprite _critArrowSprite;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _mainCamera = Camera.main;
        BuildArrowSprites();
        RecalculateStats();

        for (int i = 0; i < arrowPoolSize; i++)
            CreatePooledArrow();
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;
        if (_mainCamera == null || Mouse.current == null) return;
        if (EffectiveFireRate <= 0f) return;

        _fireTimer += Time.deltaTime;
        float interval = 1f / EffectiveFireRate;

        if (_fireTimer >= interval)
        {
            _fireTimer -= interval;
            if (_fireTimer > interval) _fireTimer = 0f;
            Fire();
        }
    }

    private void Fire()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 worldPos = _mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        Vector2 targetPos = new Vector2(worldPos.x, worldPos.y);
        Vector2 origin = transform.position;

        Vector2 toTarget = targetPos - origin;
        if (toTarget.sqrMagnitude < 0.1f) return;

        // Perpendicular for spreading multishot landing positions
        Vector2 perp = new Vector2(-toTarget.normalized.y, toTarget.normalized.x);

        int arrowCount = EffectiveArrows;

        for (int i = 0; i < arrowCount; i++)
        {
            var arrow = GetArrowFromPool();
            if (arrow == null) break;

            // Spread landing positions evenly perpendicular to aim
            float offset = 0f;
            if (arrowCount > 1)
                offset = (i - (arrowCount - 1) * 0.5f) * spreadPerArrow;

            Vector2 landingPos = targetPos + perp * offset;

            arrow.Launch(
                transform.position,
                landingPos,
                EffectiveDamage,
                EffectiveCritChance,
                EffectiveCritMult,
                EffectivePierce,
                EffectiveSplash,
                arrowSpeed,
                arrowLifetime
            );
        }
    }

    public void SetCardBonuses(StatBonus bonus)
    {
        _bonusFlatDamage = bonus.FlatDamage;
        _bonusDamageMult = bonus.DamageMult;
        _bonusFireRate = bonus.FireRate;
        _bonusExtraArrows = bonus.ExtraArrows;
        _bonusCritChance = bonus.CritChance;
        _bonusCritMult = bonus.CritMult;
        _bonusPierce = bonus.Pierce;
        _bonusSplash = bonus.Splash;
        RecalculateStats();
    }

    private void RecalculateStats()
    {
        EffectiveDamage = (baseDamage + _bonusFlatDamage) * (1f + _bonusDamageMult);
        EffectiveFireRate = baseFireRate + _bonusFireRate;
        EffectiveArrows = 1 + _bonusExtraArrows;
        EffectiveCritChance = Mathf.Clamp01(baseCritChance + _bonusCritChance);
        EffectiveCritMult = baseCritMult + _bonusCritMult;
        EffectivePierce = _bonusPierce;
        EffectiveSplash = _bonusSplash;

        EffectiveDPS = EffectiveDamage * EffectiveFireRate * EffectiveArrows
            * (1f + EffectiveCritChance * (EffectiveCritMult - 1f));
    }

    // ── Arrow Pool ────────────────────────────────────────────────────

    private Arrow CreatePooledArrow()
    {
        var go = new GameObject("Arrow");
        go.transform.SetParent(transform);
        go.SetActive(false);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = _arrowSprite;
        sr.sortingOrder = 8;

        var arrow = go.AddComponent<Arrow>();
        arrow.SetSprites(_arrowSprite, _critArrowSprite);
        _arrowPool.Add(arrow);
        return arrow;
    }

    private Arrow GetArrowFromPool()
    {
        foreach (var a in _arrowPool)
        {
            if (!a.gameObject.activeInHierarchy)
                return a;
        }

        if (_arrowPool.Count < arrowPoolSize * 2)
            return CreatePooledArrow();

        return null;
    }

    // ── Arrow Sprite Generation ───────────────────────────────────────

    private static void BuildArrowSprites()
    {
        if (_arrowSprite != null) return;

        _arrowSprite = BuildArrowTexture(
            new Color(1f, 0.9f, 0.6f),
            new Color(1f, 0.7f, 0.3f));

        _critArrowSprite = BuildArrowTexture(
            new Color(1f, 0.4f, 0.15f),
            new Color(1f, 0.2f, 0.05f));
    }

    private static Sprite BuildArrowTexture(Color tipColor, Color tailColor)
    {
        const int w = 16, h = 6;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        var pixels = new Color[w * h];
        float centerY = h * 0.5f;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float tx = (float)x / w;
                float distFromCenter = Mathf.Abs(y - centerY) / centerY;

                float width = Mathf.Lerp(0.3f, 1f, tx);
                if (distFromCenter > width)
                {
                    pixels[y * w + x] = Color.clear;
                    continue;
                }

                float alpha = Mathf.Lerp(1f, 0.4f, distFromCenter / Mathf.Max(width, 0.01f));
                Color col = Color.Lerp(tailColor, tipColor, tx);
                col.a = alpha;
                pixels[y * w + x] = col;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
        _arrowSprite = null;
        _critArrowSprite = null;
    }
}
