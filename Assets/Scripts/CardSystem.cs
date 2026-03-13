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
            // FIRE PATH — Raw Damage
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
                Name = "Ember Coating",
                Description = "+3 DMG, +0.3 Splash",
                Rarity = CardRarity.Common,
                Color = new Color(0.85f, 0.35f, 0.15f),
                Cost = 25, Tags = CardTag.Fire,
                BaseFlatDamage = 3f,
                BaseSplash = 0.3f,
            },
            new CardDef
            {
                Name = "Flame Arrow",
                Description = "+12 Damage",
                Rarity = CardRarity.Rare,
                Color = new Color(0.9f, 0.4f, 0.1f),
                Cost = 55, Tags = CardTag.Fire,
                BaseFlatDamage = 12f,
            },
            new CardDef
            {
                Name = "Molten Tips",
                Description = "+8 DMG, +0.5 Splash",
                Rarity = CardRarity.Rare,
                Color = new Color(1f, 0.45f, 0.1f),
                Cost = 60, Tags = CardTag.Fire,
                BaseFlatDamage = 8f,
                BaseSplash = 0.5f,
            },
            // KEY SYNERGY: multiplicative damage per Fire card
            new CardDef
            {
                Name = "Pyromancer",
                Description = "x1.15 DMG per Fire card",
                SynergyText = "Scales with Fire",
                Rarity = CardRarity.Rare,
                Color = new Color(1f, 0.5f, 0.15f),
                Cost = 85, Tags = CardTag.Fire,
                SynergyBonus = inv => new StatBonus
                {
                    FinalDamageMult = 0.15f * CardDef.CountTag(inv, CardTag.Fire),
                },
            },
            new CardDef
            {
                Name = "Dragon's Breath",
                Description = "+25 DMG, +1.0 Splash",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.2f, 0.05f),
                Cost = 130, Tags = CardTag.Fire,
                BaseFlatDamage = 25f,
                BaseSplash = 1.0f,
            },
            // KEY SYNERGY: stacks with Pyromancer for exponential damage
            new CardDef
            {
                Name = "Inferno Core",
                Description = "x1.25 DMG per Fire card",
                SynergyText = "Scales with Fire",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.3f, 0.0f),
                Cost = 170, Tags = CardTag.Fire, MinWave = 5,
                SynergyBonus = inv => new StatBonus
                {
                    FinalDamageMult = 0.25f * CardDef.CountTag(inv, CardTag.Fire),
                },
            },
            new CardDef
            {
                Name = "Enchanted Quiver",
                Description = "+0.3x Damage Mult",
                Rarity = CardRarity.Rare,
                Color = new Color(0.85f, 0.5f, 0.2f),
                Cost = 70, Tags = CardTag.Fire,
                BaseDamageMult = 0.3f,
            },
            new CardDef
            {
                Name = "Blazing Fury",
                Description = "+0.8x Damage Mult",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.35f, 0.05f),
                Cost = 150, Tags = CardTag.Fire, MinWave = 4,
                BaseDamageMult = 0.8f,
            },
            // LEGENDARY: massive AoE explosion
            new CardDef
            {
                Name = "Phoenix Arrow",
                Description = "Every 8th volley: 10x DMG explosion",
                Rarity = CardRarity.Legendary,
                Color = new Color(1f, 0.6f, 0.0f),
                Cost = 400, Tags = CardTag.Fire, MinWave = 10,
                Special = SpecialType.ExplosiveEveryN,
                SpecialN = 8, SpecialValue = 10f,
            },

            // ═══════════════════════════════════════════════════════════
            // LIGHTNING PATH — Attack Speed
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
                Name = "Quick Draw",
                Description = "+0.5 Rate, +3 DMG",
                Rarity = CardRarity.Common,
                Color = new Color(0.95f, 0.8f, 0.3f),
                Cost = 25, Tags = CardTag.Lightning,
                BaseFireRate = 0.5f,
                BaseFlatDamage = 3f,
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
            // KEY SYNERGY: multiplicative rate per Lightning
            new CardDef
            {
                Name = "Storm Lord",
                Description = "x1.15 RATE per Lightning card",
                SynergyText = "Scales with Lightning",
                Rarity = CardRarity.Rare,
                Color = new Color(1f, 1f, 0.4f),
                Cost = 85, Tags = CardTag.Lightning,
                SynergyBonus = inv => new StatBonus
                {
                    FinalFireRateMult = 0.15f * CardDef.CountTag(inv, CardTag.Lightning),
                },
            },
            new CardDef
            {
                Name = "Machine Gun",
                Description = "+1.5 Fire Rate",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 1f, 0.3f),
                Cost = 140, Tags = CardTag.Lightning, MinWave = 4,
                BaseFireRate = 1.5f,
            },
            // KEY SYNERGY: speed + damage crossover
            new CardDef
            {
                Name = "Overcharge",
                Description = "x1.2 RATE per Lightning, +3 DMG per Lightning",
                SynergyText = "Scales with Lightning",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.95f, 0.1f),
                Cost = 160, Tags = CardTag.Lightning, MinWave = 5,
                SynergyBonus = inv =>
                {
                    int c = CardDef.CountTag(inv, CardTag.Lightning);
                    return new StatBonus
                    {
                        FinalFireRateMult = 0.2f * c,
                        FlatDamage = 3f * c,
                    };
                },
            },
            // LEGENDARY: lightning AoE
            new CardDef
            {
                Name = "Thunder God",
                Description = "Every 7th volley: lightning hits all nearby enemies",
                Rarity = CardRarity.Legendary,
                Color = new Color(0.8f, 0.8f, 1f),
                Cost = 400, Tags = CardTag.Lightning, MinWave = 10,
                Special = SpecialType.LightningEveryN,
                SpecialN = 7, SpecialValue = 3f, // radius
            },

            // ═══════════════════════════════════════════════════════════
            // SHADOW PATH — Crit
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "Keen Eye",
                Description = "+10% Crit",
                Rarity = CardRarity.Common,
                Color = new Color(0.45f, 0.25f, 0.55f),
                Cost = 20, Tags = CardTag.Shadow,
                BaseCritChance = 0.10f,
            },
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
            // KEY SYNERGY: crit scaling per Shadow
            new CardDef
            {
                Name = "Shadow Master",
                Description = "+6% Crit & +3 DMG per Shadow",
                SynergyText = "Scales with Shadow",
                Rarity = CardRarity.Rare,
                Color = new Color(0.5f, 0.15f, 0.65f),
                Cost = 85, Tags = CardTag.Shadow,
                SynergyBonus = inv =>
                {
                    int c = CardDef.CountTag(inv, CardTag.Shadow);
                    return new StatBonus { CritChance = 0.06f * c, FlatDamage = 3f * c };
                },
            },
            new CardDef
            {
                Name = "Assassin's Mark",
                Description = "+12% Crit, +1.5x Crit Mult",
                Rarity = CardRarity.Epic,
                Color = new Color(0.7f, 0.15f, 0.8f),
                Cost = 140, Tags = CardTag.Shadow, MinWave = 4,
                BaseCritChance = 0.12f,
                BaseCritMult = 1.5f,
            },
            // KEY SYNERGY: multiplicative crit mult per Shadow
            new CardDef
            {
                Name = "Death Dealer",
                Description = "x1.25 CRIT MULT per Shadow card",
                SynergyText = "Scales with Shadow",
                Rarity = CardRarity.Epic,
                Color = new Color(0.6f, 0.1f, 0.5f),
                Cost = 170, Tags = CardTag.Shadow, MinWave = 5,
                SynergyBonus = inv => new StatBonus
                {
                    FinalCritMultMult = 0.25f * CardDef.CountTag(inv, CardTag.Shadow),
                },
            },
            // LEGENDARY: auto-crit every 5th shot
            new CardDef
            {
                Name = "Deadeye",
                Description = "Every 5th volley is a guaranteed crit",
                Rarity = CardRarity.Legendary,
                Color = new Color(0.7f, 0.1f, 0.9f),
                Cost = 350, Tags = CardTag.Shadow, MinWave = 10,
                Special = SpecialType.GuaranteedCritEveryN,
                SpecialN = 5, SpecialValue = 1f,
            },

            // ═══════════════════════════════════════════════════════════
            // ARROW CARDS — Storm path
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
                Cost = 65, Tags = CardTag.Lightning,
                BaseExtraArrows = 1,
                BaseFireRate = 0.2f,
            },
            new CardDef
            {
                Name = "Fan of Knives",
                Description = "+2 Arrows",
                Rarity = CardRarity.Rare,
                Color = new Color(0.75f, 0.85f, 0.25f),
                Cost = 80, Tags = CardTag.Lightning,
                BaseExtraArrows = 2,
            },
            new CardDef
            {
                Name = "Rain Caller",
                Description = "+1 Arrow per 2 Lightning cards",
                SynergyText = "Scales with Lightning",
                Rarity = CardRarity.Rare,
                Color = new Color(0.9f, 0.95f, 0.35f),
                Cost = 90, Tags = CardTag.Lightning,
                SynergyBonus = inv => new StatBonus
                {
                    ExtraArrows = CardDef.CountTag(inv, CardTag.Lightning) / 2,
                },
            },
            new CardDef
            {
                Name = "Barrage",
                Description = "+3 Arrows",
                Rarity = CardRarity.Epic,
                Color = new Color(0.95f, 0.95f, 0.2f),
                Cost = 140, Tags = CardTag.Lightning, MinWave = 4,
                BaseExtraArrows = 3,
            },
            new CardDef
            {
                Name = "Arrow Storm",
                Description = "+5 Arrows",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 1f, 0.1f),
                Cost = 220, Tags = CardTag.Lightning, MinWave = 7,
                BaseExtraArrows = 5,
            },
            new CardDef
            {
                Name = "Volley Master",
                Description = "+2 Arrows, +0.3 Rate",
                Rarity = CardRarity.Rare,
                Color = new Color(0.85f, 0.9f, 0.2f),
                Cost = 85, Tags = CardTag.Lightning,
                BaseExtraArrows = 2,
                BaseFireRate = 0.3f,
            },

            // ═══════════════════════════════════════════════════════════
            // PIERCE / SPLASH — Utility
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
                Cost = 60, Tags = CardTag.Shadow,
                BasePierce = 2,
                BaseFlatDamage = 4f,
            },
            new CardDef
            {
                Name = "Explosive Tips",
                Description = "+1.0 Splash",
                Rarity = CardRarity.Rare,
                Color = new Color(1f, 0.6f, 0.15f),
                Cost = 65, Tags = CardTag.Fire,
                BaseSplash = 1.0f,
            },
            new CardDef
            {
                Name = "Napalm Arrow",
                Description = "+1.5 Splash, +5 DMG",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.4f, 0.05f),
                Cost = 130, Tags = CardTag.Fire, MinWave = 4,
                BaseSplash = 1.5f,
                BaseFlatDamage = 5f,
            },

            // ═══════════════════════════════════════════════════════════
            // CROSS-PATH HYBRIDS
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "War Bow",
                Description = "+6 DMG, +0.2 Rate, +1 Arrow",
                Rarity = CardRarity.Rare,
                Color = new Color(0.8f, 0.6f, 0.2f),
                Cost = 70, Tags = CardTag.Fire | CardTag.Lightning,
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
                Cost = 75, Tags = CardTag.Shadow | CardTag.Lightning,
                BaseExtraArrows = 2,
                BaseCritChance = 0.08f,
            },
            // KEY SYNERGY: scales with total cards (rewards full deck)
            new CardDef
            {
                Name = "Inferno Engine",
                Description = "x1.1 DMG per total card owned",
                SynergyText = "Scales with total cards",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.5f, 0.2f),
                Cost = 180, Tags = CardTag.Fire | CardTag.Lightning, MinWave = 5,
                SynergyBonus = inv => new StatBonus
                {
                    FinalDamageMult = 0.1f * inv.Count,
                },
            },
            new CardDef
            {
                Name = "Arsenal",
                Description = "+2 DMG & +0.1 Rate per card owned",
                SynergyText = "Scales with total cards",
                Rarity = CardRarity.Epic,
                Color = new Color(0.9f, 0.7f, 0.2f),
                Cost = 200, Tags = CardTag.Fire | CardTag.Lightning | CardTag.Shadow, MinWave = 6,
                SynergyBonus = inv => new StatBonus
                {
                    FlatDamage = 2f * inv.Count,
                    FireRate = 0.1f * inv.Count,
                },
            },
            new CardDef
            {
                Name = "Glass Cannon",
                Description = "+20 DMG, +0.5x Mult",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.3f, 0.1f),
                Cost = 160, Tags = CardTag.Fire, MinWave = 4,
                BaseFlatDamage = 20f,
                BaseDamageMult = 0.5f,
            },
            new CardDef
            {
                Name = "Gatling Bow",
                Description = "+1.0 Rate, +2 Arrows",
                Rarity = CardRarity.Epic,
                Color = new Color(1f, 0.95f, 0.15f),
                Cost = 180, Tags = CardTag.Lightning, MinWave = 5,
                BaseFireRate = 1.0f,
                BaseExtraArrows = 2,
            },
            new CardDef
            {
                Name = "Hail of Arrows",
                Description = "+1 Arrow per 3 cards owned",
                SynergyText = "Scales with total cards",
                Rarity = CardRarity.Epic,
                Color = new Color(0.85f, 0.85f, 0.3f),
                Cost = 150, Tags = CardTag.Lightning, MinWave = 5,
                SynergyBonus = inv => new StatBonus
                {
                    ExtraArrows = inv.Count / 3,
                },
            },

            // ═══════════════════════════════════════════════════════════
            // LEGENDARY SPECIALS
            // ═══════════════════════════════════════════════════════════
            new CardDef
            {
                Name = "Frost Queen",
                Description = "All arrows slow enemies by 40% for 2s",
                Rarity = CardRarity.Legendary,
                Color = new Color(0.3f, 0.7f, 1f),
                Cost = 350, Tags = CardTag.Ice, MinWave = 8,
                Special = SpecialType.FrostShot,
                SpecialN = 0, SpecialValue = 0.4f,
            },
            new CardDef
            {
                Name = "Vampiric Arrows",
                Description = "Heal base 5 HP per kill",
                Rarity = CardRarity.Legendary,
                Color = new Color(0.6f, 0.0f, 0.2f),
                Cost = 300, Tags = CardTag.Shadow | CardTag.Shield, MinWave = 8,
                Special = SpecialType.VampiricShot,
                SpecialN = 0, SpecialValue = 5f,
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
                Cost = 110, Tags = CardTag.Shield, MinWave = 3,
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

    public CardDef[] DrawCards(int count, int currentWave = 0)
    {
        if (_allCards == null || _allCards.Count == 0) return new CardDef[0];

        var drawn = new List<CardDef>();
        var available = new List<CardDef>();

        // Filter by wave requirement
        foreach (var card in _allCards)
        {
            if (card.MinWave <= currentWave)
                available.Add(card);
        }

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
            CardRarity.Epic => 12f,
            CardRarity.Legendary => 4f,
            _ => 60f,
        };

        // Boost arrow count cards so they show up more often
        if (card.BaseExtraArrows > 0)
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
