using UnityEngine;
using Project.Moves;
using Project.Beasts;

namespace Project.Battle
{
    public class BattlingBeast : MonoBehaviour
    {
        public BattlingBeast Instance { get; private set; }
        public Beast FighterBeastData { get; private set; }
        public BattlingBeast TargetBeast { get; set; }
        public Move PreparedMove { get; set; }
        public int CurrentPhysicalAttack { get; set; }
        public int CurrentMagicalAttack { get; set; }
        public int CurrentPhysicalDefense { get; set; }
        public int CurrentMagicalDefense { get; set; }
        public int CurrentSpeed { get; set; }
        public int CurrentEvasion { get; set; }
        public int CurrentPrecision { get; set; }
        public GameObject model;

        public void Initialize(Beast data)
        {
            Instance = this;
            FighterBeastData = data;

            CurrentPhysicalAttack = data.PhysicalAttack;
            CurrentMagicalAttack = data.MagicalAttack;
            CurrentPhysicalDefense = data.PhysicalDefense;
            CurrentMagicalDefense = data.MagicalDefense;
            CurrentSpeed = data.Speed;
            CurrentEvasion = 100;
            CurrentPrecision = 100;

            if (data.BaseData.model != null)
            {
                model = Instantiate(
                    data.BaseData.model,
                    transform.position,
                    transform.rotation,
                    transform
                );
            }

            else
            {
                Debug.LogWarning($"{data.BaseData.beastName} has no model in BeastData.");
                model = Instantiate(
                    BattleManager.Instance.beastModelPlaceholder,
                    transform.position,
                    transform.rotation,
                    transform
                );
            }
        }

        public bool CheckIfFainted()
        {
            if (FighterBeastData.CurrentHealthPoints <= 0)
            {
                Debug.Log(FighterBeastData.BeastNickname + " fainted.");
                FighterBeastData.CurrentStatus = Status.StatusType.Fainted;
                FighterBeastData.CurrentHealthPoints = 0;
                return true;
            }
            
            return false;
        }

        public void UseMove(Move move)
        {
            Debug.Log(FighterBeastData.BeastNickname + " used " + move.MoveData.moveName + ".");

            if (move.MoveData.doesDamage)
            {
                BattleManager.Instance.Combat(this, move, TargetBeast);
            }

            if (move.MoveData.doesApplyEffect)
            {
                if (move.MoveData.effects == null)
                {
                    Debug.LogError(move.MoveData.moveName + " effects is null");
                    return;
                }

                foreach (MoveEffect effect in move.MoveData.effects)
                {
                    effect.Apply(this, TargetBeast);
                }
            }

        }
    }
}
