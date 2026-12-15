using UnityEngine;
public class MagicCaster : Character
{
    private int FireballDamage = 10;

    private int spellSlots = 6;
    private int maxSpellSlots = 6;
    private int HealingAmount = 5;

    private int ShieldBonus = 5;

    public int SpellSlots
    {
        get { return spellSlots; }
    }

    public int MaxSpellSlots
    {
        get { return maxSpellSlots; }
    }

    public MagicCaster() : base("MagicCaster", 18, 6, 12)
    {
    }

    private bool TryUseSpellSlot()
    {
        if (spellSlots <= 0)
        {
            return false;
        }

        spellSlots--;
        return true;
    }

    public override void ResetEncounter()
    {
        base.ResetEncounter();
        spellSlots = maxSpellSlots;
    }

    public override string Attack(Character target)
    {
        if (!IsAlive)
        {
            return $"{Name} cannot attack while defeated!";
        }

        if (target == null || !target.IsAlive)
        {
            return "Invalid target!";
        }

        if (!TryUseAction())
        {
            return $"{Name} has already used their action!";
        }

        int roll = RollAttack(target);

        if (roll >= target.ArmorClass)
        {
            target.TakeDamage(Damage);
            return $"Fire Bolt hit {target.Name} for {Damage}.";
        }

        return $"Fire Bolt missed {target.Name}.";
    }

    public override string UseSkill(Character target)
    {
        if (!IsAlive)
        {
            return $"{Name} cannot cast Weaken while defeated!";
        }

        if (target == null || !target.IsAlive)
        {
            return "Invalid target!";
        }

        if (target.Damage <= 1)
        {
            return $"{target.Name}'s damage is already at minimum (1)!";
        }

        if (spellSlots <= 0)
        {
            return $"{Name} has no spell slots remaining!";
        }

        if (!TryUseBonusAction())
        {
            return $"{Name} has already used their bonus action!";
        }

        TryUseSpellSlot();

        int damageBefore = target.Damage;
        target.Weaken(2);
        int reduction = damageBefore - target.Damage;

        return $"{Name} weakened {target.Name} (-{reduction} damage).";
    }

    public string Fireball(Character target)
    {
        if (!IsAlive)
        {
            return $"{Name} cannot cast Fireball while defeated!";
        }

        if (target == null || !target.IsAlive)
        {
            return "Invalid target!";
        }

        if (spellSlots <= 0)
        {
            return $"{Name} has no spell slots remaining!";
        }

        if (!TryUseAction())
        {
            return $"{Name} has already used their action!";
        }

        TryUseSpellSlot();

        int roll = RollAttack(target);

        if (roll >= target.ArmorClass)
        {
            target.TakeDamage(FireballDamage);
            return $"Fireball hit {target.Name} for {FireballDamage}.";
        }

        int halfDamage = FireballDamage / 2;
        target.TakeDamage(halfDamage);
        return $"{target.Name} dodged Fireball and took {halfDamage}.";
    }

    public string HealingWord()
    {
        if (!IsAlive)
        {
            return $"{Name} cannot cast Healing Word while defeated!";
        }

        if (Hp >= MaxHp)
        {
            return $"{Name} is already at full HP!";
        }

        if (spellSlots <= 0)
        {
            return $"{Name} has no spell slots remaining!";
        }

        if (!TryUseBonusAction())
        {
            return $"{Name} has already used their bonus action!";
        }

        TryUseSpellSlot();

        int healedAmount = Heal(HealingAmount);

        return $"{Name} healed {healedAmount} HP.";
    }

    public string SwiftDodge()
    {
        if (!IsAlive)
        {
            return $"{Name} cannot cast Swift Dodge while defeated!";
        }

        if (IsDodging)
        {
            return $"{Name} is already dodging!";
        }

        if (spellSlots <= 0)
        {
            return $"{Name} has no spell slots remaining!";
        }

        if (!TryUseBonusAction())
        {
            return $"{Name} has already used their bonus action!";
        }

        TryUseSpellSlot();
        ActivateDodge();

        return $"{Name} cast Swift Dodge.";
    }

    public bool CanUseShield(int incomingRoll)
    {
        if (!IsAlive)
        {
            return false;
        }

        if (spellSlots <= 0)
        {
            return false;
        }

        if (ReactionUsed)
        {
            return false;
        }

        return incomingRoll >= ArmorClass && incomingRoll < ArmorClass + ShieldBonus;
    }

    public bool TryCastShield(int incomingRoll)
    {
        if (!CanUseShield(incomingRoll))
        {
            return false;
        }

        if (!TryUseReaction())
        {
            return false;
        }

        if (!TryUseSpellSlot())
        {
            return false;
        }

        return true;
    }
}