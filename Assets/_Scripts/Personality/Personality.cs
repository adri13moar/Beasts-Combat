using UnityEngine;
namespace Project.Personalities
{
    public class Personality : MonoBehaviour
    {
        public PersonalityType personalityType;
        public string increasedStat;
        
        public int IncreaseStat(int stat)
        {
            return (int)(stat * 1.2);
        }
    }
}

