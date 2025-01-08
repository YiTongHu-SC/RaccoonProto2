using Raccoon.Core;
using UnityEngine;

namespace UI
{
    public class PanelSettingUI : MonoBehaviour
    {
        [SerializeField] private bool InitOpen = false;
        [SerializeField] private bool IgnoreMainSocket = false;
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

        public void SetEnable(bool enable)
        {
            _isEnable = enable;
            Socket.SetActive(enable);
            if (IgnoreMainSocket) return;
            _gameSocket.SetMainSocketsEnable(!enable);
        }
    }
}