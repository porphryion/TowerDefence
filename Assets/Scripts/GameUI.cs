using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    // HUD
    private Text _waveText;
    private Text _healthText;
    private Text _killText;
    private Text _moneyText;
    private Text _statsText;
    private Image _healthFillImage;
    private int _killCount;

    // Panels
    private GameObject _gameOverPanel;
    private GameObject _shopPanel;
    private Text _gameOverScoreText;
    private Text _shopWaveText;
    private Text _shopMoneyText;
    private Text _shopStatsText;

    // Shop cards (3 offered)
    private GameObject[] _shopSlots = new GameObject[3];
    private Text[] _shopNameTexts = new Text[3];
    private Text[] _shopDescTexts = new Text[3];
    private Text[] _shopRarityTexts = new Text[3];
    private Text[] _shopBonusTexts = new Text[3];
    private Text[] _shopCostTexts = new Text[3];
    private Text[] _shopTagTexts = new Text[3];
    private Image[] _shopBGImages = new Image[3];
    private Button[] _shopButtons = new Button[3];
    private CardDef[] _drawnCards;

    // Inventory display (6 slots)
    private GameObject[] _invSlots = new GameObject[CardInventory.MaxSlots];
    private Text[] _invNameTexts = new Text[CardInventory.MaxSlots];
    private Text[] _invBonusTexts = new Text[CardInventory.MaxSlots];
    private Text[] _invSellTexts = new Text[CardInventory.MaxSlots];
    private Image[] _invBGImages = new Image[CardInventory.MaxSlots];
    private Button[] _invSellButtons = new Button[CardInventory.MaxSlots];
    private Text _invCountText;

    // Reroll
    private Button _rerollButton;
    private Text _rerollText;
    private const int BaseRerollCost = 5;
    private int _rerollCount;

    void Awake()
    {
        CreateCanvas();
    }

    void OnEnable()
    {
        GameManager.OnWaveStarted += UpdateWaveDisplay;
        GameManager.OnGameStateChanged += HandleGameStateChanged;
        Base.OnHealthChanged += UpdateHealthDisplay;
        Enemy.OnEnemyDied += OnEnemyKilled;
        Wallet.OnMoneyChanged += UpdateMoneyDisplay;
        CardInventory.OnInventoryChanged += OnInventoryChanged;
    }

    void OnDisable()
    {
        GameManager.OnWaveStarted -= UpdateWaveDisplay;
        GameManager.OnGameStateChanged -= HandleGameStateChanged;
        Base.OnHealthChanged -= UpdateHealthDisplay;
        Enemy.OnEnemyDied -= OnEnemyKilled;
        Wallet.OnMoneyChanged -= UpdateMoneyDisplay;
        CardInventory.OnInventoryChanged -= OnInventoryChanged;
    }

    void Update()
    {
        UpdateStatsHUD();
    }

    private void UpdateWaveDisplay(int wave)
    {
        if (_waveText != null)
        {
            bool isBoss = wave % 5 == 0;
            _waveText.text = isBoss ? $"BOSS WAVE {wave}" : $"Wave {wave}";
            _waveText.color = isBoss ? new Color(1f, 0.3f, 0.2f) : Color.white;
        }
    }

    private void UpdateHealthDisplay(float current, float max)
    {
        if (_healthText != null)
            _healthText.text = $"HP: {current:0}/{max:0}";

        if (_healthFillImage != null)
        {
            float percent = max > 0f ? current / max : 0f;
            _healthFillImage.fillAmount = percent;
            _healthFillImage.color = Color.Lerp(Color.red, Color.green, percent);
        }
    }

    private void OnEnemyKilled(Enemy enemy)
    {
        _killCount++;
        if (_killText != null)
            _killText.text = $"Kills: {_killCount}";
    }

    private void UpdateMoneyDisplay(int money)
    {
        if (_moneyText != null)
            _moneyText.text = $"${money}";

        if (_shopMoneyText != null)
            _shopMoneyText.text = $"${money}";

        if (_shopPanel != null && _shopPanel.activeSelf)
            RefreshShopInteractable();
    }

    private void UpdateStatsHUD()
    {
        if (_statsText == null || Archer.Instance == null) return;

        var a = Archer.Instance;
        _statsText.text = $"DPS:{a.EffectiveDPS:0}  DMG:{a.EffectiveDamage:0.#}  RATE:{a.EffectiveFireRate:0.#}  x{a.EffectiveArrows}";
    }

    private void OnInventoryChanged()
    {
        RefreshInventoryDisplay();
        UpdateShopStatsText();
    }

    private void HandleGameStateChanged(GameManager.GameState state)
    {
        switch (state)
        {
            case GameManager.GameState.Shopping:
                ShowShop();
                break;
            case GameManager.GameState.Playing:
                HideShop();
                break;
            case GameManager.GameState.GameOver:
                HideShop();
                ShowGameOver();
                break;
        }
    }

    // ── Shop Logic ───────────────────────────────────────────────────────

    private void ShowShop()
    {
        if (_shopPanel == null) return;

        int nextWave = (GameManager.Instance?.CurrentWave ?? 0) + 1;
        if (_shopWaveText != null)
            _shopWaveText.text = $"Wave {nextWave} incoming!";

        _rerollCount = 0;
        DrawNewCards();
        RefreshInventoryDisplay();
        UpdateShopStatsText();
        UpdateRerollButton();
        _shopPanel.SetActive(true);
    }

    private void HideShop()
    {
        if (_shopPanel != null)
            _shopPanel.SetActive(false);
    }

    private void DrawNewCards()
    {
        if (CardSystem.Instance == null) return;

        int currentWave = GameManager.Instance?.CurrentWave ?? 0;
        _drawnCards = CardSystem.Instance.DrawCards(3, currentWave);
        var inv = CardInventory.Instance != null
            ? new List<CardDef>(CardInventory.Instance.Cards)
            : new List<CardDef>();

        for (int i = 0; i < 3; i++)
        {
            if (i < _drawnCards.Length)
            {
                _shopSlots[i].SetActive(true);
                var card = _drawnCards[i];

                _shopNameTexts[i].text = card.Name;
                _shopDescTexts[i].text = card.Description;
                _shopRarityTexts[i].text = card.Rarity.ToString().ToUpper();
                _shopRarityTexts[i].color = GetRarityColor(card.Rarity);
                int buyCost = CardInventory.Instance != null
                    ? CardInventory.Instance.GetBuyCost(card) : card.Cost;
                bool isUpgrade = CardInventory.Instance != null
                    && CardInventory.Instance.HasDuplicate(card);
                int dupLevel = CardInventory.Instance != null
                    ? CardInventory.Instance.GetDuplicateLevel(card) : 0;
                _shopCostTexts[i].text = isUpgrade
                    ? $"${buyCost} UP Lv.{dupLevel + 1}"
                    : $"${buyCost}";
                _shopTagTexts[i].text = card.GetTagString();
                _shopTagTexts[i].color = GetTagColor(card.Tags);

                string bonus = card.GetBonusText(inv);
                _shopBonusTexts[i].text = bonus;
                _shopBonusTexts[i].color = card.SynergyBonus != null
                    ? new Color(0.4f, 1f, 0.6f)
                    : new Color(0.8f, 0.8f, 0.6f);

                _shopBGImages[i].color = CardBGColor(card);
            }
            else
            {
                _shopSlots[i].SetActive(false);
            }
        }

        RefreshShopInteractable();
    }

    private void RefreshShopInteractable()
    {
        if (_drawnCards == null) return;

        for (int i = 0; i < 3; i++)
        {
            if (!_shopSlots[i].activeSelf || i >= _drawnCards.Length) continue;

            bool canBuy = CardInventory.Instance != null && CardInventory.Instance.CanBuy(_drawnCards[i]);
            _shopButtons[i].interactable = canBuy;
            _shopCostTexts[i].color = canBuy ? new Color(1f, 0.85f, 0.2f) : new Color(0.6f, 0.3f, 0.3f);
        }

        UpdateRerollButton();
    }

    private void OnBuyCard(int index)
    {
        if (CardInventory.Instance == null) return;
        if (_drawnCards == null || index >= _drawnCards.Length) return;

        if (CardInventory.Instance.BuyCard(_drawnCards[index]))
        {
            _shopSlots[index].SetActive(false);
            RefreshShopInteractable();
            RefreshInventoryDisplay();
            RefreshShopBonusTexts();
            UpdateShopStatsText();
        }
    }

    private int CurrentRerollCost => BaseRerollCost * (1 << _rerollCount);

    private void OnReroll()
    {
        if (Wallet.Instance == null || !Wallet.Instance.TrySpend(CurrentRerollCost)) return;
        _rerollCount++;
        DrawNewCards();
        UpdateRerollButton();
    }

    private void UpdateRerollButton()
    {
        if (_rerollButton == null) return;
        int money = Wallet.Instance != null ? Wallet.Instance.Money : 0;
        _rerollButton.interactable = money >= CurrentRerollCost;
        if (_rerollText != null)
            _rerollText.text = $"REROLL ${CurrentRerollCost}";
    }

    private void RefreshShopBonusTexts()
    {
        if (_drawnCards == null) return;
        var inv = CardInventory.Instance != null
            ? new List<CardDef>(CardInventory.Instance.Cards)
            : new List<CardDef>();

        for (int i = 0; i < 3; i++)
        {
            if (!_shopSlots[i].activeSelf || i >= _drawnCards.Length) continue;
            _shopBonusTexts[i].text = _drawnCards[i].GetBonusText(inv);
        }
    }

    private void RefreshInventoryDisplay()
    {
        var inventory = CardInventory.Instance;
        int count = inventory != null ? inventory.Count : 0;

        if (_invCountText != null)
            _invCountText.text = $"YOUR CARDS ({count}/{CardInventory.MaxSlots})";

        for (int i = 0; i < CardInventory.MaxSlots; i++)
        {
            if (i < count)
            {
                _invSlots[i].SetActive(true);
                var card = inventory.Cards[i];

                string lvlTag = card.Level > 1 ? $" Lv.{card.Level}" : "";
                _invNameTexts[i].text = card.Name + lvlTag;
                _invBonusTexts[i].text = inventory.GetCardBonusText(i);
                _invBonusTexts[i].color = card.SynergyBonus != null
                    ? new Color(0.4f, 1f, 0.6f)
                    : new Color(0.8f, 0.8f, 0.6f);
                _invSellTexts[i].text = $"SELL ${card.SellValue}";
                _invBGImages[i].color = CardBGColor(card);
                _invSellButtons[i].gameObject.SetActive(true);
            }
            else
            {
                _invSlots[i].SetActive(true);
                _invNameTexts[i].text = "";
                _invBonusTexts[i].text = "";
                _invSellTexts[i].text = "";
                _invBGImages[i].color = new Color(0.08f, 0.08f, 0.1f, 0.4f);
                _invSellButtons[i].gameObject.SetActive(false);
            }
        }
    }

    private void UpdateShopStatsText()
    {
        if (_shopStatsText == null || Archer.Instance == null) return;

        var a = Archer.Instance;
        _shopStatsText.text = $"DPS: {a.EffectiveDPS:0}  |  DMG: {a.EffectiveDamage:0.#}  |  RATE: {a.EffectiveFireRate:0.#}  |  ARROWS: {a.EffectiveArrows}  |  CRIT: {a.EffectiveCritChance * 100:0}%";
    }

    private void OnSellCard(int index)
    {
        CardInventory.Instance?.SellCard(index);
        RefreshInventoryDisplay();
        RefreshShopInteractable();
        RefreshShopBonusTexts();
        UpdateShopStatsText();
    }

    private void ShowGameOver()
    {
        if (_gameOverPanel == null) return;

        if (_gameOverScoreText != null)
        {
            float dps = Archer.Instance != null ? Archer.Instance.EffectiveDPS : 0f;
            _gameOverScoreText.text = $"Waves survived: {GameManager.Instance?.CurrentWave ?? 0}\n" +
                $"Enemies killed: {_killCount}\nFinal DPS: {dps:0}";
        }
        _gameOverPanel.SetActive(true);
    }

    // ── UI Construction ──────────────────────────────────────────────────

    private void CreateCanvas()
    {
        var canvasGO = new GameObject("UICanvas");
        canvasGO.transform.SetParent(transform);

        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        if (FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var esGO = new GameObject("EventSystem");
            esGO.transform.SetParent(transform);
            esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esGO.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        CreateHUD(canvasGO.transform);
        CreateShopPanel(canvasGO.transform);
        CreateGameOverPanel(canvasGO.transform);
    }

    private void CreateHUD(Transform parent)
    {
        _waveText = MakeText(parent, "WaveText", "Wave 1",
            new Vector2(0.5f, 1f), new Vector2(0, -15), new Vector2(300, 35), 26);

        _healthText = MakeText(parent, "HealthText", "HP: 1000/1000",
            new Vector2(0f, 1f), new Vector2(150, -15), new Vector2(280, 35), 20,
            TextAnchor.UpperLeft);

        _killText = MakeText(parent, "KillText", "Kills: 0",
            new Vector2(1f, 1f), new Vector2(-150, -15), new Vector2(250, 35), 20,
            TextAnchor.UpperRight);

        _moneyText = MakeText(parent, "MoneyText", "$30",
            new Vector2(1f, 1f), new Vector2(-150, -42), new Vector2(250, 35), 24,
            TextAnchor.UpperRight);
        _moneyText.color = new Color(1f, 0.85f, 0.2f);

        // Archer stats line
        _statsText = MakeText(parent, "StatsText", "DPS:10  DMG:10  RATE:1  x1",
            new Vector2(0.5f, 0f), new Vector2(0, 15), new Vector2(500, 30), 16);
        _statsText.color = new Color(0.7f, 0.7f, 0.8f);

        // Health bar
        var healthBarBG = MakeImage(parent, "HealthBarBG",
            new Color(0.2f, 0.2f, 0.2f, 0.8f),
            new Vector2(0f, 1f), new Vector2(15, -42), new Vector2(220, 16));
        healthBarBG.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);

        var fillGO = new GameObject("HealthBarFill");
        fillGO.transform.SetParent(healthBarBG.transform, false);
        _healthFillImage = fillGO.AddComponent<Image>();
        _healthFillImage.color = Color.green;
        _healthFillImage.type = Image.Type.Filled;
        _healthFillImage.fillMethod = Image.FillMethod.Horizontal;
        _healthFillImage.fillAmount = 1f;
        var fillRect = fillGO.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;
        fillRect.anchoredPosition = Vector2.zero;
    }

    private void CreateShopPanel(Transform parent)
    {
        _shopPanel = new GameObject("ShopPanel");
        _shopPanel.transform.SetParent(parent, false);

        var panelImage = _shopPanel.AddComponent<Image>();
        panelImage.color = new Color(0.02f, 0.02f, 0.05f, 0.85f);

        var panelRect = _shopPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;

        // Title
        _shopWaveText = MakeText(_shopPanel.transform, "Title", "Wave 2 incoming!",
            new Vector2(0.5f, 0.94f), Vector2.zero, new Vector2(400, 35), 28);

        // Money + stats
        _shopMoneyText = MakeText(_shopPanel.transform, "Money", "$30",
            new Vector2(0.5f, 0.895f), new Vector2(-100, 0), new Vector2(150, 30), 24);
        _shopMoneyText.color = new Color(1f, 0.85f, 0.2f);

        _shopStatsText = MakeText(_shopPanel.transform, "Stats", "DPS: 10",
            new Vector2(0.5f, 0.895f), new Vector2(100, 0), new Vector2(450, 25), 13);
        _shopStatsText.color = new Color(0.7f, 0.8f, 0.9f);

        // Shop label
        MakeText(_shopPanel.transform, "ShopLabel", "BUY CARDS",
            new Vector2(0.5f, 0.84f), Vector2.zero, new Vector2(300, 25), 16);

        // 3 shop card slots
        float cardW = 165f;
        float cardH = 240f;
        float spacing = 22f;
        float totalW = cardW * 3 + spacing * 2;
        float startX = -totalW * 0.5f + cardW * 0.5f;

        for (int i = 0; i < 3; i++)
        {
            float xPos = startX + i * (cardW + spacing);
            CreateShopCard(i, _shopPanel.transform, new Vector2(xPos, 0f),
                new Vector2(0.5f, 0.62f), cardW, cardH);
        }

        // Inventory section (2 rows of 5)
        _invCountText = MakeText(_shopPanel.transform, "InvLabel", "YOUR CARDS (0/10)",
            new Vector2(0.5f, 0.38f), Vector2.zero, new Vector2(300, 25), 16);

        float invW = 95f;
        float invH = 80f;
        float invSpacing = 8f;
        int cols = 5;
        float invTotalW = invW * cols + invSpacing * (cols - 1);
        float invStartX = -invTotalW * 0.5f + invW * 0.5f;

        for (int i = 0; i < CardInventory.MaxSlots; i++)
        {
            int col = i % cols;
            int row = i / cols;
            float xPos = invStartX + col * (invW + invSpacing);
            float yAnchor = row == 0 ? 0.29f : 0.17f;
            CreateInventorySlot(i, _shopPanel.transform, new Vector2(xPos, 0f),
                new Vector2(0.5f, yAnchor), invW, invH);
        }

        // Reroll button
        var rerollGO = MakeButton(_shopPanel.transform, "RerollBtn",
            $"REROLL ${BaseRerollCost}", new Color(0.5f, 0.4f, 0.2f, 0.9f),
            new Vector2(0.35f, 0.08f), new Vector2(140, 40), 17);
        _rerollButton = rerollGO.GetComponent<Button>();
        _rerollText = rerollGO.GetComponentInChildren<Text>();
        _rerollButton.onClick.AddListener(OnReroll);

        // Next Wave button
        var nextGO = MakeButton(_shopPanel.transform, "NextWaveBtn",
            "NEXT WAVE", new Color(0.2f, 0.65f, 0.3f, 1f),
            new Vector2(0.65f, 0.08f), new Vector2(170, 40), 19);
        nextGO.GetComponent<Button>().onClick.AddListener(() => GameManager.Instance?.CloseShop());

        _shopPanel.SetActive(false);
    }

    private void CreateShopCard(int index, Transform parent, Vector2 offset,
        Vector2 anchor, float width, float height)
    {
        var cardGO = new GameObject($"ShopCard_{index}");
        cardGO.transform.SetParent(parent, false);
        _shopSlots[index] = cardGO;

        var bgImage = cardGO.AddComponent<Image>();
        bgImage.color = new Color(0.12f, 0.12f, 0.15f, 0.95f);
        _shopBGImages[index] = bgImage;

        var cardRect = cardGO.GetComponent<RectTransform>();
        cardRect.anchorMin = anchor;
        cardRect.anchorMax = anchor;
        cardRect.sizeDelta = new Vector2(width, height);
        cardRect.anchoredPosition = offset;

        _shopRarityTexts[index] = MakeText(cardGO.transform, "Rarity", "COMMON",
            new Vector2(0.5f, 1f), new Vector2(0, -10), new Vector2(width - 10, 20), 11);

        _shopTagTexts[index] = MakeText(cardGO.transform, "Tags", "Fire",
            new Vector2(0.5f, 1f), new Vector2(0, -26), new Vector2(width - 10, 18), 10);

        _shopNameTexts[index] = MakeText(cardGO.transform, "Name", "Card",
            new Vector2(0.5f, 0.68f), Vector2.zero, new Vector2(width - 10, 32), 17);
        _shopNameTexts[index].fontStyle = FontStyle.Bold;

        _shopDescTexts[index] = MakeText(cardGO.transform, "Desc", "",
            new Vector2(0.5f, 0.50f), Vector2.zero, new Vector2(width - 10, 36), 12);
        _shopDescTexts[index].color = new Color(0.85f, 0.85f, 0.75f);

        _shopBonusTexts[index] = MakeText(cardGO.transform, "Bonus", "",
            new Vector2(0.5f, 0.34f), Vector2.zero, new Vector2(width - 10, 28), 11);
        _shopBonusTexts[index].color = new Color(0.4f, 1f, 0.6f);

        _shopCostTexts[index] = MakeText(cardGO.transform, "Cost", "$30",
            new Vector2(0.5f, 0.15f), Vector2.zero, new Vector2(width - 10, 28), 20);
        _shopCostTexts[index].color = new Color(1f, 0.85f, 0.2f);

        var btn = cardGO.AddComponent<Button>();
        btn.targetGraphic = bgImage;
        _shopButtons[index] = btn;

        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.2f, 1.2f, 1.3f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.85f, 1f);
        colors.disabledColor = new Color(0.4f, 0.4f, 0.4f, 0.6f);
        btn.colors = colors;

        int ci = index;
        btn.onClick.AddListener(() => OnBuyCard(ci));
    }

    private void CreateInventorySlot(int index, Transform parent, Vector2 offset,
        Vector2 anchor, float width, float height)
    {
        var slotGO = new GameObject($"InvSlot_{index}");
        slotGO.transform.SetParent(parent, false);
        _invSlots[index] = slotGO;

        var bgImage = slotGO.AddComponent<Image>();
        bgImage.color = new Color(0.08f, 0.08f, 0.1f, 0.4f);
        _invBGImages[index] = bgImage;

        var slotRect = slotGO.GetComponent<RectTransform>();
        slotRect.anchorMin = anchor;
        slotRect.anchorMax = anchor;
        slotRect.sizeDelta = new Vector2(width, height);
        slotRect.anchoredPosition = offset;

        _invNameTexts[index] = MakeText(slotGO.transform, "Name", "",
            new Vector2(0.5f, 0.82f), Vector2.zero, new Vector2(width - 4, 24), 11);
        _invNameTexts[index].fontStyle = FontStyle.Bold;

        _invBonusTexts[index] = MakeText(slotGO.transform, "Bonus", "",
            new Vector2(0.5f, 0.55f), Vector2.zero, new Vector2(width - 4, 24), 9);

        _invSellTexts[index] = MakeText(slotGO.transform, "SellPrice", "",
            new Vector2(0.5f, 0.32f), Vector2.zero, new Vector2(width - 4, 20), 9);
        _invSellTexts[index].color = new Color(1f, 0.85f, 0.2f);

        var sellGO = MakeButton(slotGO.transform, "SellBtn", "SELL",
            new Color(0.6f, 0.2f, 0.2f, 0.9f),
            new Vector2(0.5f, 0.08f), new Vector2(width - 12, 20), 10);
        _invSellButtons[index] = sellGO.GetComponent<Button>();

        int ci = index;
        _invSellButtons[index].onClick.AddListener(() => OnSellCard(ci));
    }

    private void CreateGameOverPanel(Transform parent)
    {
        _gameOverPanel = new GameObject("GameOverPanel");
        _gameOverPanel.transform.SetParent(parent, false);

        var panelImage = _gameOverPanel.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.75f);

        var panelRect = _gameOverPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;

        MakeText(_gameOverPanel.transform, "Title", "GAME OVER",
            new Vector2(0.5f, 0.65f), Vector2.zero, new Vector2(400, 60), 48);

        _gameOverScoreText = MakeText(_gameOverPanel.transform, "Score", "",
            new Vector2(0.5f, 0.50f), Vector2.zero, new Vector2(400, 80), 20);

        var restartGO = MakeButton(_gameOverPanel.transform, "RestartBtn", "RESTART",
            new Color(0.3f, 0.6f, 0.3f, 1f),
            new Vector2(0.5f, 0.36f), new Vector2(200, 50), 24);
        restartGO.GetComponent<Button>().onClick.AddListener(() => GameManager.Instance?.RestartGame());

        _gameOverPanel.SetActive(false);
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private Text MakeText(Transform parent, string name, string content,
        Vector2 anchor, Vector2 position, Vector2 size, int fontSize,
        TextAnchor alignment = TextAnchor.MiddleCenter)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);

        var text = go.AddComponent<Text>();
        text.text = content;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = alignment;

        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        return text;
    }

    private Image MakeImage(Transform parent, string name, Color color,
        Vector2 anchor, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);

        var image = go.AddComponent<Image>();
        image.color = color;

        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        return image;
    }

    private GameObject MakeButton(Transform parent, string name, string label,
        Color bgColor, Vector2 anchor, Vector2 size, int fontSize)
    {
        var btnGO = new GameObject(name);
        btnGO.transform.SetParent(parent, false);

        var btnImage = btnGO.AddComponent<Image>();
        btnImage.color = bgColor;

        var btnRect = btnGO.GetComponent<RectTransform>();
        btnRect.anchorMin = anchor;
        btnRect.anchorMax = anchor;
        btnRect.sizeDelta = size;
        btnRect.anchoredPosition = Vector2.zero;

        var btnText = MakeText(btnGO.transform, $"{name}Text", label,
            new Vector2(0.5f, 0.5f), Vector2.zero, size, fontSize);
        var textRect = btnText.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.anchoredPosition = Vector2.zero;

        var btn = btnGO.AddComponent<Button>();
        btn.targetGraphic = btnImage;

        return btnGO;
    }

    private static Color CardBGColor(CardDef card)
    {
        return new Color(
            card.Color.r * 0.18f + 0.06f,
            card.Color.g * 0.18f + 0.06f,
            card.Color.b * 0.18f + 0.06f,
            0.95f);
    }

    private static Color GetRarityColor(CardRarity rarity)
    {
        return rarity switch
        {
            CardRarity.Common => new Color(0.7f, 0.7f, 0.7f),
            CardRarity.Rare => new Color(0.3f, 0.6f, 1f),
            CardRarity.Epic => new Color(0.8f, 0.4f, 1f),
            CardRarity.Legendary => new Color(1f, 0.8f, 0.2f),
            _ => Color.white,
        };
    }

    private static Color GetTagColor(CardTag tags)
    {
        int count = 0;
        if ((tags & CardTag.Fire) != 0) count++;
        if ((tags & CardTag.Lightning) != 0) count++;
        if ((tags & CardTag.Shadow) != 0) count++;
        if ((tags & CardTag.Shield) != 0) count++;
        if (count > 1) return new Color(0.7f, 0.4f, 0.9f);

        if ((tags & CardTag.Fire) != 0) return new Color(1f, 0.5f, 0.2f);
        if ((tags & CardTag.Lightning) != 0) return new Color(1f, 0.95f, 0.3f);
        if ((tags & CardTag.Shadow) != 0) return new Color(0.6f, 0.3f, 0.8f);
        if ((tags & CardTag.Shield) != 0) return new Color(0.3f, 0.85f, 0.5f);
        return new Color(0.6f, 0.6f, 0.6f);
    }
}
