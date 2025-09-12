using System.Collections.Generic;
using UnityEngine;

namespace Project.Moves
{
    [CreateAssetMenu(fileName = "NewMoveEffectDatabase", menuName = "Moves/MoveEffect Database")]
    public class MoveEffectDatabase : ScriptableObject
    {
        public static MoveEffectDatabase Instance { get; private set; }

        [SerializeField] private List<MoveEffectData> moveEffectList;
        public List<MoveEffectData> MoveEffects => moveEffectList;

        private void OnEnable()
        {
            if (Instance == null)
            {
                Instance = this;
                if (moveEffectList.Count == 0)
                {
                    Debug.LogWarning("MoveEffect Database is Empty.");
                    return;
                }
            }
        }

        public MoveEffectData GetMoveEffect(string effectName)
        {
            MoveEffectData moveEffect = moveEffectList.Find(moveEffect => moveEffect.effectName == effectName);
            if (moveEffect == null)
            {
                Debug.LogWarning("MoveEffect with name " + effectName + " not found.");
            }
            return moveEffect;
        }

        public MoveEffectData GetRandomMoveEffect()
        {
            if (moveEffectList.Count == 0)
            {
                Debug.LogWarning("MoveEffectDatabase is Empty.");
                return null;
            }
            return moveEffectList[Random.Range(0, moveEffectList.Count)];
        }
    }
}
