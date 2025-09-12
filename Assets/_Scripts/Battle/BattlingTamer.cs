using Project.Tamers;
using Project.Beasts;
using Unity.VisualScripting;
using UnityEngine;

namespace Project.Battle
{
    public class BattlingTamer : MonoBehaviour
    {
        public BattlingTamer Instance { get; private set; }
        public Tamer TamerData { get; private set; }
        public Beast ActiveBeast { get; set; }
        public int AliveBeastsAtTeam { get; set; }
        public GameObject model;

        public void Initialize(Tamer data, Beast beast)
        {
            Instance = this;
            TamerData = data;

            if (beast == null)
            {
                Debug.LogError("BattlingTamer.Initialize: ActiveBeast is null");
            }

            ActiveBeast = beast;
            AliveBeastsAtTeam = CountAliveBeasts();

            if (model != null)
            {
                model = Instantiate(
                    model,
                    transform.position,
                    transform.rotation,
                    transform
                );
            }

            else
            {
                Debug.LogWarning($"{TamerData.TamerName} has no model in TamerData.");
                model = Instantiate(
                    BattleManager.Instance.tamerModelPlaceholder,
                    transform.position,
                    transform.rotation,
                    transform
                );
            }
        }

        public int CountAliveBeasts()
        {
            int aliveBeasts = 0;

            foreach (Beast beast in TamerData.BeastTeam)
            {
                if (beast.CurrentStatus != Status.StatusType.Fainted)
                {
                    aliveBeasts++;
                }
            }
            return aliveBeasts;
        }

        public void GetNewActiveBeast()
        {
            
        }
        
    }
}

