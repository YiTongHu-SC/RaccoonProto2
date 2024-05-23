using System;
using Lean.Pool;
using MatrixTools;
using Raccoon.Core;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class GameUI : MonoBehaviour
    {
        [SerializeField] private LayerMask BackLayerMask;
        [SerializeField] private GameObject SettlePanel;
        private bool _buildingActive;
        private BuildingIcon CurrentBuilding { get; set; }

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

        public void BuildingActive(ItemIcon buildingUI)
        {
            // TODO: 重构building
            // if (!_buildingActive)
            // {
            //     _buildingActive = true;
            //     CurrentBuilding = buildingUI;
            // }
        }

        public void BuildingActive(BuildingIcon buildingUI)
        {
            if (!_buildingActive)
            {
                _buildingActive = true;
                CurrentBuilding = buildingUI;
            }
        }

        private void CloseBuildingActive()
        {
            if (_buildingActive)
            {
                _buildingActive = false;
            }
        }

        private void Update()
        {
            if (_buildingActive)
            {
                GameData.Instance.BuildingDataManager.ResetAllCellState();
                HandleInput();
            }

            if (Input.GetMouseButtonDown(1))
            {
                GameData.Instance.BuildingDataManager.ResetAllCellState();
                CloseBuildingActive();
            }
            else if (Input.GetMouseButtonDown(0))
            {
                SetCurrentBuilding();
                GameData.Instance.BuildingDataManager.RefreshCellState();
            }
        }

        private void SetCurrentBuilding()
        {
            Debug.Log("SetCurrentBuilding");
            Ray inputRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(inputRay, out var hit, 100, BackLayerMask.value))
            {
                HexCoordinates coord = HexCoordinates.FromPosition(hit.point);
                // 显示当前Hex
                var getCell = GameData.Instance.BuildingDataManager.TryGetCellHold(coord, out var cellHold);
                if (getCell)
                {
                    if (cellHold.Cell.HexCellArea.HexCellState == HexCellState.UnLockAble)
                    {
                        cellHold.Cell.HexCellArea.SetHexState(HexCellState.UnLocked);
                        var building = LeanPool.Spawn(CurrentBuilding.ItemPrefab).GetComponent<Building>();
                        cellHold.SetBuilding(building);
                        Debug.Log("SetCurrentBuilding Unlock");
                    }
                    else
                    {
                        Debug.Log("SetCurrentBuilding Failed. HexCellState not UnLockAble");
                    }
                }
            }
        }

        private void HandleInput()
        {
            Ray inputRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(inputRay, out var hit, 100, BackLayerMask.value))
            {
                TouchCell(hit.point);
            }
        }

        private void TouchCell(Vector3 position)
        {
            HexCoordinates coord = HexCoordinates.FromPosition(position);
            // 显示当前Hex
            var getCell = GameData.Instance.BuildingDataManager.TryGetCellHold(coord, out var cellHold);
            if (getCell)
            {
                cellHold.Cell.HexCellArea.SetHexStateTemp(HexCellTempState.Permitted);
            }
        }
    }
}