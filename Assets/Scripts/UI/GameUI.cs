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
        private bool _findUnlockAble;
        private bool _findUnlocked;
        private List<HexCell> TouchCells { get; set; }

        private void Start()
        {
            TouchCells = new List<HexCell>();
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
                _findUnlocked = false;
                _findUnlockAble = false;
                TouchCells.Clear();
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
            if (_findUnlockAble && !_findUnlocked && CurrentItem.WithLand)
            {
                foreach (var cell in TouchCells)
                {
                    cell.HexCellArea.SetHexState(HexCellState.UnLocked);
                }

                if (CurrentItem.WithBuilding)
                {
                    Debug.Log($"spawn building {CurrentItem.ItemPrefab.name}");
                    var building = LeanPool.Spawn(CurrentItem.ItemPrefab).GetComponent<Building>();
                    building.SetItemData(CurrentItem.ItemID);
                    GameData.Instance.BuildingDataManager.Buildings[TouchCells[0]].SetBuilding(building);
                }
            }
            else if (_findUnlocked && !CurrentItem.WithLand)
            {
                var building = LeanPool.Spawn((CurrentItem.ItemPrefab)).GetComponent<Building>();
                building.SetItemData(CurrentItem.ItemID);
                GameData.Instance.BuildingDataManager.Buildings[TouchCells[0]].SetBuilding(building);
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
            TouchCells.Clear();
            HexCoordinates coord = HexCoordinates.FromPosition(position);
            // 显示当前Hex
            var getCell = GameData.Instance.BuildingDataManager.TryGetCellHold(coord, out var cellHold);
            if (getCell && CurrentItem.WithLand)
            {
                _findUnlockAble = false;
                _findUnlocked = false;
                var origin = cellHold.Cell.Coord;
                foreach (var offset in CurrentItem.LandMass.LandPos)
                {
                    var target = origin.PosInt3 + offset;
                    var targetCell = GameData.Instance.GetCell(target);
                    TouchCells.Add(targetCell);
                    if (targetCell.HexCellArea.HexCellState == HexCellState.UnLockAble)
                    {
                        _findUnlockAble = true;
                    }

                    if (targetCell.HexCellArea.HexCellState == HexCellState.UnLocked)
                    {
                        _findUnlocked = true;
                    }
                }

                if (_findUnlockAble && !_findUnlocked)
                {
                    foreach (var cell in TouchCells)
                    {
                        cell.HexCellArea.SetHexStateTemp(HexCellTempState.Permitted);
                    }
                }
                else
                {
                    foreach (var cell in TouchCells)
                    {
                        cell.HexCellArea.SetHexStateTemp(HexCellTempState.NotPermitted);
                    }
                }
            }
            else if (getCell && !CurrentItem.WithLand)
            {
                TouchCells.Add(cellHold.Cell);
                _findUnlocked = cellHold.Cell.HexCellArea.HexCellState == HexCellState.UnLocked;
                if (_findUnlocked)
                {
                    _findUnlocked = !cellHold.IsHolding;
                }

                cellHold.Cell.HexCellArea.SetHexStateTemp(_findUnlocked
                    ? HexCellTempState.Permitted
                    : HexCellTempState.NotPermitted);
            }
        }
    }
}