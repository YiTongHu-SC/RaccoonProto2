using System;
using Lean.Pool;
using MatrixTools;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class GameUI : MonoBehaviour
    {
        [SerializeField] private GameObject SettlePanel;
        private WorkShow _workShow;
        private bool _buildingActive;

        private void Start()
        {
            SettlePanel.SetActive(false);
            _buildingActive = false;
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

        public void SetBuildingActive(ItemIcon workUI, bool active)
        {
            if (active && !_buildingActive)
            {
                _workShow = LeanPool.Spawn(GameData.Instance.WorkShowGo);
                _workShow.SetWork(workUI.WorkGameGo);
                _buildingActive = true;
            }
            else if (!active && _buildingActive)
            {
                LeanPool.Despawn(_workShow);
                _buildingActive = false;
            }
        }
    }
}