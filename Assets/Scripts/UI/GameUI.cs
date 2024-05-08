using System;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class GameUI : MonoBehaviour
    {
        [SerializeField] private GameObject SettlePanel;

        private void Start()
        {
            SettlePanel.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvent.Instance.GameSettleEvent.EventRaised += Settle;
        }


        private void OnDisable()
        {
            GameEvent.Instance.GameSettleEvent.EventRaised -= Settle;
        }

        private void Settle()
        {
            SettlePanel.SetActive(true);
        }

        public void Continue()
        {
            SettlePanel.SetActive(false);
            GameEvent.Instance.GameContinueEvent.RaiseEvent();
        }
    }
}