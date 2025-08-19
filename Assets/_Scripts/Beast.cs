using UnityEngine;

public class Beast : MonoBehaviour
{
    protected string beastName;
    protected Kingdom[] kingdoms;
    protected Personality personality;
    protected int beastLevel;
    protected int basePysicalAttack;
    protected int baseMagicalAttack;
    protected int basePhysicalDefense;
    protected int baseMagicalDefense;
    protected int baseSpeed;
    protected int baseHealthPoints;
    protected bool isHoldingItem;
    protected bool isEvolved;
    protected bool canEvolve;

    protected int IncreaseStat(int stat)
    {
        return  (int) (stat * 1.2);
    }   
}

public enum Kingdom
{
    Plant, Fire, Water, Electrical, Earth, Air, Steel, Wind, Light, Dark, Ice, Fairy, Dragon
}

public enum Personality
{
    PhysicalAttacker, MagicalAttacker, PhysicalDefender, MagicalDefender, Speeder, Healthier
}
