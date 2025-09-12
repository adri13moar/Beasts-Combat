using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Beasts
{
    [CreateAssetMenu(fileName = "NewBeastDatabase", menuName = "Beasts/Beast Database")]
    public class BeastDatabase : ScriptableObject
    {
        public static BeastDatabase Instance { get; private set; }

        [SerializeField] private List<BeastData> beastList;
        public List<BeastData> Beasts => beastList;

        private void OnEnable()
        {
            if (Instance == null)
            {
                Instance = this;
                Instance = this;
                if (beastList.Count == 0)
                {
                    Debug.LogError("Beast Database is Empty.");
                    return;
                }
            }
        }

        public BeastData GetBeast(string beastName)
        {
            BeastData beast = beastList.Find(beast => beast.beastName == beastName);
            if (beast == null)
            {
                Debug.LogWarning("Beast with name " + beastName + " not found.");
            }
            return beast;
        }

        public BeastData GetRandomBeast()
        {
            if (beastList.Count == 0)
            {
                Debug.LogWarning("BeastDatabase is Empty.");
                return null;
            }
            return beastList[UnityEngine.Random.Range(0, beastList.Count)];
        }

        public List<Beast> GenerateRandomTeam(int quantity)
        {
            List<Beast> team = new();
            BeastData randomBeastData;
            for (int i = 0; i < Math.Min(quantity, 6); i++)
            {
                randomBeastData = GetRandomBeast();
                team.Add(new Beast(randomBeastData, 50, Personalities.PersonalityType.PhysicalAttacker, MainManager.Instance.MoveDatabase.GenerateRandomMoveset()));
            }
            return team;
        }
    }
}
