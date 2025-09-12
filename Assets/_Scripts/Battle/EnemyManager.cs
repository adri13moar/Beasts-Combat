using UnityEngine;
using Project.Moves;
using Project.Beasts;
using Project.Tamers;

namespace Project.Battle
{
    public class EnemyManager : MonoBehaviour
    {
        public static EnemyManager Instance { get; private set; }

        public void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public Move SelectRandomMove(BattlingBeast beast)
        {
            int random = Random.Range(0, beast.FighterBeastData.Moveset.Count);
            Move move = beast.FighterBeastData.Moveset[random];
            return move;
        }

        public Beast SelectRandomBeast()
        {
            if (BattleManager.Instance.enemyTamerFighter.TamerData.BeastTeam == null || BattleManager.Instance.enemyTamerFighter.CountAliveBeasts() == 0)
            {                 
                Debug.LogWarning("All beasts are fainted or the team is empty.");
                return null;
            }

            Beast beast = null;
            int safetyCounter = 0; 

            while (beast == null && safetyCounter < 100)
            {
                Beast candidate = BattleManager.Instance.enemyTamerFighter.TamerData.BeastTeam[Random.Range(0, BattleManager.Instance.enemyTamerFighter.TamerData.BeastTeam.Count)];
                if (candidate.CurrentStatus != Status.StatusType.Fainted)
                {
                    beast = candidate;
                }
                safetyCounter++;
            }

            return beast;
        }

    }
}
