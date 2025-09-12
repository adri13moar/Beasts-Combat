using System.Collections.Generic;
using System.Linq;
using Project.Moves;
using Project.Personalities;
using UnityEngine;

namespace Project.Beasts
{
    public class WildBeast : Beast
    {
        public WildBeast
        (
            int beastLevel,
            BeastData data,
            PersonalityType personality,
            List<Move> moveset
        )
        : base(data, beastLevel, personality, moveset)

        {

        }

        public static WildBeast GenerateRandom(BeastData[] beastDatabase)
        {
            int beastLevel = 50;
            var beastData = beastDatabase[Random.Range(0, beastDatabase.Length)];

            var personalityList = System.Enum.GetValues(typeof(PersonalityType));
            var personality = (PersonalityType)personalityList.GetValue(Random.Range(0, personalityList.Length));

            var moveset = new List<Move>();
            var shuffled = new List<Move>(beastData.learnableMoveset);
            shuffled = shuffled.OrderBy(x => Random.value).ToList();
            moveset.AddRange(shuffled.Take(4));

            return new WildBeast(beastLevel, beastData, personality, moveset);
        }
    }
}
