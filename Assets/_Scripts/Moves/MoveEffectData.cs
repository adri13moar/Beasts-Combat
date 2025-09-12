using Project.Kingdoms;
using UnityEngine;

namespace Project.Moves
{

    [CreateAssetMenu(fileName = "NewMoveEffect", menuName = "Moves/MoveEffect Data")]
    public class MoveEffectData : ScriptableObject
    {
        public string effectName;


        public void Initialize( string name)
        {
        effectName = name;
        }
    }
}
