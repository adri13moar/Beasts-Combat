using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Battle
{
    public class ClickManager : MonoBehaviour
    {
        [Header("Raycast Settings")]
        [SerializeField] private Camera mainCamera;
        [SerializeField] private LayerMask clickableLayer = ~ 0;

        void Awake()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }
        }

        void Update()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                HandleClick();
            }
        }

        void HandleClick()
        {
            Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, clickableLayer))
            {
                BattlingBeast beast = hit.collider.GetComponentInParent<BattlingBeast>();

                if (beast != null)
                {
                    InformationPanel.Instance.ShowInformationPanel(beast);
                    Debug.Log($"Clicked on Beast: {beast.FighterBeastData.BeastNickname}");
                    return;
                }
            }
            
            else
            {
                Debug.Log("No object hit by raycast.");
            }

            InformationPanel.Instance.HideInformationPanel();
        }
    }
}
