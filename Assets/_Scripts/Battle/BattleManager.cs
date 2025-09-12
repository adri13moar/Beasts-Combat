using UnityEngine;
using Project.Beasts;
using Project.Personalities;
using System.Collections.Generic;
using Project.Moves;
using Project.Kingdoms;
using System.Collections;
using Project.Tamers;
using System;
using Unity.VisualScripting;
using System.Linq;

namespace Project.Battle
{
    public class BattleManager : MonoBehaviour
    {
        public static BattleManager Instance { get; private set; }
        private GameObject playerTamerFighterGameObject;
        private GameObject enemyTamerFighterGameObject;
        private GameObject playerBeastFighterGameObject;
        private GameObject enemyBeastFighterGameObject;
        public BattlingTamer playerTamerFighter;
        public BattlingTamer enemyTamerFighter;
        public BattlingBeast playerBeastFighter;
        public BattlingBeast enemyBeastFighter;
        public Tamer playerTamer;
        public Tamer enemyTamer;
        public Beast playerBeast;
        public Beast enemyBeast;
        public BattleState battleState;
        public GameObject uiBattleManagerGameObject;
        public UIBattleManager uiBattleManager;
        public BattlingBeast[] beastOrder;
        private bool aBeastFaintedThisTurn;

        [Header("Spawn Points")]
        public Transform playerBeastSpawnPosition;
        public Transform enemyBeastSpawnPosition;
        public Transform playerTamerSpawnPosition;
        public Transform enemyTamerSpawnPosition;

        [Header("Placeholders")]
        public GameObject beastModelPlaceholder;
        public GameObject tamerModelPlaceholder;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            EstablishBattleState(BattleState.StartingBattle);
        }

        void Start()
        {
            if (!SecurityCheck())
            {
                return;
            }
            SetupBattle();
        }

        void SetupBattle()
        {
            GenerateRandomTamers();

            if (battleState == BattleState.StartingBattle)
            {
                DeployTamers();
                DeployStartingBeasts();
                EstablishOrder();
                EstablishBattleState(BattleState.ChoosingAction);
                ChoosingAction();
            }
        }

        void GenerateRandomTamers()
        {
            playerTamer = GenerateRandomTamer("Player");
            enemyTamer = GenerateRandomTamer("Rival");
        }


        public void ChoosingAction()
        {
            aBeastFaintedThisTurn = false;
            UIBattleManager.Instance.moveButtonsPanel.SetActive(true);
        }

        private void PlayerChoosingBeast()
        {
            
        }

        private void EnemyChoosingBeast()
        {
            
        }

        public void ActionChoosed()
        {
            enemyBeastFighter.PreparedMove = EnemyManager.Instance.SelectRandomMove(enemyBeastFighter);
            EstablishOrder();
            DevelopingActions();
        }
        
        private void DevelopingActions()
        {
            foreach (BattlingBeast beast in beastOrder)
            {
                switch (beast == playerBeastFighter)
                {
                    case true:
                        EstablishBattleState(BattleState.DevelopingPlayerAction);
                        break;
                    case false:
                        EstablishBattleState(BattleState.DevelopingEnemyAction);
                        break;
                }
                beast.UseMove(beast.PreparedMove);

                if (beast.TargetBeast.CheckIfFainted())
                {
                    aBeastFaintedThisTurn = true;
                    switch (beast.TargetBeast == enemyBeastFighter)
                    {
                        case true:
                            Destroy(enemyBeastFighterGameObject);
                            break;

                        case false:
                            Destroy(playerBeastFighterGameObject);
                            break;
                    }                   
                }

                if (!aBeastFaintedThisTurn && beast == beastOrder.Last())
                {
                    EstablishBattleState(BattleState.ChoosingAction);
                    ChoosingAction();
                    return;
                }

                if (aBeastFaintedThisTurn)
                {
                    aBeastFaintedThisTurn = true;

                    if (playerTamerFighter.CountAliveBeasts() <= 0 || enemyTamerFighter.CountAliveBeasts() <= 0)
                    {
                        EndingBattle();
                        return;
                    }

                    else
                    {
                        switch (beast.TargetBeast == enemyBeastFighter)
                        {
                            case true:                                
                                EstablishBattleState(BattleState.EnemyChoosingBeast);
                                EnemyChoosingBeast();
                                EstablishBattleState(BattleState.DevelopingEnemyAction);
                                DeployEnemyBeast();
                                EstablishOrder();
                                EstablishTargets();
                                EstablishBattleState(BattleState.ChoosingAction);
                                ChoosingAction();
                                break;

                            case false:                                
                                EstablishBattleState(BattleState.PlayerChoosingBeast);
                                PlayerChoosingBeast();
                                break;
                        }
                        return;
                    }
                }
            }
        }
        
