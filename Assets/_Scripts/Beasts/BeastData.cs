using System.Collections.Generic;
using UnityEngine;
using Project.Kingdoms;
using Project.Moves;

namespace Project.Beasts
{
    [CreateAssetMenu(fileName = "NewBeast", menuName = "Beasts/Beast Data")]
    public class BeastData : ScriptableObject
    {
        [Header("Basic Data")]
        public string beastName;
        public GameObject model;
        public List<KingdomType> kingdoms;

        [Header("Base Stats")]
        public int basePysicalAttack;
        public int baseMagicalAttack;
        public int basePhysicalDefense;
        public int baseMagicalDefense;
        public int baseSpeed;
        public int baseHealthPoints;

        [Header("Moveset")]
        public List<Move> learnableMoveset;

        public void Initialize
        (
            string name,
            GameObject model,
            List<KingdomType> kingdomsArray,
            int physicalAtk,
            int magicalAtk,
            int physicalDef,
            int magicalDef,
            int speed,
            int hp,
            List<Move> moves
        )

        {
            beastName = name;
            this.model = model;
            kingdoms = kingdomsArray;
            basePysicalAttack = physicalAtk;
            baseMagicalAttack = magicalAtk;
            basePhysicalDefense = physicalDef;
            baseMagicalDefense = magicalDef;
            baseSpeed = speed;
            baseHealthPoints = hp;
            learnableMoveset = moves ?? new List<Move>();
        }
    }
}
