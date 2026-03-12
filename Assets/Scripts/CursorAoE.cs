using UnityEngine;
using UnityEngine.InputSystem;

public class CursorAoE : MonoBehaviour
{
    [Header("AoE Settings")]
    [SerializeField] private float baseRadius = 2f;
    [SerializeField] private float baseDamagePerSecond = 20f;
    [SerializeField] private float baseTickInterval = 0.15f;

    [Header("Visual")]
    [SerializeField] private Color ringColor = new Color(1f, 0.3f, 0.1f, 0.9f);
    [SerializeField] [Range(2, 20)] private int ringThickness = 6;

    private float _radius;
    private float _damagePerSecond;
    private float _tickInterval;

    private Camera _mainCamera;
    private float _tickTimer;
    private Texture2D _ringTexture;
    private Sprite _ringSprite;
    private AoEPulse _pulse;

    void Awake()
    {
        _mainCamera = Camera.main;
        if (_mainCamera == null)
        {
            Debug.LogError("[CursorAoE] No MainCamera found!");
            enabled = false;
            return;
        }

        _radius = baseRadius;
        _damagePerSecond = baseDamagePerSecond;
        _tickInterval = baseTickInterval;

        BuildRingSprite();
        _pulse = GetComponent<AoEPulse>();
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        UpdatePosition();
        UpdateDamage();
    }

    private void UpdatePosition()
    {
        if (Mouse.current == null) return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 worldPos = _mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        worldPos.z = 0f;
        transform.position = worldPos;
    }

    private void UpdateDamage()
    {
        _tickTimer += Time.deltaTime;
        if (_tickTimer < _tickInterval) return;
        _tickTimer = 0f;

        float dmg = _damagePerSecond * _tickInterval;
        float radiusSqr = _radius * _radius;
        bool hitAny = false;

        for (int i = Enemy.ActiveEnemies.Count - 1; i >= 0; i--)
        {
            var enemy = Enemy.ActiveEnemies[i];
            if (enemy == null || !enemy.gameObject.activeInHierarchy) continue;

            float dx = enemy.transform.position.x - transform.position.x;
            float dy = enemy.transform.position.y - transform.position.y;

            if (dx * dx + dy * dy <= radiusSqr)
            {
                enemy.TakeDamage(dmg);
                hitAny = true;
            }
        }

        if (hitAny)
            _pulse?.Pulse();
    }

    private void BuildRingSprite()
    {
        const int size = 256;
        _ringTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        _ringTexture.filterMode = FilterMode.Bilinear;
        _ringTexture.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[size * size];

        float center = size * 0.5f;
        float outerR = center - 1f;
        float innerR = outerR - ringThickness;
        float outerR2 = outerR * outerR;
        float innerR2 = innerR * innerR;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float d2 = dx * dx + dy * dy;
                pixels[y * size + x] = (d2 >= innerR2 && d2 <= outerR2) ? ringColor : Color.clear;
            }
        }

        _ringTexture.SetPixels(pixels);
        _ringTexture.Apply();

        _ringSprite = Sprite.Create(_ringTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);

        var sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = _ringSprite;
        sr.sortingOrder = 10;

        transform.localScale = Vector3.one * (_radius * 2f);
    }

    public float Radius => _radius;
    public float DamagePerSecond => _damagePerSecond;
    public float TickInterval => _tickInterval;

    public void SetCardBonuses(float bonusDamage, float bonusRadius, float speedReduction)
    {
        _damagePerSecond = baseDamagePerSecond + bonusDamage;
        _radius = baseRadius + bonusRadius;
        _tickInterval = Mathf.Max(0.03f, baseTickInterval * (1f - Mathf.Clamp01(speedReduction)));
        transform.localScale = Vector3.one * (_radius * 2f);
    }

    void OnDestroy()
    {
        if (_ringSprite != null)
            Destroy(_ringSprite);
        if (_ringTexture != null)
            Destroy(_ringTexture);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = ringColor;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}
