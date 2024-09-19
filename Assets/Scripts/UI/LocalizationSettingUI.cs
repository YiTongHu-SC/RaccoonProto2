using Raccoon.Core;
using UnityEngine;

namespace UI
{
    public class LocalizationSettingUI : MonoBehaviour
    {
        [SerializeField] private GameObject Panel;
        [SerializeField] private GameObject Socket;
        private IGameUISocket _gameSocket;
        private bool _isEnable;

        private void Awake()
        {
            _gameSocket = GetComponentInParent<IGameUISocket>();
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
            _gameSocket.SetMainSocketsEnable(!enable);
        }
    }
}