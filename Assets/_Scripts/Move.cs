using System;
using UnityEngine;

public class Move : MonoBehaviour
{
    protected string moveName;
    protected Kingdom moveKingdom;
    protected string moveDescription;
    protected int usesTotal;
    protected int usesCurrent;
    protected string effect;
    protected int accuracy;
    protected MoveType moveType;
    public MoveType Type => moveType;
}
public class StatusMove : Move
{
    private void Awake()
    {
        moveType = MoveType.Status;
    }
}

public class DamageMove : Move
{
    protected int power;
    public virtual int DealDamage(Kingdom moveKingdom, int userAtackStat, Kingdom[] enemyKingdoms, int enemyDefenseStat)
    {
        int damage = Mathf.Max(1, (userAtackStat + power) - enemyDefenseStat);
        damage = (int) Mathf.Max(1, damage * DamageMultiplierResistences(enemyKingdoms));
        return damage;
    }

    public bool IsSuperEfective(Kingdom moveKingdom, Kingdom enemyKingdom)
    {
        bool isSuperEfective = false;
        return isSuperEfective;
    }

    public bool IsResisted(Kingdom moveKingdom, Kingdom enemyKingdom)
    {
        bool IsResisted = false;
        return IsResisted;
    }

    public float DamageMultiplierResistences(Kingdom[] enemyKingdoms)
    {
        float damageModifier = 1;
        bool isResisted = false;
        bool isSuperEfective = false;

        foreach (Kingdom enemyKingdom in enemyKingdoms)
        {
            if (IsResisted(this.moveKingdom, enemyKingdom))
            {
                damageModifier *= 0.5f;
                isResisted = true;
            }
        }

        foreach (Kingdom enemyKingdom in enemyKingdoms)
        {
            if (IsSuperEfective(this.moveKingdom, enemyKingdom))
            {
                damageModifier += 0.5f;
                isSuperEfective = true;
            }
        }

        if (isResisted && isSuperEfective)
        {
            damageModifier = 1;
        }

        return damageModifier;
    }
}

public class PhysicalMove : DamageMove
{
    private void Awake()
    {
        moveType = MoveType.Physical;
    }

    public override int DealDamage(Kingdom moveKingdom, int userPhysicalAttack, Kingdom[] enemyKingdoms, int enemyPhysicalDefense)
    {
        int damage = base.DealDamage(this.moveKingdom, userPhysicalAttack, enemyKingdoms, enemyPhysicalDefense);
        Debug.Log($"Daño físico infligido: {damage}");
        return damage;
    }
}

public class MagicalMove : DamageMove
{
    private void Awake()
    {
        moveType = MoveType.Magical;
    }

    public override int DealDamage(Kingdom moveKingdom, int userMagicalAttack, Kingdom[] enemyKingdoms, int enemyMagicalDefense)
    {
        int damage = base.DealDamage(this.moveKingdom, userMagicalAttack, enemyKingdoms, enemyMagicalDefense);
        Debug.Log($"Daño mñagico infligido: {damage}");
        return damage;
    }
}

public enum MoveType
{
    Physical, Magical, Status
}

