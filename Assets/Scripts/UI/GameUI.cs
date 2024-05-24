using System;
using System.Collections.Generic;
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
        private ItemIcon CurrentItem { get; set; }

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

        public void SetCurrentItem(ItemIcon itemIcon)
        {
            if (!_buildingActive)
            {
                _buildingActive = true;
                CurrentItem = itemIcon;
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
                        var building = LeanPool.Spawn(CurrentItem.ItemPrefab).GetComponent<Building>();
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
                bool findUnlockable = false;
                bool findUnlocked = false;
                List<HexCell> cells = new List<HexCell>();
                var origin = cellHold.Cell.Coord;
                foreach (var offset in CurrentItem.LandMass.LandPos)
                {
                    var target = origin.PosInt3 + offset;
                    var targetCell = GameData.Instance.GetCell(target);
                    cells.Add(targetCell);
                    if (targetCell.HexCellArea.HexCellState == HexCellState.UnLockAble)
                    {
                        findUnlockable = true;
                    }

                    if (targetCell.HexCellArea.HexCellState == HexCellState.UnLocked)
                    {
                        findUnlocked = true;
                    }
                }

                if (findUnlockable && !findUnlocked)
                {
                    foreach (var cell in cells)
                    {
                        cell.HexCellArea.SetHexStateTemp(HexCellTempState.Permitted);
                    }
                }
                else
                {
                    foreach (var cell in cells)
                    {
                        cell.HexCellArea.SetHexStateTemp(HexCellTempState.NotPermitted);
                    }
                }
            }
        }
    }
}