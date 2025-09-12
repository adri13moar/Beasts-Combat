using UnityEngine;
using Project.Battle;

namespace Project.Moves
{
    public abstract class MoveEffect : ScriptableObject
    {  
        [Header("Basic Data")]
        public string description;
        
        public abstract void Apply(BattlingBeast user, BattlingBeast target);
    }
}