        private void EndingBattle()
        {
            UIBattleManager.Instance.moveButtonsPanel.SetActive(false);
            UIBattleManager.Instance.beastButtonsPanel.SetActive(false);

            if (playerTamerFighter.CountAliveBeasts() <= 0)
            {
                battleState = BattleState.PlayerLoses;
                Debug.Log("Player Loses...");
            }

            if (enemyTamerFighter.CountAliveBeasts() <= 0)
            {
                battleState = BattleState.PlayerWins;
                Debug.Log("Player Wins!");
            }
        }

        private bool SecurityCheck()
        {
            if (MainManager.Instance == null)
            {
                Debug.LogError("MainManager not working.");
                return false;
            }

            if (MainManager.Instance.BeastDatabase == null)
            {
                Debug.LogError("BeastDatabase not working.");
                return false;
            }


            if (UIBattleManager.Instance == null)
            {
                Debug.LogError("UIBattleManager not working.");
                return false;
            }

            return true;
        }

        Tamer GenerateRandomTamer(string tamerName)
        {
            Tamer tamer = new(tamerName, UnityEngine.Random.Range(0, 9999), null);
            tamer.BeastTeam = tamer.GenerateRandomTeam(3);
            return tamer;
        }

        public void SummonTamer(BattlingTamer battlingTamer, Tamer tamer)
        {
            if (battlingTamer == null || tamer == null)
            {
                Debug.LogError("SummonTamer: Missing references (battlingTamer or tamer).");
                return;
            }

            if (tamer.BeastTeam == null || tamer.BeastTeam.Count == 0)
            {
                Debug.LogError("SummonTamer: Tamer's Team is empty.");
                return;
            }

            battlingTamer.Initialize(tamer, tamer.BeastTeam[0]);
        }


        public void DeployTamers()
        {
            playerTamerFighterGameObject = new GameObject("PlayerTamer");
            playerTamerFighterGameObject.transform.position = playerTamerSpawnPosition.position;
            playerTamerFighter = playerTamerFighterGameObject.AddComponent<BattlingTamer>();

            enemyTamerFighterGameObject = new GameObject("EnemyTamer");
            enemyTamerFighterGameObject.transform.position = enemyTamerSpawnPosition.position;
            enemyTamerFighter = enemyTamerFighterGameObject.AddComponent<BattlingTamer>();

            SummonTamer(playerTamerFighter, playerTamer);
            SummonTamer(enemyTamerFighter, enemyTamer);

            FaceHorizontally(playerTamerFighter.transform, enemyTamerFighter.transform.position);
            FaceHorizontally(enemyTamerFighter.transform, playerTamerFighter.transform.position);
        }

        public void DeployStartingBeasts()
        {
            DeployPlayerBeast();
            DeployEnemyBeast();
            EstablishTargets();
        }

        public void DeployEnemyBeast()
        {
            enemyBeastFighterGameObject = new GameObject("EnemyBeastFighter");
            enemyBeastFighterGameObject.transform.position = enemyBeastSpawnPosition.position;
            enemyBeastFighter = enemyBeastFighterGameObject.AddComponent<BattlingBeast>();

            if (enemyTamerFighter.ActiveBeast == null || enemyTamerFighter.ActiveBeast.CurrentStatus == Status.StatusType.Fainted)
            {
                enemyTamerFighter.ActiveBeast = EnemyManager.Instance.SelectRandomBeast();
            }

            enemyBeast = enemyTamerFighter.ActiveBeast;
            enemyBeastFighter.Initialize(enemyBeast);
            FaceHorizontally(enemyBeastFighter.transform, playerBeastSpawnPosition.position);
            Debug.Log("Enemy Deployed " + enemyBeast.BeastNickname);
        }

