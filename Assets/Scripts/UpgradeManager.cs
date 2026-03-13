using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    [Header("Economy")]
    public int goldPerKill = 5;

    [Header("Card Costs")]
    public int spreadShotCost = 100;
    public int damageCost = 150;
    public int fireRateCost = 100;
    public int flashCost = 200;

    [SerializeField] private int _currentGold;
    public int CurrentGold => _currentGold;
    public bool IsUpgradeActive { get; private set; }

    // Persistent gold UI
    private Text _goldText;

    // Card panel
    private GameObject _cardPanel;
    private Button[] _cardButtons = new Button[4];
    private Text[] _cardCostTexts = new Text[4];
    private Text _skipText;

    void Awake()
    {
        Instance = this;
        _currentGold = 0;
        EnsureEventSystem();
        BuildGoldUI();
        BuildCardUI();
        _cardPanel.SetActive(false);
    }

    void EnsureEventSystem()
    {
        if (FindObjectOfType<EventSystem>() != null) return;
        GameObject esObj = new GameObject("EventSystem");
        esObj.AddComponent<EventSystem>();
        esObj.AddComponent<InputSystemUIInputModule>();
    }

    // ── Gold ────────────────────────────────────────────────────────────────────

    public void AddGold(int amount)
    {
        _currentGold += amount;
        RefreshGoldText();
    }

    void RefreshGoldText()
    {
        if (_goldText != null)
            _goldText.text = $"Gold: {_currentGold}";
    }

    // ── Persistent Gold Display (top-right) ─────────────────────────────────────

    void BuildGoldUI()
    {
        GameObject canvasObj = new GameObject("GoldCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject textObj = new GameObject("GoldText");
        textObj.transform.SetParent(canvasObj.transform, false);
        _goldText = textObj.AddComponent<Text>();
        _goldText.text = "Gold: 0";
        _goldText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        _goldText.fontSize = 32;
        _goldText.color = new Color(1f, 0.85f, 0f);
        _goldText.alignment = TextAnchor.UpperRight;
        _goldText.fontStyle = FontStyle.Bold;

        RectTransform rt = textObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-20f, -20f);
        rt.sizeDelta = new Vector2(250f, 50f);
    }

    // ── Card UI ─────────────────────────────────────────────────────────────────

    void BuildCardUI()
    {
        // Canvas
        GameObject canvasObj = new GameObject("UpgradeCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 90;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        _cardPanel = new GameObject("CardPanel");
        _cardPanel.transform.SetParent(canvasObj.transform, false);
        RectTransform panelRt = _cardPanel.AddComponent<RectTransform>();
        panelRt.anchorMin = Vector2.zero;
        panelRt.anchorMax = Vector2.one;
        panelRt.offsetMin = Vector2.zero;
        panelRt.offsetMax = Vector2.zero;

        // Semi-transparent background
        Image panelBg = _cardPanel.AddComponent<Image>();
        panelBg.color = new Color(0f, 0f, 0f, 0.7f);

        // Title
        GameObject titleObj = CreateUIText(_cardPanel.transform, "Choose an Upgrade", 48,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -40f), new Vector2(600f, 70f), Color.white);

        // 4 cards
        string[] titles = { "Spread Shot", "Power Up", "Rapid Fire", "Flash" };
        string[] descs = {
            "Fire +2 extra bullets\nin a spread pattern",
            "Double your\nbullet damage",
            "Double your\nfire rate",
            "Unlock Flash [F]\nTeleport toward cursor\n3 uses per wave"
        };
        int[] costs = { spreadShotCost, damageCost, fireRateCost, flashCost };
        Color[] colors = {
            new Color(0.2f, 0.5f, 0.9f),
            new Color(0.9f, 0.3f, 0.2f),
            new Color(0.2f, 0.8f, 0.3f),
            new Color(0.3f, 0.7f, 1.0f)
        };

        float cardWidth = 250f;
        float cardHeight = 350f;
        float spacing = 30f;
        float totalWidth = cardWidth * 4 + spacing * 3;
        float startX = -totalWidth / 2f + cardWidth / 2f;

        for (int i = 0; i < 4; i++)
        {
            float xPos = startX + i * (cardWidth + spacing);
            GameObject card = CreateCard(_cardPanel.transform, titles[i], descs[i], costs[i], colors[i],
                new Vector2(xPos, 0f), new Vector2(cardWidth, cardHeight), i);
        }

        // Skip button
        GameObject skipObj = new GameObject("SkipButton");
        skipObj.transform.SetParent(_cardPanel.transform, false);
        RectTransform skipRt = skipObj.AddComponent<RectTransform>();
        skipRt.anchorMin = new Vector2(0.5f, 0f);
        skipRt.anchorMax = new Vector2(0.5f, 0f);
        skipRt.pivot = new Vector2(0.5f, 0f);
        skipRt.anchoredPosition = new Vector2(0f, 40f);
        skipRt.sizeDelta = new Vector2(200f, 50f);

        Image skipBg = skipObj.AddComponent<Image>();
        skipBg.color = new Color(0.4f, 0.4f, 0.4f);
        Button skipBtn = skipObj.AddComponent<Button>();
        skipBtn.onClick.AddListener(OnSkip);

        GameObject skipTextObj = new GameObject("Text");
        skipTextObj.transform.SetParent(skipObj.transform, false);
        Text skipTxt = skipTextObj.AddComponent<Text>();
        skipTxt.text = "Skip";
        skipTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        skipTxt.fontSize = 28;
        skipTxt.color = Color.white;
        skipTxt.alignment = TextAnchor.MiddleCenter;
        RectTransform skipTxtRt = skipTextObj.GetComponent<RectTransform>();
        skipTxtRt.anchorMin = Vector2.zero;
        skipTxtRt.anchorMax = Vector2.one;
        skipTxtRt.offsetMin = Vector2.zero;
        skipTxtRt.offsetMax = Vector2.zero;
    }

    GameObject CreateCard(Transform parent, string title, string desc, int cost, Color color,
        Vector2 position, Vector2 size, int index)
    {
        GameObject card = new GameObject($"Card_{index}");
        card.transform.SetParent(parent, false);
        RectTransform rt = card.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;

        Image bg = card.AddComponent<Image>();
        bg.color = new Color(color.r * 0.3f, color.g * 0.3f, color.b * 0.3f, 0.95f);

        Button btn = card.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(1f, 1f, 1f, 0.15f);
        cb.pressedColor = new Color(1f, 1f, 1f, 0.3f);
        btn.colors = cb;
        _cardButtons[index] = btn;

        int capturedIndex = index;
        btn.onClick.AddListener(() => OnCardClicked(capturedIndex));

        // Color stripe at top
        GameObject stripe = new GameObject("Stripe");
        stripe.transform.SetParent(card.transform, false);
        RectTransform stripeRt = stripe.AddComponent<RectTransform>();
        stripeRt.anchorMin = new Vector2(0f, 1f);
        stripeRt.anchorMax = new Vector2(1f, 1f);
        stripeRt.pivot = new Vector2(0.5f, 1f);
        stripeRt.anchoredPosition = Vector2.zero;
        stripeRt.sizeDelta = new Vector2(0f, 8f);
        Image stripeImg = stripe.AddComponent<Image>();
        stripeImg.color = color;

        // Title
        CreateUIText(card.transform, title, 30,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -30f), new Vector2(260f, 50f), color);

        // Description
        CreateUIText(card.transform, desc, 22,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 10f), new Vector2(240f, 120f), new Color(0.85f, 0.85f, 0.85f));

        // Cost
        GameObject costObj = CreateUIText(card.transform, $"Cost: {cost} gold", 24,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 30f), new Vector2(240f, 40f), new Color(1f, 0.85f, 0f));
        _cardCostTexts[index] = costObj.GetComponent<Text>();

        return card;
    }

    GameObject CreateUIText(Transform parent, string text, int fontSize,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 anchoredPos, Vector2 size, Color color)
    {
        GameObject obj = new GameObject("Text");
        obj.transform.SetParent(parent, false);
        Text t = obj.AddComponent<Text>();
        t.text = text;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = TextAnchor.MiddleCenter;
        t.fontStyle = FontStyle.Bold;

        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        return obj;
    }

    // ── Show / Hide ─────────────────────────────────────────────────────────────

    public void ShowUpgrades()
    {
        IsUpgradeActive = true;
        RefreshCardInteractability();
        _cardPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void HideUpgrades()
    {
        _cardPanel.SetActive(false);
        Time.timeScale = 1f;
        IsUpgradeActive = false;
    }

    void RefreshCardInteractability()
    {
        int[] costs = { spreadShotCost, damageCost, fireRateCost, flashCost };
        for (int i = 0; i < 4; i++)
        {
            bool canAfford = _currentGold >= costs[i];
            // Flash already unlocked — disable that card
            if (i == 3 && Base.Instance != null && Base.Instance.flashUnlocked)
                canAfford = false;
            _cardButtons[i].interactable = canAfford;
            if (_cardCostTexts[i] != null)
                _cardCostTexts[i].color = canAfford ? new Color(1f, 0.85f, 0f) : new Color(0.5f, 0.5f, 0.5f);
        }
    }

    // ── Card Actions ────────────────────────────────────────────────────────────

    void OnCardClicked(int index)
    {
        int[] costs = { spreadShotCost, damageCost, fireRateCost, flashCost };
        if (_currentGold < costs[index]) return;

        _currentGold -= costs[index];
        RefreshGoldText();

        CursorAoE shooter = FindObjectOfType<CursorAoE>();

        switch (index)
        {
            case 0: // Spread Shot
                if (shooter == null) break;
                shooter.extraBullets += 2;
                Debug.Log($"[Upgrade] Spread shot! Now firing {1 + shooter.extraBullets} bullets");
                break;
            case 1: // Power Up
                if (shooter == null) break;
                shooter.bulletDamage *= 2f;
                Debug.Log($"[Upgrade] Damage doubled to {shooter.bulletDamage}");
                break;
            case 2: // Rapid Fire
                if (shooter == null) break;
                shooter.fireInterval = Mathf.Max(0.02f, shooter.fireInterval * 0.5f);
                Debug.Log($"[Upgrade] Fire rate doubled, interval: {shooter.fireInterval}");
                break;
            case 3: // Flash
                if (Base.Instance != null)
                {
                    Base.Instance.flashUnlocked = true;
                    Base.Instance.ResetFlashCharges();
                    Debug.Log("[Upgrade] Flash unlocked! Press F to teleport toward cursor.");
                }
                break;
        }

        HideUpgrades();
    }

    void OnSkip()
    {
        Debug.Log("[Upgrade] Skipped");
        HideUpgrades();
    }
}
