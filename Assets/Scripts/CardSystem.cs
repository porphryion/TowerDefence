using System.Collections.Generic;
using UnityEngine;

public class CardSystem : MonoBehaviour
{
    public static CardSystem Instance { get; private set; }

    private List<CardDef> _allCards;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        BuildCardPool();
    }

    private void BuildCardPool()
    {
        _allCards = new List<CardDef>
        {
            // ═══════════════════════════════════════════════════════════
            // FLAT DAMAGE — Fire
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "Sharpened Tips",
                Description = "+5 Damage",
                Rarity = CardRarity.Common,
                Color = new Color(0.8f, 0.3f, 0.2f),
                Cost = 20, Tags = CardTag.Fire,
                BaseFlatDamage = 5f,
            },
            new CardDef
            {
                Name = "Flame Arrow",
                Description = "+12 Damage",
                Rarity = CardRarity.Rare,
                Color = new Color(0.9f, 0.4f, 0.1f),
                Cost = 50, Tags = CardTag.Fire,
                BaseFlatDamage = 12f,
            },
            new CardDef
            {
                Name = "Dragon Arrow",
                Description = "+25 Damage",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.2f, 0.05f),
                Cost = 110, Tags = CardTag.Fire,
                BaseFlatDamage = 25f,
            },
            new CardDef
            {
                Name = "Molten Tips",
                Description = "+8 DMG, +0.5 Splash",
                Rarity = CardRarity.Rare,
                Color = new Color(1f, 0.45f, 0.1f),
                Cost = 55, Tags = CardTag.Fire,
                BaseFlatDamage = 8f,
                BaseSplash = 0.5f,
            },

            // ═══════════════════════════════════════════════════════════
            // DAMAGE MULTIPLIER — Fire
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "Enchanted Quiver",
                Description = "+0.3x Damage Mult",
                Rarity = CardRarity.Rare,
                Color = new Color(0.85f, 0.5f, 0.2f),
                Cost = 65, Tags = CardTag.Fire,
                BaseDamageMult = 0.3f,
            },
            new CardDef
            {
                Name = "Blazing Fury",
                Description = "+0.8x Damage Mult",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.35f, 0.05f),
                Cost = 140, Tags = CardTag.Fire,
                BaseDamageMult = 0.8f,
            },

            // ═══════════════════════════════════════════════════════════
            // FIRE RATE — Lightning
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "Steady Aim",
                Description = "+0.3 Fire Rate",
                Rarity = CardRarity.Common,
                Color = new Color(0.9f, 0.85f, 0.2f),
                Cost = 20, Tags = CardTag.Lightning,
                BaseFireRate = 0.3f,
            },
            new CardDef
            {
                Name = "Rapid Fire",
                Description = "+0.7 Fire Rate",
                Rarity = CardRarity.Rare,
                Color = new Color(1f, 0.9f, 0.15f),
                Cost = 55, Tags = CardTag.Lightning,
                BaseFireRate = 0.7f,
            },
            new CardDef
            {
                Name = "Machine Gun",
                Description = "+1.5 Fire Rate",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 1f, 0.3f),
                Cost = 125, Tags = CardTag.Lightning,
                BaseFireRate = 1.5f,
            },
            new CardDef
            {
                Name = "Quick Draw",
                Description = "+0.5 Rate, +3 DMG",
                Rarity = CardRarity.Common,
                Color = new Color(0.95f, 0.8f, 0.3f),
                Cost = 25, Tags = CardTag.Lightning,
                BaseFireRate = 0.5f,
                BaseFlatDamage = 3f,
            },

            // ═══════════════════════════════════════════════════════════
            // EXTRA ARROWS — Lightning (boosted weight)
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "Twin Shot",
                Description = "+1 Arrow",
                Rarity = CardRarity.Common,
                Color = new Color(0.7f, 0.9f, 0.3f),
                Cost = 30, Tags = CardTag.Lightning,
                BaseExtraArrows = 1,
            },
            new CardDef
            {
                Name = "Split Shot",
                Description = "+1 Arrow, +0.2 Rate",
                Rarity = CardRarity.Rare,
                Color = new Color(0.8f, 0.8f, 0.3f),
                Cost = 60, Tags = CardTag.Lightning,
                BaseExtraArrows = 1,
                BaseFireRate = 0.2f,
            },
            new CardDef
            {
                Name = "Fan of Knives",
                Description = "+2 Arrows",
                Rarity = CardRarity.Rare,
                Color = new Color(0.75f, 0.85f, 0.25f),
                Cost = 75, Tags = CardTag.Lightning,
                BaseExtraArrows = 2,
            },
            new CardDef
            {
                Name = "Barrage",
                Description = "+3 Arrows",
                Rarity = CardRarity.Epic,
                Color = new Color(0.95f, 0.95f, 0.2f),
                Cost = 130, Tags = CardTag.Lightning,
                BaseExtraArrows = 3,
            },
            new CardDef
            {
                Name = "Arrow Storm",
                Description = "+5 Arrows",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 1f, 0.1f),
                Cost = 200, Tags = CardTag.Lightning,
                BaseExtraArrows = 5,
            },
            new CardDef
            {
                Name = "Volley Master",
                Description = "+2 Arrows, +0.3 Rate",
                Rarity = CardRarity.Rare,
                Color = new Color(0.85f, 0.9f, 0.2f),
                Cost = 80, Tags = CardTag.Lightning,
                BaseExtraArrows = 2,
                BaseFireRate = 0.3f,
            },

            // ═══════════════════════════════════════════════════════════
            // CRIT — Shadow
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "Lucky Shot",
                Description = "+8% Crit, +3 DMG",
                Rarity = CardRarity.Common,
                Color = new Color(0.5f, 0.2f, 0.6f),
                Cost = 25, Tags = CardTag.Shadow,
                BaseCritChance = 0.08f,
                BaseFlatDamage = 3f,
            },
            new CardDef
            {
                Name = "Deadly Precision",
                Description = "+15% Crit, +0.3x Crit Mult",
                Rarity = CardRarity.Rare,
                Color = new Color(0.6f, 0.2f, 0.7f),
                Cost = 55, Tags = CardTag.Shadow,
                BaseCritChance = 0.15f,
                BaseCritMult = 0.3f,
            },
            new CardDef
            {
                Name = "Assassin's Mark",
                Description = "+12% Crit, +1.5x Crit Mult",
                Rarity = CardRarity.Epic,
                Color = new Color(0.7f, 0.15f, 0.8f),
                Cost = 130, Tags = CardTag.Shadow,
                BaseCritChance = 0.12f,
                BaseCritMult = 1.5f,
            },
            new CardDef
            {
                Name = "Keen Eye",
                Description = "+10% Crit",
                Rarity = CardRarity.Common,
                Color = new Color(0.45f, 0.25f, 0.55f),
                Cost = 20, Tags = CardTag.Shadow,
                BaseCritChance = 0.10f,
            },

            // ═══════════════════════════════════════════════════════════
            // PIERCE / SPLASH — Shadow + Fire
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "Piercing Arrow",
                Description = "+1 Pierce",
                Rarity = CardRarity.Common,
                Color = new Color(0.4f, 0.3f, 0.6f),
                Cost = 25, Tags = CardTag.Shadow,
                BasePierce = 1,
            },
            new CardDef
            {
                Name = "Skewering Bolt",
                Description = "+2 Pierce, +4 DMG",
                Rarity = CardRarity.Rare,
                Color = new Color(0.5f, 0.25f, 0.65f),
                Cost = 55, Tags = CardTag.Shadow,
                BasePierce = 2,
                BaseFlatDamage = 4f,
            },
            new CardDef
            {
                Name = "Explosive Tips",
                Description = "+1.0 Splash",
                Rarity = CardRarity.Rare,
                Color = new Color(1f, 0.6f, 0.15f),
                Cost = 60, Tags = CardTag.Fire,
                BaseSplash = 1.0f,
            },
            new CardDef
            {
                Name = "Napalm Arrow",
                Description = "+1.5 Splash, +5 DMG",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.4f, 0.05f),
                Cost = 120, Tags = CardTag.Fire,
                BaseSplash = 1.5f,
                BaseFlatDamage = 5f,
            },

            // ═══════════════════════════════════════════════════════════
            // HYBRID STAT CARDS
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "War Bow",
                Description = "+6 DMG, +0.2 Rate, +1 Arrow",
                Rarity = CardRarity.Rare,
                Color = new Color(0.8f, 0.6f, 0.2f),
                Cost = 65, Tags = CardTag.Fire | CardTag.Lightning,
                BaseFlatDamage = 6f,
                BaseFireRate = 0.2f,
                BaseExtraArrows = 1,
            },
            new CardDef
            {
                Name = "Shadow Volley",
                Description = "+2 Arrows, +8% Crit",
                Rarity = CardRarity.Rare,
                Color = new Color(0.55f, 0.3f, 0.7f),
                Cost = 70, Tags = CardTag.Shadow | CardTag.Lightning,
                BaseExtraArrows = 2,
                BaseCritChance = 0.08f,
            },
            new CardDef
            {
                Name = "Glass Cannon",
                Description = "+20 DMG, +0.5x Mult",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.3f, 0.1f),
                Cost = 150, Tags = CardTag.Fire,
                BaseFlatDamage = 20f,
                BaseDamageMult = 0.5f,
            },
            new CardDef
            {
                Name = "Gatling Bow",
                Description = "+1.0 Rate, +2 Arrows",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.95f, 0.15f),
                Cost = 160, Tags = CardTag.Lightning,
                BaseFireRate = 1.0f,
                BaseExtraArrows = 2,
            },

            // ═══════════════════════════════════════════════════════════
            // SYNERGY — Tag Scaling
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "Pyromancer",
                Description = "+4 DMG per Fire card",
                SynergyText = "Scales with Fire",
                Rarity = CardRarity.Rare,
                Color = new Color(1f, 0.5f, 0.15f),
                Cost = 80, Tags = CardTag.Fire,
                SynergyBonus = inv => new StatBonus
                {
                    FlatDamage = 4f * CardDef.CountTag(inv, CardTag.Fire),
                },
            },
            new CardDef
            {
                Name = "Storm Lord",
                Description = "+0.2 Rate per Lightning card",
                SynergyText = "Scales with Lightning",
                Rarity = CardRarity.Rare,
                Color = new Color(1f, 1f, 0.4f),
                Cost = 80, Tags = CardTag.Lightning,
                SynergyBonus = inv => new StatBonus
                {
                    FireRate = 0.2f * CardDef.CountTag(inv, CardTag.Lightning),
                },
            },
            new CardDef
            {
                Name = "Shadow Master",
                Description = "+6% Crit & +3 DMG per Shadow",
                SynergyText = "Scales with Shadow",
                Rarity = CardRarity.Rare,
                Color = new Color(0.5f, 0.15f, 0.65f),
                Cost = 80, Tags = CardTag.Shadow,
                SynergyBonus = inv =>
                {
                    int c = CardDef.CountTag(inv, CardTag.Shadow);
                    return new StatBonus { CritChance = 0.06f * c, FlatDamage = 3f * c };
                },
            },
            new CardDef
            {
                Name = "Rain Caller",
                Description = "+1 Arrow per 2 Lightning cards",
                SynergyText = "Scales with Lightning",
                Rarity = CardRarity.Rare,
                Color = new Color(0.9f, 0.95f, 0.35f),
                Cost = 85, Tags = CardTag.Lightning,
                SynergyBonus = inv => new StatBonus
                {
                    ExtraArrows = CardDef.CountTag(inv, CardTag.Lightning) / 2,
                },
            },

            // ═══════════════════════════════════════════════════════════
            // SYNERGY — Cross-Tag
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "Inferno Engine",
                Description = "+0.15x Mult per card owned",
                SynergyText = "Scales with total cards",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.5f, 0.2f),
                Cost = 160, Tags = CardTag.Fire | CardTag.Lightning,
                SynergyBonus = inv => new StatBonus
                {
                    DamageMult = 0.15f * inv.Count,
                },
            },
            new CardDef
            {
                Name = "Death Dealer",
                Description = "+0.6x Crit Mult per Shadow card",
                SynergyText = "Scales with Shadow",
                Rarity = CardRarity.Epic,
                Color = new Color(0.6f, 0.1f, 0.5f),
                Cost = 150, Tags = CardTag.Shadow | CardTag.Fire,
                SynergyBonus = inv => new StatBonus
                {
                    CritMult = 0.6f * CardDef.CountTag(inv, CardTag.Shadow),
                },
            },
            new CardDef
            {
                Name = "Arsenal",
                Description = "+2 DMG & +0.1 Rate per card",
                SynergyText = "Scales with total cards",
                Rarity = CardRarity.Epic,
                Color = new Color(0.9f, 0.7f, 0.2f),
                Cost = 180, Tags = CardTag.Fire | CardTag.Lightning | CardTag.Shadow,
                SynergyBonus = inv => new StatBonus
                {
                    FlatDamage = 2f * inv.Count,
                    FireRate = 0.1f * inv.Count,
                },
            },
            new CardDef
            {
                Name = "Hail of Arrows",
                Description = "+1 Arrow per 3 cards owned",
                SynergyText = "Scales with total cards",
                Rarity = CardRarity.Epic,
                Color = new Color(0.85f, 0.85f, 0.3f),
                Cost = 140, Tags = CardTag.Lightning,
                SynergyBonus = inv => new StatBonus
                {
                    ExtraArrows = inv.Count / 3,
                },
            },

            // ═══════════════════════════════════════════════════════════
            // DEFENSE — Shield
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "Fortify",
                Description = "+200 Max HP",
                Rarity = CardRarity.Rare,
                Color = new Color(0.1f, 0.7f, 0.4f),
                Cost = 50, Tags = CardTag.Shield,
                BaseMaxHealth = 200f,
            },
            new CardDef
            {
                Name = "Iron Fortress",
                Description = "+500 Max HP",
                Rarity = CardRarity.Epic,
                Color = new Color(0.05f, 0.9f, 0.5f),
                Cost = 100, Tags = CardTag.Shield,
                BaseMaxHealth = 500f,
            },

            // ═══════════════════════════════════════════════════════════
            // CONSUMABLES
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "Repair Kit",
                Description = "Heal 150 HP",
                Rarity = CardRarity.Common,
                Color = new Color(0.2f, 0.8f, 0.3f),
                Cost = 20, Tags = CardTag.Shield,
                IsConsumable = true, HealAmount = 150f,
            },
            new CardDef
            {
                Name = "Emergency Heal",
                Description = "Heal 400 HP",
                Rarity = CardRarity.Rare,
                Color = new Color(0.1f, 0.9f, 0.4f),
                Cost = 50, Tags = CardTag.Shield,
                IsConsumable = true, HealAmount = 400f,
            },
        };
    }

    public CardDef[] DrawCards(int count)
    {
        if (_allCards == null || _allCards.Count == 0) return new CardDef[0];

        var drawn = new List<CardDef>();
        var available = new List<CardDef>(_allCards);

        for (int i = 0; i < count && available.Count > 0; i++)
        {
            int index = WeightedRandom(available);
            drawn.Add(available[index]);
            available.RemoveAt(index);
        }

        return drawn.ToArray();
    }

    private float GetWeight(CardDef card)
    {
        float baseWeight = card.Rarity switch
        {
            CardRarity.Common => 60f,
            CardRarity.Rare => 30f,
            CardRarity.Epic => 10f,
            _ => 60f,
        };

        // Boost arrow count cards so they show up more often
        if (card.BaseExtraArrows > 0)
            baseWeight *= 1.8f;

        // Synergy cards that grant arrows also get a boost
        if (card.SynergyBonus != null && card.Name.Contains("Arrow") || card.Name.Contains("Rain") || card.Name.Contains("Hail"))
            baseWeight *= 1.5f;

        return baseWeight;
    }

    private int WeightedRandom(List<CardDef> cards)
    {
        float totalWeight = 0f;
        for (int i = 0; i < cards.Count; i++)
            totalWeight += GetWeight(cards[i]);

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < cards.Count; i++)
        {
            cumulative += GetWeight(cards[i]);
            if (roll <= cumulative)
                return i;
        }

        return cards.Count - 1;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
