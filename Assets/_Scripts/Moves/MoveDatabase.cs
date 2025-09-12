using System.Collections.Generic;
using UnityEngine;

namespace Project.Moves
{
    [CreateAssetMenu(fileName = "NewMoveDatabase", menuName = "Moves/Move Database")]
    public class MoveDatabase : ScriptableObject
    {
        public static MoveDatabase Instance { get; private set; }

        [SerializeField] private List<MoveData> moveList;
        public List<MoveData> Moves => moveList;

        private void OnEnable()
        {
            if (Instance == null)
            {
                Instance = this;
                Instance = this;
                if (moveList.Count == 0)
                {
                    Debug.LogError("Move Database is Empty.");
                    return;
                }
            }
        }

        public MoveData GetMove(string moveName)
        {
            MoveData move = moveList.Find(m => m.name == moveName);
            if (move == null)
            {
                Debug.LogWarning("Move with name " + moveName + " not found.");
            }
            return move;
        }

        public MoveData GetRandomMove()
        {
            if (moveList.Count == 0)
            {
                Debug.LogWarning("MoveDatabase is Empty.");
                return null;
            }
            return moveList[Random.Range(0, moveList.Count)];
        }

        public List<Move> GenerateRandomMoveset()
        {
            List<MoveData> allMoves = new List<MoveData>(MainManager.Instance.MoveDatabase.moveList);

            for (int i = 0; i < allMoves.Count; i++)
            {
                int randomIndex = Random.Range(i, allMoves.Count);
                (allMoves[i], allMoves[randomIndex]) = (allMoves[randomIndex], allMoves[i]);
            }

            List<Move> moveset = new List<Move>();
            
            for (int i = 0; i < Mathf.Min(4, allMoves.Count); i++)
            {
                moveset.Add(new Move(allMoves[i]));
            }

            return moveset;
        }
    }
}
