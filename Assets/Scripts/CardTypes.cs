using System;
using System.Collections.Generic;
using UnityEngine;

public enum CardRarity { Common, Rare, Epic, Legendary }

[Flags]
public enum CardTag
{
    None      = 0,
    Fire      = 1 << 0,
    Ice       = 1 << 1,
    Lightning = 1 << 2,
    Shadow    = 1 << 3,
    Shield    = 1 << 4,
}

public enum SpecialType
{
    None,
    LightningEveryN,
    GuaranteedCritEveryN,
    FrostShot,
    VampiricShot,
    ExplosiveEveryN,
}

public struct StatBonus
{
    // Additive stats
    public float FlatDamage;
    public float DamageMult;
    public float FireRate;
    public int ExtraArrows;
    public float CritChance;
    public float CritMult;
    public int Pierce;
    public float Splash;
    public float MaxHealth;

    // Multiplicative finals (applied as 1 + value after all additive)
    public float FinalDamageMult;
    public float FinalFireRateMult;
    public float FinalCritMultMult;

    public static StatBonus operator +(StatBonus a, StatBonus b) => new StatBonus
    {
        FlatDamage = a.FlatDamage + b.FlatDamage,
        DamageMult = a.DamageMult + b.DamageMult,
        FireRate = a.FireRate + b.FireRate,
        ExtraArrows = a.ExtraArrows + b.ExtraArrows,
        CritChance = a.CritChance + b.CritChance,
        CritMult = a.CritMult + b.CritMult,
        Pierce = a.Pierce + b.Pierce,
        Splash = a.Splash + b.Splash,
        MaxHealth = a.MaxHealth + b.MaxHealth,
        FinalDamageMult = a.FinalDamageMult + b.FinalDamageMult,
        FinalFireRateMult = a.FinalFireRateMult + b.FinalFireRateMult,
        FinalCritMultMult = a.FinalCritMultMult + b.FinalCritMultMult,
    };
}

public class CardDef
{
    public string Name;
    public string Description;
    public string SynergyText;
    public CardRarity Rarity;
    public Color Color;
    public int Cost;
    public CardTag Tags;
    public bool IsConsumable;
    public int Level = 1;
    public const int MaxLevel = 5;
    public int MinWave;

    // Base flat stats (always applied)
    public float BaseFlatDamage;
    public float BaseDamageMult;
    public float BaseFireRate;
    public int BaseExtraArrows;
    public float BaseCritChance;
    public float BaseCritMult;
    public int BasePierce;
    public float BaseSplash;
    public float BaseMaxHealth;
    public float HealAmount;

    // Special ability
    public SpecialType Special;
    public int SpecialN;
    public float SpecialValue;

    // Synergy: extra stats computed from inventory
    public Func<List<CardDef>, StatBonus> SynergyBonus;

    public int SellValue => Mathf.Max(1, Mathf.RoundToInt(Cost * 0.5f * Level));
    public int UpgradeCost(int currentLevel) => Cost * (currentLevel + 1);

    public bool HasTag(CardTag tag) => (Tags & tag) != 0;

    public StatBonus GetTotalBonus(List<CardDef> inventory)
    {
        float mult = Level;
        var bonus = new StatBonus
        {
            FlatDamage = BaseFlatDamage * mult,
            DamageMult = BaseDamageMult * mult,
            FireRate = BaseFireRate * mult,
            ExtraArrows = Mathf.RoundToInt(BaseExtraArrows * mult),
            CritChance = BaseCritChance * mult,
            CritMult = BaseCritMult * mult,
            Pierce = Mathf.RoundToInt(BasePierce * mult),
            Splash = BaseSplash * mult,
            MaxHealth = BaseMaxHealth * mult,
        };

        if (SynergyBonus != null)
        {
            var syn = SynergyBonus(inventory);
            // Synergy bonuses also scale with level
            syn.FinalDamageMult *= mult;
            syn.FinalFireRateMult *= mult;
            syn.FinalCritMultMult *= mult;
            syn.FlatDamage *= mult;
            syn.FireRate *= mult;
            syn.CritChance *= mult;
            bonus = bonus + syn;
        }

        return bonus;
    }

    public bool CanUpgrade() => !IsConsumable && Level < MaxLevel;

    public string GetBonusText(List<CardDef> inventory)
    {
        var b = GetTotalBonus(inventory);
        var parts = new List<string>();
        if (b.FlatDamage > 0.01f) parts.Add($"+{b.FlatDamage:0.#} DMG");
        if (b.DamageMult > 0.01f) parts.Add($"+{b.DamageMult:0.#}x MULT");
        if (b.FireRate > 0.01f) parts.Add($"+{b.FireRate:0.#} RATE");
        if (b.ExtraArrows > 0) parts.Add($"+{b.ExtraArrows} ARROW");
        if (b.CritChance > 0.001f) parts.Add($"+{b.CritChance * 100:0}% CRIT");
        if (b.CritMult > 0.01f) parts.Add($"+{b.CritMult:0.#}x CRIT");
        if (b.Pierce > 0) parts.Add($"+{b.Pierce} PIERCE");
        if (b.Splash > 0.01f) parts.Add($"+{b.Splash:0.#} SPLASH");
        if (b.MaxHealth > 0.01f) parts.Add($"+{b.MaxHealth:0} HP");
        if (b.FinalDamageMult > 0.001f) parts.Add($"x{1f + b.FinalDamageMult:0.##} DMG");
        if (b.FinalFireRateMult > 0.001f) parts.Add($"x{1f + b.FinalFireRateMult:0.##} RATE");
        if (b.FinalCritMultMult > 0.001f) parts.Add($"x{1f + b.FinalCritMultMult:0.##} CRIT");
        if (Special != SpecialType.None) parts.Add(GetSpecialText());
        return parts.Count > 0 ? string.Join(", ", parts) : "";
    }

    private string GetSpecialText()
    {
        return Special switch
        {
            SpecialType.LightningEveryN => $"Lightning/{SpecialN}",
            SpecialType.GuaranteedCritEveryN => $"AutoCrit/{SpecialN}",
            SpecialType.FrostShot => "FROST",
            SpecialType.VampiricShot => $"Lifesteal {SpecialValue}",
            SpecialType.ExplosiveEveryN => $"Explode/{SpecialN}",
            _ => "",
        };
    }

    public static int CountTag(List<CardDef> inv, CardTag tag)
    {
        int count = 0;
        foreach (var c in inv)
            if (c.HasTag(tag)) count++;
        return count;
    }

    public static int CountUniqueTags(List<CardDef> inv)
    {
        CardTag seen = CardTag.None;
        foreach (var c in inv)
            seen |= c.Tags;

        int count = 0;
        if ((seen & CardTag.Fire) != 0) count++;
        if ((seen & CardTag.Ice) != 0) count++;
        if ((seen & CardTag.Lightning) != 0) count++;
        if ((seen & CardTag.Shadow) != 0) count++;
        if ((seen & CardTag.Shield) != 0) count++;
        return count;
    }

    public string GetTagString()
    {
        var parts = new List<string>();
        if (HasTag(CardTag.Fire)) parts.Add("Fire");
        if (HasTag(CardTag.Ice)) parts.Add("Ice");
        if (HasTag(CardTag.Lightning)) parts.Add("Lightning");
        if (HasTag(CardTag.Shadow)) parts.Add("Shadow");
        if (HasTag(CardTag.Shield)) parts.Add("Shield");
        return parts.Count > 0 ? string.Join(" ", parts) : "";
    }
}
