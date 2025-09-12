using UnityEngine;
using Project.Kingdoms;
using System.Collections.Generic;

namespace Project.Moves
{

    [CreateAssetMenu(fileName = "NewMove", menuName = "Moves/MoveData")]
    public class MoveData : ScriptableObject
    {
        [Header("Basic data")]
        public string moveName;
        public string description;

        [Header("Combat parameters")]
        public KingdomType kingdom;
        public MoveType type;
        public int usesTotal;
        public int accuracy;

        [Header("Damage")]
        public bool doesDamage;
        public int power;

        [Header("Effect")]
        public bool doesApplyEffect;
        public List<MoveEffect> effects;
    }
}
