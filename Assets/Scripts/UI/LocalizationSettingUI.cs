using UnityEngine;

namespace UI
{
    public class LocalizationSettingUI : MonoBehaviour
    {
        [SerializeField] private GameObject Panel;
        [SerializeField] private GameObject Socket;
        private MainGameUI _mainGameUI;
        private bool _isEnable;

        private void Awake()
        {
            _mainGameUI = GetComponentInParent<MainGameUI>();
        }

        private void Start()
        {
            SetEnable(false);
        }

        public void TriggerOpen()
        {
            SetEnable(!_isEnable);
        }

        private void SetEnable(bool enable)
        {
            _isEnable = enable;
            Panel.SetActive(enable);
            Socket.SetActive(enable);
            _mainGameUI.EnableMain(!enable);
        }
    }
}