using Raccoon.Core;
using UnityEngine;

namespace UI
{
    public class HelpUI : MonoBehaviour
    {
        [SerializeField] private GameObject PanelBg;
        [SerializeField] private GameObject PanelSurface;
        [SerializeField] private GameObject Content;
        private IGameUISocket _mainGameUI;
        private bool IsOpen { get; set; }

        private void Awake()
        {
            _mainGameUI = GetComponentInParent<IGameUISocket>();
        }

        private void Start()
        {
            SetHelpEnable(false);
        }

        public void TriggerButton()
        {
            SetHelpEnable(!IsOpen);
            _mainGameUI.SetMainSocketsEnable(!IsOpen);
        }

        private void SetHelpEnable(bool enable)
        {
            IsOpen = enable;
            Content.SetActive(enable);
            PanelBg.SetActive(enable);
            PanelSurface.SetActive(enable);
        }
    }
}