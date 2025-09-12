using System.Collections.Generic;
using UnityEngine;
using Project.Kingdoms;
using Project.Battle;

namespace Project.Moves
{
    public class Move
    {
        public MoveData MoveData { get; private set; }
        public int RemainingUses { get; set; }

        public Move(MoveData moveData)
        {
            MoveData = moveData;
            RemainingUses = moveData.usesTotal;
        }
    }
}
