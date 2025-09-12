using TMPro;
using UnityEngine;
using Project.Beasts;

namespace Project.Battle
{
    public class InformationPanel : MonoBehaviour
    {
        public static InformationPanel Instance { get; private set; }
        [Header("Information Panel")]
        [SerializeField] private GameObject informationPanel;
        [SerializeField] private TextMeshProUGUI panelInfoBeastName;
        [SerializeField] private TextMeshProUGUI panelInfoPhyAtkStat;
        [SerializeField] private TextMeshProUGUI panelInfoMagAtkStat;
        [SerializeField] private TextMeshProUGUI panelInfoPhyDefStat;
        [SerializeField] private TextMeshProUGUI panelInfoMagDefStat;
        [SerializeField] private TextMeshProUGUI panelInfoMaxHPStat;
        [SerializeField] private TextMeshProUGUI panelInfoSpdStat;

        void Awake()
        {
            Instance = this;
            informationPanel.SetActive(false);
        }

        public void GetData(BattlingBeast beastData)
        {
            panelInfoBeastName.text = beastData.FighterBeastData.BeastNickname;
            panelInfoPhyAtkStat.text = "PhyAtk: " + beastData.CurrentPhysicalAttack;
            panelInfoMagAtkStat.text = "MagAtk: " + beastData.CurrentMagicalAttack;
            panelInfoPhyDefStat.text = "PhyDef: " + beastData.CurrentPhysicalDefense;
            panelInfoMagDefStat.text = "MagDef: " + beastData.CurrentMagicalDefense;
            panelInfoMaxHPStat.text = "MaxHP: " + beastData.FighterBeastData.MaxHealthPoints;
            panelInfoSpdStat.text = "Speed: " + beastData.CurrentSpeed;
        }

        public void ShowInformationPanel(BattlingBeast beastData)
        {
            GetData(beastData);
            informationPanel.SetActive(true);
        }

        public void HideInformationPanel()
        {
            informationPanel.SetActive(false);
        }

    }
}
