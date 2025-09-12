using System;
using System.Collections.Generic;
using Project.Items;
using Project.Moves;
using Project.Personalities;
using Project.Status;

namespace Project.Beasts
{
    public class Beast
    {
        public BeastData BaseData { get; }
        public string BeastNickname { get; set; }
        public int BeastLevel { get; set; }
        public PersonalityType Personality { get; set; }
        public int PhysicalAttack;
        public int MagicalAttack;
        public int PhysicalDefense;
        public int MagicalDefense;
        public int Speed;
        public int MaxHealthPoints;
        public List<Move> Moveset { get; set; } = new List<Move>();
        public Item EquipedItem { get; set; }
        public StatusType CurrentStatus { get; set; }
        public int CurrentHealthPoints { get; set; }
        readonly public int MaxLearnedMoves = 4;

        public Beast(BeastData baseData, int beastLevel, PersonalityType personality, List<Move> moveset)
        {
            BaseData = baseData;
            BeastNickname = baseData.beastName;
            BeastLevel = beastLevel;
            Personality = personality;
            PhysicalAttack = StatCalculator(baseData.basePysicalAttack);
            MagicalAttack = StatCalculator(baseData.baseMagicalAttack);
            PhysicalDefense = StatCalculator(baseData.basePhysicalDefense);
            MagicalDefense = StatCalculator(baseData.baseMagicalDefense);
            Speed = StatCalculator(baseData.baseSpeed);
            MaxHealthPoints = MaxHealthPointsCalculator(baseData.baseHealthPoints);
            Moveset = moveset ?? new List<Move>();
            EquipedItem = null;
            CurrentStatus = StatusType.Normal;
            CurrentHealthPoints = MaxHealthPoints;
        }

        private int StatCalculator(float stat)
        {
            float statFloat = 2 * stat * (BeastLevel / 100f) + 5;
            return (int)Math.Round(statFloat, 0);
        }

        private int MaxHealthPointsCalculator(float stat)
        {
            float statFloat = 2 * stat * (BeastLevel / 100f) + 10 + BeastLevel;
            return (int)Math.Round(statFloat, 0);
        }
    }
}
