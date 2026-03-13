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

    [Header("Cursor Circle")]
    [SerializeField] private float baseCursorRadius = 0.3f;
    [SerializeField] private float radiusPerArrow = 0.15f;
    [SerializeField] private Color cursorRingColor = new Color(1f, 0.85f, 0.4f, 0.7f);
    [SerializeField] private int cursorRingThickness = 4;

    // Card bonuses (additive)
    private float _bonusFlatDamage;
    private float _bonusDamageMult;
    private float _bonusFireRate;
    private int _bonusExtraArrows;
    private float _bonusCritChance;
    private float _bonusCritMult;
    private int _bonusPierce;
    private float _bonusSplash;

    // Card bonuses (multiplicative finals)
    private float _finalDamageMult;
    private float _finalFireRateMult;
    private float _finalCritMultMult;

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

    // Cursor circle
    private GameObject _cursorCircle;
    private Texture2D _cursorTexture;
    private Sprite _cursorSprite;

    // Special effects
    private int _volleyCounter;

    // Frost state (cached from specials)
    private bool _hasFrost;
    private float _frostAmount;
    private float _frostDuration = 2f;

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
        BuildCursorCircle();
        RecalculateStats();

        for (int i = 0; i < arrowPoolSize; i++)
            CreatePooledArrow();
    }

    void Update()
    {
        if (_mainCamera == null || Mouse.current == null) return;

        UpdateCursorCircle();

        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;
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

        _volleyCounter++;

        // Check specials for this volley
        bool forceCrit = false;
        bool doLightning = false;
        float lightningRadius = 0f;
        bool doExplosion = false;
        float explosionMult = 0f;

        if (CardInventory.Instance != null)
        {
            var specials = CardInventory.Instance.ActiveSpecials;
            for (int s = 0; s < specials.Count; s++)
            {
                var sp = specials[s];
                switch (sp.Type)
                {
                    case SpecialType.GuaranteedCritEveryN:
                        if (sp.N > 0 && _volleyCounter % sp.N == 0)
                            forceCrit = true;
                        break;
                    case SpecialType.LightningEveryN:
                        if (sp.N > 0 && _volleyCounter % sp.N == 0)
                        {
                            doLightning = true;
                            lightningRadius = sp.Value;
                        }
                        break;
                    case SpecialType.ExplosiveEveryN:
                        if (sp.N > 0 && _volleyCounter % sp.N == 0)
                        {
                            doExplosion = true;
                            explosionMult = sp.Value;
                        }
                        break;
                }
            }
        }

        int arrowCount = EffectiveArrows;
        float radius = GetCurrentRadius();

        for (int i = 0; i < arrowCount; i++)
        {
            var arrow = GetArrowFromPool();
            if (arrow == null) break;

            Vector2 landingPos = targetPos + GetDeterministicOffset(i, arrowCount, radius);

            arrow.Launch(
                transform.position,
                landingPos,
                EffectiveDamage,
                EffectiveCritChance,
                EffectiveCritMult,
                EffectivePierce,
                EffectiveSplash,
                arrowSpeed,
                arrowLifetime,
                forceCrit,
                _hasFrost ? _frostAmount : 0f,
                _frostDuration
            );
        }

        // Trigger lightning AoE
        if (doLightning)
            DoLightningStrike(targetPos, lightningRadius);

        // Trigger explosion
        if (doExplosion)
            DoExplosion(targetPos, explosionMult);
    }

    private void DoLightningStrike(Vector2 center, float radius)
    {
        float radiusSqr = radius * radius;
        float dmg = EffectiveDamage * 0.5f;

        for (int i = Enemy.ActiveEnemies.Count - 1; i >= 0; i--)
        {
            if (i >= Enemy.ActiveEnemies.Count) continue;
            var enemy = Enemy.ActiveEnemies[i];
            if (enemy == null || !enemy.gameObject.activeInHierarchy) continue;

            float dx = enemy.transform.position.x - center.x;
            float dy = enemy.transform.position.y - center.y;

            if (dx * dx + dy * dy <= radiusSqr)
            {
                enemy.TakeDamage(dmg);
                DamageNumber.Spawn(enemy.transform.position, dmg,
                    new Color(0.5f, 0.7f, 1f), "ZAP");
            }
        }

        var shake = Object.FindAnyObjectByType<ScreenShake>();
        shake?.Shake(0.08f, 0.15f);
    }

    private void DoExplosion(Vector2 center, float damageMult)
    {
        float radius = 2.5f;
        float radiusSqr = radius * radius;
        float dmg = EffectiveDamage * damageMult;

        for (int i = Enemy.ActiveEnemies.Count - 1; i >= 0; i--)
        {
            if (i >= Enemy.ActiveEnemies.Count) continue;
            var enemy = Enemy.ActiveEnemies[i];
            if (enemy == null || !enemy.gameObject.activeInHierarchy) continue;

            float dx = enemy.transform.position.x - center.x;
            float dy = enemy.transform.position.y - center.y;

            if (dx * dx + dy * dy <= radiusSqr)
            {
                enemy.TakeDamage(dmg);
                DamageNumber.Spawn(enemy.transform.position, dmg,
                    new Color(1f, 0.4f, 0.1f), "BOOM");
            }
        }

        var shake = Object.FindAnyObjectByType<ScreenShake>();
        shake?.Shake(0.12f, 0.2f);
    }

    private float GetCurrentRadius()
    {
        return baseCursorRadius + (EffectiveArrows - 1) * radiusPerArrow;
    }

    private static Vector2 GetDeterministicOffset(int index, int count, float radius)
    {
        if (count <= 1) return Vector2.zero;

        const float goldenAngle = 2.39996323f;
        float angle = index * goldenAngle;
        float dist = radius * Mathf.Sqrt((float)(index + 1) / count);

        return new Vector2(Mathf.Cos(angle) * dist, Mathf.Sin(angle) * dist);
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
        _finalDamageMult = bonus.FinalDamageMult;
        _finalFireRateMult = bonus.FinalFireRateMult;
        _finalCritMultMult = bonus.FinalCritMultMult;

        // Cache frost state
        _hasFrost = false;
        _frostAmount = 0f;
        if (CardInventory.Instance != null)
        {
            var specials = CardInventory.Instance.ActiveSpecials;
            for (int i = 0; i < specials.Count; i++)
            {
                if (specials[i].Type == SpecialType.FrostShot)
                {
                    _hasFrost = true;
                    _frostAmount = Mathf.Max(_frostAmount, specials[i].Value);
                }
            }
        }

        RecalculateStats();
    }

    private void RecalculateStats()
    {
        // Additive base
        float rawDamage = (baseDamage + _bonusFlatDamage) * (1f + _bonusDamageMult);
        float rawFireRate = baseFireRate + _bonusFireRate;
        float rawCritMult = baseCritMult + _bonusCritMult;

        // Apply multiplicative finals
        EffectiveDamage = rawDamage * (1f + _finalDamageMult);
        EffectiveFireRate = rawFireRate * (1f + _finalFireRateMult);
        EffectiveCritMult = rawCritMult * (1f + _finalCritMultMult);

        EffectiveArrows = 1 + _bonusExtraArrows;
        EffectiveCritChance = Mathf.Clamp01(baseCritChance + _bonusCritChance);
        EffectivePierce = _bonusPierce;
        EffectiveSplash = _bonusSplash;

        EffectiveDPS = EffectiveDamage * EffectiveFireRate * EffectiveArrows
            * (1f + EffectiveCritChance * (EffectiveCritMult - 1f));

        if (_cursorCircle != null)
            _cursorCircle.transform.localScale = Vector3.one * (GetCurrentRadius() * 2f);
    }

    // ── Cursor Circle ─────────────────────────────────────────────────

    private void UpdateCursorCircle()
    {
        if (_cursorCircle == null) return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 worldPos = _mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        worldPos.z = 0f;
        _cursorCircle.transform.position = worldPos;
    }

    private void BuildCursorCircle()
    {
        const int size = 128;
        _cursorTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        _cursorTexture.filterMode = FilterMode.Bilinear;
        _cursorTexture.wrapMode = TextureWrapMode.Clamp;

        var pixels = new Color[size * size];
        float center = size * 0.5f;
        float outerR = center - 1f;
        float innerR = outerR - cursorRingThickness;
        float outerR2 = outerR * outerR;
        float innerR2 = innerR * innerR;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float d2 = dx * dx + dy * dy;
                pixels[y * size + x] = (d2 >= innerR2 && d2 <= outerR2) ? cursorRingColor : Color.clear;
            }
        }

        _cursorTexture.SetPixels(pixels);
        _cursorTexture.Apply();

        _cursorSprite = Sprite.Create(_cursorTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);

        _cursorCircle = new GameObject("CursorCircle");
        var sr = _cursorCircle.AddComponent<SpriteRenderer>();
        sr.sprite = _cursorSprite;
        sr.sortingOrder = 10;
        _cursorCircle.transform.localScale = Vector3.one * (GetCurrentRadius() * 2f);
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
        if (_cursorCircle != null) Destroy(_cursorCircle);
        if (_cursorSprite != null) Destroy(_cursorSprite);
        if (_cursorTexture != null) Destroy(_cursorTexture);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
        _arrowSprite = null;
        _critArrowSprite = null;
    }
}
