using UnityEngine;
using Project.Moves;
using Project.Beasts;
using Project.Tamers;

namespace Project.Battle
{

    public class PlayerManager : MonoBehaviour
    {
        public static PlayerManager Instance { get; private set; }

        public void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public Beast SelectBeast()
        {
            Beast beast = null;
            return beast;
        }
    }
}
