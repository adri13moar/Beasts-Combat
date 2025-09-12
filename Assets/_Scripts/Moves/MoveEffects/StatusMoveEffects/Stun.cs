using Project.Moves;
using UnityEngine;
using Project.Battle;

namespace Project.Moves
{
    [CreateAssetMenu(fileName = "NewStunEffect", menuName = "Effects/Stun")]
    public class Stun : MoveEffect
    {
        public override void Apply(BattlingBeast user, BattlingBeast target)
        {
            target.FighterBeastData.CurrentStatus = Status.StatusType.Stunned;
            Debug.Log(target.FighterBeastData.BeastNickname + " is now " + Status.StatusType.Stunned + ".");
        }
    }
}
