using Project.Battle;
using Project.Moves;
using UnityEngine;

namespace Project.Moves
{
    [CreateAssetMenu(fileName = "NewLowerPhysicalAttackEffect", menuName = "Effects/Lower Physical Attack")]
    public class LowerPhysicalAttack : MoveEffect
    {
        public override void Apply(BattlingBeast user, BattlingBeast target)
        {
            Debug.Log(target.FighterBeastData.BeastNickname + "  Physical attack has been reduced.");
        }
    }
}
