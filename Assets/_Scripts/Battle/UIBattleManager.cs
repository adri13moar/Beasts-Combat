using Project.Moves;
using TMPro;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.UI;
using Project.Beasts;

namespace Project.Battle {
    public class UIBattleManager : MonoBehaviour
    {
        public static UIBattleManager Instance { get; private set; }
        
        [Header("Color Information")]
        [SerializeField] Color32 originalFontColor;
        [SerializeField] Color32 faintedBeastColor;

        [Header("Panel Information")]
        [SerializeField] private GameObject informationPanel;

        [Header("Player information")]
        [SerializeField] private TextMeshProUGUI playerBeastNameText;
        [SerializeField] private TextMeshProUGUI playerBeastHPText;
        [SerializeField] private TextMeshProUGUI playerBeastLevelText;

        [Header("Enemy information")]
        [SerializeField] private TextMeshProUGUI enemyBeastNameText;
        [SerializeField] private TextMeshProUGUI enemyBeastHPText;
        [SerializeField] private TextMeshProUGUI enemyBeastLevelText;

        [Header("Player Buttons")]
        public GameObject moveButtonsPanel;
        public GameObject beastButtonsPanel;
        [SerializeField] private Button[] moveButtons;
        [SerializeField] private Button[] beastButtons;

        void Awake()
        {
            Instance = this;
        }

        void Start()
        {
            if (BattleManager.Instance == null)
            {
                Debug.LogError("UIBattleManager: BattleManager singleton not found.");
            }
            DisableButtons(moveButtons);
            DisableButtons(beastButtons);
        }

        void Update()
        {
            UpdateUI();
        }

        void UpdateUI()
        {
            if (BattleManager.Instance == null) return;
            if (BattleManager.Instance.playerBeastFighter == null)
            {
                DisableButtons(moveButtons);
            }

            PlayerInformation();
            EnemyInformation();
            MoveButtonsControl();
            BeastButtonsControl();
        }

        void PlayerInformation()
        {
            var beast = BattleManager.Instance.playerBeast;
            var fighter = BattleManager.Instance.playerBeastFighter;

            if (beast == null || fighter == null || fighter.FighterBeastData == null)
            {
                playerBeastNameText.text = "—";
                playerBeastLevelText.text = "";
                playerBeastHPText.text = "";
                return;
            }

            playerBeastNameText.text = beast.BeastNickname;
            playerBeastLevelText.text = "Lv: " + beast.BeastLevel;
            playerBeastHPText.text = "HP: " + beast.CurrentHealthPoints + "/" + beast.MaxHealthPoints;

            if (fighter.FighterBeastData.CurrentStatus == Status.StatusType.Fainted)
            {
                TurnTextToColor(playerBeastHPText, faintedBeastColor);
            }
            else
            {
                TurnTextToColor(playerBeastHPText, originalFontColor);
            }
        }


        void EnemyInformation()
        {
            var beast = BattleManager.Instance.enemyBeast;
            var fighter = BattleManager.Instance.enemyBeastFighter;

            if (beast == null || fighter == null ||  fighter.FighterBeastData == null)
            {
                enemyBeastNameText.text = "—";
                enemyBeastLevelText.text = "";
                enemyBeastHPText.text = "";
                return;
            }

            enemyBeastNameText.text = beast.BeastNickname;
            enemyBeastLevelText.text = "Lv: " + beast.BeastLevel;
            enemyBeastHPText.text = "HP: " + beast.CurrentHealthPoints + "/" + beast.MaxHealthPoints;

            if (fighter.FighterBeastData.CurrentStatus == Status.StatusType.Fainted)
            {
                TurnTextToColor(enemyBeastHPText, faintedBeastColor);
            }
            else
            {
                TurnTextToColor(enemyBeastHPText, originalFontColor);
            }
        }


        void TurnTextToColor(TextMeshProUGUI text, Color32 color)
        {
            text.color = color;
        }

        void MoveButtonsControl()
        {
            int index = 0;

            if (BattleManager.Instance.playerBeastFighter == null)
            {
                DisableButtons(moveButtons);
                moveButtonsPanel.SetActive(false);
                return;
            }

            foreach (Button button in moveButtons)
            {
                if (index >= BattleManager.Instance.playerBeastFighter.FighterBeastData.Moveset.Count)
                {
                    return;
                }

                MoveButtonInformation(button, index);
                int capturedIndex = index;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => OnClickMoveButton(capturedIndex));
                index++;
            }
        }
        void BeastButtonsControl()
        {
            int index = 0;
            
            foreach (Button button in beastButtons)
            {
                if (index >= BattleManager.Instance.playerTamerFighter.TamerData.BeastTeam.Count)
                {
                    return;
                }

                BeastButtonInformation(button, index);
                int capturedIndex = index;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => OnClickBeastButtion(capturedIndex));
                index++;
            }
        }

        void MoveButtonInformation(Button button, int index)
        {
            if (BattleManager.Instance.playerBeastFighter.FighterBeastData.Moveset[index] != null)
            {
                button.gameObject.SetActive(true);
                button.GetComponentInChildren<TextMeshProUGUI>().text = BattleManager.Instance.playerBeastFighter.FighterBeastData.Moveset[index].MoveData.moveName;
            }
        }

        void BeastButtonInformation(Button button, int index)
        {
            if (BattleManager.Instance.playerTamerFighter.TamerData.BeastTeam[index] != null)
            {
                button.gameObject.SetActive(true);
                button.GetComponentInChildren<TextMeshProUGUI>().text = BattleManager.Instance.playerTamerFighter.TamerData.BeastTeam[index].BeastNickname;

                if (BattleManager.Instance.playerTamerFighter.TamerData.BeastTeam[index].CurrentStatus == Status.StatusType.Fainted)
                {
                    button.GetComponent<Image>().color = faintedBeastColor;
                }
                else
                {
                    button.GetComponent<Image>().color = originalFontColor;
                }
            }
        }

        public void OnClickMoveButton(int index)
        {
            if (BattleManager.Instance.battleState == BattleState.ChoosingAction)
            {
                Move move = BattleManager.Instance.playerBeastFighter.FighterBeastData.Moveset[index];
                BattleManager.Instance.playerBeastFighter.PreparedMove = move;
                BattleManager.Instance.ActionChoosed();
            }
        }

        public void OnClickBeastButtion(int index)
        {

            if (BattleManager.Instance.battleState == BattleState.PlayerChoosingBeast)
            {
                Beast chosenBeast = BattleManager.Instance.playerTamerFighter.TamerData.BeastTeam[index];

                if (chosenBeast.CurrentStatus == Status.StatusType.Fainted)
                {
                    Debug.LogWarning("You cannot choose a fainted Beast.");
                    return;
                }

                BattleManager.Instance.playerTamerFighter.ActiveBeast = chosenBeast;
                BattleManager.Instance.EstablishBattleState(BattleState.DevelopingPlayerAction);
                BattleManager.Instance.DeployPlayerBeast();
                BattleManager.Instance.EstablishTargets();
                BattleManager.Instance.EstablishOrder();
                BattleManager.Instance.EstablishBattleState(BattleState.ChoosingAction);
                BattleManager.Instance.ChoosingAction();
            }
        }
        void DisableButtons(Button[] buttons)
        {
            foreach (Button button in buttons)
            {
                button.gameObject.SetActive(false);
            }
        }

        public void InformationPanelHide()
        {
            informationPanel.SetActive(false);
        }

        public void InformationPanelShow()
        {
            informationPanel.SetActive(true);
        }
    }
}
