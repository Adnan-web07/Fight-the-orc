using UnityEngine;

public class Barbarian : Character
{
    private bool raging = false;
    private int rageUses = 3;
    private int maxRageUses = 3;

    public bool IsRaging
    {
        get { return raging; }
    }

    public int RageUses
    {
        get { return rageUses; }
    }

    public int MaxRageUses
    {
        get { return maxRageUses; }
    }

    public Barbarian() : base("Barbarian", 30, 7, 12)
    {
    }

    public override void ResetEncounter()
    {
        base.ResetEncounter();
        rageUses = maxRageUses;
        raging = false;
    }

    public override string UseSkill(Character target)
    {
        if (!IsAlive)
        {
            return $"{Name} cannot use Rage while defeated!";
        }

        if (raging)
        {
            return $"{Name} is already raging!";
        }

        if (rageUses <= 0)
        {
            return $"{Name} has no Rage uses remaining!";
        }

        if (!TryUseBonusAction())
        {
            return "Bonus action already used!";
        }

        raging = true;
        rageUses--;

        return $"{Name} entered Rage!";
    }

    private string PerformAttack(Character target, bool reckless)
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

        if (reckless)
        {
            ActivateReckless();
        }

        bool wasRaging = raging;
        int finalDamage = raging ? Damage * 2 : Damage;
        int roll = RollAttack(target, reckless);

        raging = false;

        string attackType = "Attack";
        if (wasRaging && reckless)
        {
            attackType = "Raging Reckless Attack";
        }
        else if (wasRaging)
        {
            attackType = "Rage Attack";
        }
        else if (reckless)
        {
            attackType = "Reckless Attack";
        }

        if (roll >= target.ArmorClass)
        {
            target.TakeDamage(finalDamage);
            return $"{Name}'s {attackType} hit {target.Name} for {finalDamage}.";
        }

        return $"{Name}'s {attackType} missed {target.Name}.";
    }

    public override string Attack(Character target)
    {
        return PerformAttack(target, false);
    }

    public string RecklessAttack(Character target)
    {
        return PerformAttack(target, true);
    }

    public string Retaliate(Character attacker)
    {
        if (!IsAlive)
        {
            return $"{Name} cannot retaliate while defeated!";
        }

        if (attacker == null || !attacker.IsAlive)
        {
            return "Invalid target!";
        }

        if (!TryUseReaction())
        {
            return $"{Name} has already used their reaction!";
        }

        string attackResult = base.Attack(attacker);
        return $"Retaliate! {attackResult}";
    }
}