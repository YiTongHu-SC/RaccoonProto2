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

        public void BuildingActive(BuildingItemIcon workUI)
        {
            if (!_buildingActive)
            {
                _workShow = LeanPool.Spawn(GameData.Instance.WorkShowPrefab);
                _workShow.SetWork(workUI.WorkGameGo);
                _buildingActive = true;
            }
        }

        private void CloseBuildingActive()
        {
            if (_buildingActive)
            {
                _buildingActive = false;
                LeanPool.Despawn(_workShow);
            }
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(1))
            {
                CloseBuildingActive();
            }
        }
    }
}