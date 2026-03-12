using System;
using System.Collections.Generic;
using UnityEngine;

public class CardInventory : MonoBehaviour
{
    public static CardInventory Instance { get; private set; }
    public static event Action OnInventoryChanged;

    public const int MaxSlots = 10;

    private readonly List<CardDef> _cards = new List<CardDef>();

    public IReadOnlyList<CardDef> Cards => _cards;
    public int Count => _cards.Count;
    public bool IsFull => _cards.Count >= MaxSlots;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public bool CanBuy(CardDef card)
    {
        if (Wallet.Instance == null) return false;
        if (Wallet.Instance.Money < card.Cost) return false;
        if (!card.IsConsumable && IsFull) return false;
        return true;
    }

    public bool BuyCard(CardDef card)
    {
        if (!CanBuy(card)) return false;

        if (!Wallet.Instance.TrySpend(card.Cost))
            return false;

        if (card.IsConsumable)
        {
            ApplyConsumable(card);
            return true;
        }

        _cards.Add(card);
        RecalculateAndApply();
        OnInventoryChanged?.Invoke();
        return true;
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

        // Apply archer stats
        Archer.Instance?.SetCardBonuses(total);

        // Apply health bonus
        Base.Instance?.SetCardMaxHealthBonus(total.MaxHealth);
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
