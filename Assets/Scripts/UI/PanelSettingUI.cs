using Raccoon.Core;
using UnityEngine;

namespace UI
{
    public class PanelSettingUI : MonoBehaviour
    {
        [SerializeField] private bool InitOpen = false;
        [SerializeField] private GameObject Socket;
        private IGameUISocket _gameSocket;
        private bool _isEnable;

        private void Awake()
        {
            _gameSocket = GetComponentInParent<IGameUISocket>();
        }

        private void Start()
        {
            SetEnable(InitOpen);
        }

        public void Open()
        {
            SetEnable(true);
        }

        public void Close()
        {
            SetEnable(false);
        }

        private void SetEnable(bool enable)
        {
            _isEnable = enable;
            Socket.SetActive(enable);
            _gameSocket.SetMainSocketsEnable(!enable);
        }
    }
}