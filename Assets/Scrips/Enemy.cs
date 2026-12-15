using UnityEngine;

public class Enemy : Character
{
    public Enemy(string name, int maxHp, int damage, int armorClass)
        : base(name, maxHp, damage, armorClass)
    {
    }

    public override string UseSkill(Character target)
    {
        return Attack(target);
    }

    public int RollAgainst(Character target)
    {
        return RollAttack(target);
    }
}