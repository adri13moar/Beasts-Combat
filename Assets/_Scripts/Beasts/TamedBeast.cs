using System.Collections.Generic;
using System.Linq;
using Project.Moves;
using Project.Personalities;
using UnityEngine;

namespace Project.Beasts
{

    public class TamedBeast : Beast
    {
        public TamedBeast
        (
            int beastLevel,
            BeastData data,
            PersonalityType personality,
            List<Move> moveset
        )
        : base(data, beastLevel, personality, moveset)

        { 
            
        }
    }
}
