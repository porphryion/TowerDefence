using System;
using System.Collections.Generic;
using UnityEngine;

public class CardInventory : MonoBehaviour
{
    public static CardInventory Instance { get; private set; }
    public static event Action OnInventoryChanged;

    public const int MaxSlots = 10;

    private readonly List<CardDef> _cards = new List<CardDef>();
    private readonly List<ActiveSpecial> _activeSpecials = new List<ActiveSpecial>();

    public IReadOnlyList<CardDef> Cards => _cards;
    public IReadOnlyList<ActiveSpecial> ActiveSpecials => _activeSpecials;
    public int Count => _cards.Count;
    public bool IsFull => _cards.Count >= MaxSlots;

    public struct ActiveSpecial
    {
        public SpecialType Type;
        public int N;
        public float Value;
        public int Level;
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public int GetBuyCost(CardDef card)
    {
        var existing = FindDuplicate(card);
        if (existing != null)
            return card.UpgradeCost(existing.Level);
        return card.Cost;
    }

    public bool CanBuy(CardDef card)
    {
        if (Wallet.Instance == null) return false;
        int cost = GetBuyCost(card);
        if (Wallet.Instance.Money < cost) return false;
        if (!card.IsConsumable && FindDuplicate(card) == null && IsFull) return false;
        return true;
    }

    public bool BuyCard(CardDef card)
    {
        if (!CanBuy(card)) return false;

        int cost = GetBuyCost(card);
        if (!Wallet.Instance.TrySpend(cost))
            return false;

        if (card.IsConsumable)
        {
            ApplyConsumable(card);
            return true;
        }

        var existing = FindDuplicate(card);
        if (existing != null && existing.CanUpgrade())
        {
            existing.Level++;
        }
        else
        {
            _cards.Add(card);
        }

        RecalculateAndApply();
        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool HasDuplicate(CardDef card)
    {
        return FindDuplicate(card) != null;
    }

    public int GetDuplicateLevel(CardDef card)
    {
        var existing = FindDuplicate(card);
        return existing?.Level ?? 0;
    }

    private CardDef FindDuplicate(CardDef card)
    {
        foreach (var c in _cards)
        {
            if (c.Name == card.Name && c.CanUpgrade())
                return c;
        }
        return null;
    }

    public void SellCard(int index)
    {
        if (index < 0 || index >= _cards.Count) return;

        var card = _cards[index];
        _cards.RemoveAt(index);
        Wallet.Instance?.AddMoney(card.SellValue);

        RecalculateAndApply();
        OnInventoryChanged?.Invoke();
    }

    private void ApplyConsumable(CardDef card)
    {
        if (card.HealAmount > 0f)
            Base.Instance?.Heal(card.HealAmount);
    }

    public void RecalculateAndApply()
    {
        var total = new StatBonus();
        foreach (var card in _cards)
            total = total + card.GetTotalBonus(_cards);

        RebuildSpecials();

        Archer.Instance?.SetCardBonuses(total);
        Base.Instance?.SetCardMaxHealthBonus(total.MaxHealth);
    }

    private void RebuildSpecials()
    {
        _activeSpecials.Clear();
        foreach (var card in _cards)
        {
            if (card.Special == SpecialType.None) continue;

            int n = card.SpecialN;
            // Specials with N improve with level (reduce interval)
            if (n > 1)
                n = Mathf.Max(2, n - (card.Level - 1));

            _activeSpecials.Add(new ActiveSpecial
            {
                Type = card.Special,
                N = n,
                Value = card.SpecialValue * card.Level,
                Level = card.Level,
            });
        }
    }

    public string GetCardBonusText(int index)
    {
        if (index < 0 || index >= _cards.Count) return "";
        return _cards[index].GetBonusText(_cards);
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            OnInventoryChanged = null;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
        OnInventoryChanged = null;
    }
}
