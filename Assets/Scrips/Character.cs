using UnityEngine;

public abstract class Character
{
    private string name;
    private int hp;
    private int maxHp;
    private int damage;
    private int armorClass;

    private bool actionUsed = false;
    private bool bonusActionUsed = false;
    private bool reactionUsed = false;

    private bool isReckless = false;
    private bool isDodging = false;

    public string Name
    {
        get { return name; }
        private set { name = value; }
    }

    public int Hp
    {
        get { return hp; }
        private set { hp = value; }
    }

    public int MaxHp
    {
        get { return maxHp; }
        private set { maxHp = value; }
    }

    public int Damage
    {
        get { return damage; }
        private set { damage = value; }
    }

    public int ArmorClass
    {
        get { return armorClass; }
        private set { armorClass = value; }
    }

    public bool IsAlive
    {
        get { return hp > 0; }
    }

    public bool ActionUsed
    {
        get { return actionUsed; }
    }

    public bool BonusActionUsed
    {
        get { return bonusActionUsed; }
    }

    public bool ReactionUsed
    {
        get { return reactionUsed; }
    }

    public bool IsReckless
    {
        get { return isReckless; }
    }

    public bool IsDodging
    {
        get { return isDodging; }
    }

    protected Character(string name, int maxHp, int damage, int armorClass)
    {
        this.name = name;
        this.maxHp = maxHp;
        this.hp = maxHp;
        this.damage = damage;
        this.armorClass = armorClass;
    }

    public void ResetTurn()
    {
        actionUsed = false;
        bonusActionUsed = false;
        reactionUsed = false;
        isReckless = false;
        isDodging = false;
    }

    public virtual void ResetEncounter()
    {
        ResetTurn();
    }

    public bool TryUseAction()
    {
        if (actionUsed)
        {
            return false;
        }

        actionUsed = true;
        return true;
    }

    public bool TryUseBonusAction()
    {
        if (bonusActionUsed)
        {
            return false;
        }

        bonusActionUsed = true;
        return true;
    }

    public bool TryUseReaction()
    {
        if (reactionUsed)
        {
            return false;
        }

        reactionUsed = true;
        return true;

    }
    protected void ActivateReckless()
    {
        isReckless = true;
    }

    protected void ActivateDodge()
    {
        isDodging = true;
    }


    public void TakeDamage(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        hp -= amount;

        if (hp < 0)
        {
            hp = 0;
        }
    }

    public int Heal(int amount)
    {
        if (amount <= 0 || !IsAlive)
        {
            return 0;
        }

        int hpBefore = hp;
        hp += amount;

        if (hp > maxHp)
        {
            hp = maxHp;
        }

        return hp - hpBefore;
    }

    public void Weaken(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        damage -= amount;

        if (damage < 1)
        {
            damage = 1;
        }
    }

    protected int RollAttack(Character target, bool recklessAttack = false)
    {
        bool hasAdvantage = recklessAttack || target.IsReckless;
        bool hasDisadvantage = target.IsDodging;

        if (hasAdvantage && !hasDisadvantage)
        {
            return Dice.RollWithAdvantage();
        }

        if (hasDisadvantage && !hasAdvantage)
        {
            return Dice.RollWithDisadvantage();
        }

        return Dice.RollD20();
    }

    public virtual string Attack(Character target)
    {
        int roll = RollAttack(target);

        if (roll >= target.ArmorClass)
        {
            target.TakeDamage(Damage);
            return $"{Name} rolled {roll} and hit {target.Name} for {Damage} damage.";
        }

        return $"{Name} rolled {roll} and missed {target.Name}.";
    }

    public abstract string UseSkill(Character target);
}