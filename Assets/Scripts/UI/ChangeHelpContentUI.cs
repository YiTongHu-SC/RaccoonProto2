using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ChangeHelpContentUI : MonoBehaviour
    {
        [SerializeField] private Button MouseHelp;
        [SerializeField] private Button KeyboardHelp;
        [SerializeField] private GameObject MouseHelpSocket;
        [SerializeField] private GameObject KeyboardHelpSocket;
        [SerializeField] private GameObject TapHelpSocket;

        private void Start()
        {
            MouseHelp.Select();
        }

        public void OpenMouseHelp()
        {
            MouseHelp.Select();
            MouseHelpSocket.SetActive(true);
            KeyboardHelpSocket.SetActive(false);
            TapHelpSocket.SetActive(false);
        }

        public void OpenKeyBoardHelp()
        {
            KeyboardHelp.Select();
            MouseHelpSocket.SetActive(false);
            KeyboardHelpSocket.SetActive(true);
            TapHelpSocket.SetActive(false);
        }

        public void OpenTapHelp()
        {
            MouseHelpSocket.SetActive(false);
            KeyboardHelpSocket.SetActive(false);
            TapHelpSocket.SetActive(true);
        }
    }
}