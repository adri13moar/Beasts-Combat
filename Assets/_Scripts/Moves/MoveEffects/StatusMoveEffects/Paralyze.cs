using Project.Moves;
using UnityEngine;
using Project.Battle;

namespace Project.Moves
{
    [CreateAssetMenu(fileName = "NewParalyzeEffect", menuName = "Effects/Paralyze")]
    public class Paralyze : MoveEffect
    {
        public override void Apply(BattlingBeast user, BattlingBeast target)
        {
            target.FighterBeastData.CurrentStatus = Status.StatusType.Paralyzed;
            Debug.Log(target.FighterBeastData.BeastNickname + "  is now " + Status.StatusType.Stunned + ".");
        }
    }
}
