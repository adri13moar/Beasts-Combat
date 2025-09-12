using UnityEngine;
using Project.Beasts;
using Project.Items;
using System.Collections.Generic;
using System;

namespace Project.Tamers
{
    public class Tamer
    {
        public string TamerName { get; private set; }
        public int TamerId { get; private set; }
        public List<Beast> BeastTeam { get; set; } = new List<Beast>();
        public int MaxBeastTeamMembers { get; private set; }
        public List<Item> ItemPack { get; set; } = new List<Item>();

        public Tamer(string tamerName, int tamerId, List<Beast> beastTeam, List<Item> itemPack = null)
        {
            TamerName = tamerName;
            TamerId = tamerId;
            MaxBeastTeamMembers = 6;
            BeastTeam = beastTeam ?? new List<Beast>();
            ItemPack = itemPack ?? new List<Item>();
        }

        public List<Beast> GenerateRandomTeam(int quantity)
        {
            List<Beast> team = new();
            BeastData randomBeastData;
            for (int i = 0; i < Math.Min(quantity, MaxBeastTeamMembers); i++)
            {
                randomBeastData = MainManager.Instance.BeastDatabase.GetRandomBeast();
                team.Add(new Beast(randomBeastData, 50, Personalities.PersonalityType.PhysicalAttacker, MainManager.Instance.MoveDatabase.GenerateRandomMoveset()));
            }
            return team;
        }

    }
}
