using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Base : MonoBehaviour
{
    public static Base Instance { get; private set; }

    [Header("Stats")]
    public float maxHealth = 1000f;

    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Flash")]
    public float flashDistance = 4f;
    public int flashChargesPerWave = 3;
    public bool flashUnlocked = false;

    [Header("Castle Visual")]
    public float castleSize = 1.5f;
    public Color castleColor = Color.black;
    public Color castleBorderColor = new Color(0.15f, 0.15f, 0.15f);

    [Header("Health Bar")]
    public float healthBarWidth = 2f;
    public float healthBarHeight = 0.15f;
    public Vector3 healthBarOffset = new Vector3(0f, -1.2f, 0f);

    [SerializeField] private float _currentHealth;
    private bool _gameOver;
    private Text _gameOverText;
    private Transform _hbFillTransform;
    private SpriteRenderer _hbFillRenderer;

    // Flash
    private int _flashCharges;
    private Text _flashText;
    private Camera _cam;

    void Awake()
    {
        Instance = this;
        _currentHealth = maxHealth;
        _gameOver = false;
        _flashCharges = 0;
        _cam = Camera.main;

        transform.position = Vector3.zero;

        BuildCastleVisual();
        BuildHealthBar();
        BuildFlashUI();
        BuildGameOverUI();
    }

    // ── Movement ────────────────────────────────────────────────────────────────

    void Update()
    {
        if (_gameOver) return;

        HandleMovement();
        HandleFlash();
    }

    void HandleMovement()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        Vector2 input = Vector2.zero;
        if (kb.wKey.isPressed) input.y += 1f;
        if (kb.sKey.isPressed) input.y -= 1f;
        if (kb.aKey.isPressed) input.x -= 1f;
        if (kb.dKey.isPressed) input.x += 1f;

        if (input.sqrMagnitude > 0f)
        {
            input.Normalize();
            Vector3 move = new Vector3(input.x, input.y, 0f) * (moveSpeed * Time.deltaTime);
            transform.position += move;
        }
    }

    void HandleFlash()
    {
        if (!flashUnlocked || _flashCharges <= 0) return;

        Keyboard kb = Keyboard.current;
        if (kb == null || !kb.fKey.wasPressedThisFrame) return;

        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 screenPos = mouse.position.ReadValue();
        Vector3 mouseWorld = _cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        mouseWorld.z = 0f;

        Vector3 dir = (mouseWorld - transform.position).normalized;
        transform.position += dir * flashDistance;

        _flashCharges--;
        RefreshFlashUI();
        Debug.Log($"[Base] Flash! {_flashCharges} charges remaining");
    }

    public void ResetFlashCharges()
    {
        if (!flashUnlocked) return;
        _flashCharges = flashChargesPerWave;
        RefreshFlashUI();
    }

    // ── Flash UI (bottom-left) ──────────────────────────────────────────────────

    void BuildFlashUI()
    {
        GameObject canvasObj = new GameObject("FlashCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        canvasObj.AddComponent<CanvasScaler>();

        GameObject textObj = new GameObject("FlashText");
        textObj.transform.SetParent(canvasObj.transform, false);
        _flashText = textObj.AddComponent<Text>();
        _flashText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        _flashText.fontSize = 28;
        _flashText.color = new Color(0.3f, 0.7f, 1f);
        _flashText.alignment = TextAnchor.LowerLeft;
        _flashText.fontStyle = FontStyle.Bold;

        RectTransform rt = textObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 0f);
        rt.pivot = new Vector2(0f, 0f);
        rt.anchoredPosition = new Vector2(20f, 20f);
        rt.sizeDelta = new Vector2(300f, 50f);

        RefreshFlashUI();
    }

    void RefreshFlashUI()
    {
        if (_flashText == null) return;
        if (!flashUnlocked)
            _flashText.text = "";
        else
            _flashText.text = $"Flash [F]: {_flashCharges}/{flashChargesPerWave}";
    }

    // ── Castle Visual ──────────────────────────────────────────────────────────

    void BuildCastleVisual()
    {
        // Create a square castle texture with a border and turrets at corners
        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color[] pixels = new Color[size * size];

        int border = 4;
        int turretSize = 10;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool isBorder = x < border || x >= size - border || y < border || y >= size - border;
                bool isTurret = (x < turretSize || x >= size - turretSize) &&
                                (y < turretSize || y >= size - turretSize);
                bool isGate = (x >= size / 2 - 4 && x <= size / 2 + 4) && y < border + 6;

                if (isGate)
                    pixels[y * size + x] = new Color(0.2f, 0.15f, 0.1f);
                else if (isTurret)
                    pixels[y * size + x] = castleBorderColor;
                else if (isBorder)
                    pixels[y * size + x] = castleBorderColor;
                else
                    pixels[y * size + x] = castleColor;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        Sprite spr = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);

        SpriteRenderer sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = spr;
        sr.sortingOrder = 1;

        transform.localScale = Vector3.one * castleSize;
    }

    // ── Health Bar ─────────────────────────────────────────────────────────────

    static Sprite _sharedSprite;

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
        EnsureSprite();

        // Background
        GameObject bg = new GameObject("CastleHB_BG");
        bg.transform.SetParent(transform);
        bg.transform.localPosition = healthBarOffset / castleSize;
        bg.transform.localScale = new Vector3(healthBarWidth / castleSize, healthBarHeight / castleSize, 1f);
        SpriteRenderer bgSr = bg.AddComponent<SpriteRenderer>();
        bgSr.sprite = _sharedSprite;
        bgSr.color = new Color(0.15f, 0.15f, 0.15f);
        bgSr.sortingOrder = 5;

        // Fill
        GameObject fill = new GameObject("CastleHB_Fill");
        fill.transform.SetParent(transform);
        fill.transform.localPosition = healthBarOffset / castleSize;
        fill.transform.localScale = new Vector3(healthBarWidth / castleSize, healthBarHeight / castleSize, 1f);
        _hbFillRenderer = fill.AddComponent<SpriteRenderer>();
        _hbFillRenderer.sprite = _sharedSprite;
        _hbFillRenderer.color = Color.green;
        _hbFillRenderer.sortingOrder = 6;
        _hbFillTransform = fill.transform;
    }

    void RefreshHealthBar()
    {
        if (_hbFillTransform == null || _hbFillRenderer == null) return;

        float pct = Mathf.Clamp01(_currentHealth / maxHealth);
        float fullWidth = healthBarWidth / castleSize;
        float fillWidth = fullWidth * pct;

        Vector3 scale = _hbFillTransform.localScale;
        scale.x = fillWidth;
        _hbFillTransform.localScale = scale;

        // Left-anchor: shrink from the right
        Vector3 pos = healthBarOffset / castleSize;
        pos.x -= (fullWidth - fillWidth) * 0.5f;
        _hbFillTransform.localPosition = pos;

        // Green -> Yellow -> Red
        _hbFillRenderer.color = Color.Lerp(Color.red, Color.green, pct);
    }

    // ── Game Over UI ───────────────────────────────────────────────────────────

    void BuildGameOverUI()
    {
        GameObject canvasObj = new GameObject("GameOverCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject textObj = new GameObject("GameOverText");
        textObj.transform.SetParent(canvasObj.transform, false);

        _gameOverText = textObj.AddComponent<Text>();
        _gameOverText.text = "GAME OVER";
        _gameOverText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        _gameOverText.fontSize = 80;
        _gameOverText.color = Color.red;
        _gameOverText.alignment = TextAnchor.MiddleCenter;
        _gameOverText.fontStyle = FontStyle.Bold;

        RectTransform rt = textObj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        canvasObj.SetActive(false);
    }

    // ── Damage ─────────────────────────────────────────────────────────────────

    public void TakeDamage(float amount)
    {
        if (_gameOver) return;

        _currentHealth = Mathf.Max(0f, _currentHealth - amount);
        RefreshHealthBar();
        Debug.Log($"[Base] HP: {_currentHealth:0}/{maxHealth}  (took {amount} damage)");

        if (_currentHealth <= 0f)
            TriggerGameOver();
    }

    void TriggerGameOver()
    {
        _gameOver = true;
        Debug.Log("[Base] GAME OVER!");

        _gameOverText.transform.root.gameObject.SetActive(true);
        Time.timeScale = 0f;
    }

    public bool IsGameOver => _gameOver;
    public float CurrentHealth => _currentHealth;
    public float HealthPercent => _currentHealth / maxHealth;
}