        public void DeployPlayerBeast()
        {
            playerBeastFighterGameObject = new GameObject("PlayerBeastFighter");
            playerBeastFighterGameObject.transform.position = playerBeastSpawnPosition.position;
            playerBeastFighter = playerBeastFighterGameObject.AddComponent<BattlingBeast>();

            if (playerTamerFighter.ActiveBeast == null || playerTamerFighter.ActiveBeast.CurrentStatus == Status.StatusType.Fainted)
            {
                PlayerManager.Instance.SelectBeast();
            }

            playerBeast = playerTamerFighter.ActiveBeast;
            playerBeastFighter.Initialize(playerBeast);
            FaceHorizontally(playerBeastFighter.transform, enemyBeastSpawnPosition.position);
            Debug.Log("Player Deployed " + playerBeast.BeastNickname);
        }

        public void EstablishTargets()
        {
            playerBeastFighter.TargetBeast = enemyBeastFighter;
            enemyBeastFighter.TargetBeast = playerBeastFighter;
        }

        public void EstablishOrder()
        {
            EstablishBattleState(BattleState.SettingOrder);

            if (playerBeastFighter.CurrentSpeed > enemyBeastFighter.CurrentSpeed)
            {
                beastOrder = new BattlingBeast[] { playerBeastFighter, enemyBeastFighter };
            }

            else if (playerBeastFighter.CurrentSpeed < enemyBeastFighter.CurrentSpeed)
            {
                beastOrder = new BattlingBeast[] { enemyBeastFighter, playerBeastFighter };
            }

            else
            {
                if (UnityEngine.Random.value <= 0.5f)
                {
                    beastOrder = new BattlingBeast[] { playerBeastFighter, enemyBeastFighter };
                }
                else
                {
                    beastOrder = new BattlingBeast[] { enemyBeastFighter, playerBeastFighter };
                }
            }
            Debug.Log("First: " + beastOrder[0].Instance.FighterBeastData.BeastNickname + ", Speed: " + beastOrder[0].Instance.CurrentSpeed);
            Debug.Log("Second: " + beastOrder[1].Instance.FighterBeastData.BeastNickname + ", Speed: " + beastOrder[1].Instance.CurrentSpeed);
        }

        public void EstablishBattleState(BattleState battleState)
        {
            this.battleState = battleState;
            DebugBattleState();
        }

        public int CalculateDamage(BattlingBeast moveUser, Move move, BattlingBeast target)
        {
            int damage = 0;
            switch (move.MoveData.type)
            {
                case MoveType.Physical:
                    damage = Mathf.Max(1, move.MoveData.power + moveUser.CurrentPhysicalAttack) - target.CurrentPhysicalDefense;
                    break;
                case MoveType.Magical:
                    damage = Mathf.Max(1, move.MoveData.power + moveUser.CurrentMagicalAttack) - target.CurrentMagicalDefense;
                    break;
            }
            damage = Mathf.Max(1, (int)(damage * DamageMultiplierResistances(move, target)));

            return damage;
        }

        public void Combat(BattlingBeast moveUser, Move move, BattlingBeast target)
        {
            target.FighterBeastData.CurrentHealthPoints -= CalculateDamage(moveUser, move, target);
        }

        private float DamageMultiplierResistances(Move move, BattlingBeast target)
        {
            float damageModifier = 1f;
            foreach (var targetKingdom in target.FighterBeastData.BaseData.kingdoms)
            {
                if (IsResisted(move.MoveData.kingdom, targetKingdom))
                {
                    damageModifier *= 0.5f;
                }

                else if (IsSuperEffective(move.MoveData.kingdom, targetKingdom))
                {
                    damageModifier *= 2f;
                }
            }
            
            return damageModifier;
        }

        private void FaceHorizontally(Transform from, Vector3 to)
        {
            Vector3 flatTarget = new Vector3(to.x, from.position.y, to.z);
            from.LookAt(flatTarget);
        }

        void DebugBattleState()
        {
            Debug.Log("Battle State " + battleState);
        }

        private bool IsSuperEffective(KingdomType attacker, KingdomType defender) => false;
        private bool IsResisted(KingdomType attacker, KingdomType defender) => false;
    }
}
