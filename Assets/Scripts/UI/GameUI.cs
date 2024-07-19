using System;
using System.Collections.Generic;
using Lean.Pool;
using MatrixTools;
using ParadoxNotion;
using Raccoon.Core;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public enum PlaceMode
    {
        Once,
        Multi
    }

    public class GameUI : MonoBehaviour
    {
        [SerializeField] private GameObject SettlePanel;
        private RandomCardUI _randomCardUI;
        private bool _buildingActive;
        private CardData Current { get; set; }
        private bool _findUnlockAble;
        private bool _findUnlocked;
        private List<HexCell> TouchCells { get; set; }
        public PlaceMode PlaceMode { get; private set; }
        private bool _placeDone;
        private int _placeCost;
        private List<ItemControllerUI> _itemControllerUis;
        private BuildingShow _buildingShow;
        private CellPermitShow _cellPermitShow;

        private void Awake()
        {
            _randomCardUI = GetComponentInChildren<RandomCardUI>();
            _itemControllerUis = new List<ItemControllerUI>();
            TouchCells = new List<HexCell>();
        }

        private void Start()
        {
            SettlePanel.SetActive(false);
            _buildingActive = false;
            _placeDone = false;
            _placeCost = 0;
            GameData.Instance.RegisterGameUI(this);
        }

        private void OnEnable()
        {
            GameEvent.Instance.GameSettleEvent.EventRaised += Settle;
            GameEvent.Instance.TouchGroundEvent.EventRaised += TouchCell;
            GameEvent.Instance.ClickGroundEvent0.EventRaised += SetPlaceable;
            GameEvent.Instance.ClickGroundEvent1.EventRaised += TryClosePlaceable;
            GameEvent.Instance.ShowTipEvent.EventRaised += ShowTips;
            GameEvent.Instance.TouchCellEvent.EventRaised += UpdateCellShow;
        }

        private void OnDisable()
        {
            GameEvent.Instance.GameSettleEvent.EventRaised -= Settle;
            GameEvent.Instance.TouchGroundEvent.EventRaised -= TouchCell;
            GameEvent.Instance.ClickGroundEvent0.EventRaised -= SetPlaceable;
            GameEvent.Instance.ClickGroundEvent1.EventRaised -= TryClosePlaceable;
            GameEvent.Instance.ShowTipEvent.EventRaised -= ShowTips;
            GameEvent.Instance.TouchCellEvent.EventRaised -= UpdateCellShow;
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

        public void PlaceItem(CardData cardData, PlaceMode placeMode = PlaceMode.Once, int cost = 0)
        {
            _buildingActive = true;
            Current = cardData;
            PlaceMode = placeMode;
            _placeDone = false;
            _placeCost = cost;
            GameData.Instance.SetCurrentWork(cardData.ItemType);

            if (cardData.ItemType == ItemType.Building)
            {
                _buildingShow = GameData.Instance.SpawnBuildingShow(cardData.ItemID);
            }

            if (!_cellPermitShow || !_cellPermitShow.enabled)
            {
                _cellPermitShow = GameData.Instance.SpawnCellPermitShow();
            }
        }

        private void CloseBuildingActive()
        {
            if (_buildingActive)
            {
                _buildingActive = false;
                if (_buildingShow && _buildingShow.enabled)
                {
                    _buildingShow.KillSelf();
                }

                if (_cellPermitShow && _cellPermitShow.enabled)
                {
                    _cellPermitShow.KillSelf();
                }
            }
        }

        public void TryClosePlaceable(Vector3 pos)
        {
            if (!_buildingActive) return;
            if (Current.ItemType == ItemType.Building) return;
            ClosePlaceable(pos);
        }

        public void ClosePlaceable()
        {
            ClosePlaceable(Vector3.zero);
        }

        private void ClosePlaceable(Vector3 pos)
        {
            if (!_buildingActive) return;
            GameData.Instance.SetCurrentWork(ItemType.None);
            GameData.Instance.BuildingDataManager.ResetAllCellState();
            _findUnlocked = false;
            _findUnlockAble = false;
            TouchCells.Clear();
            CloseBuildingActive();
            CloseItemSlotHighLight();
        }

        private void CloseItemSlotHighLight()
        {
            foreach (var itemController in _itemControllerUis)
            {
                itemController.CloseSlotHighlight();
            }
        }

        private void SetPlaceable(Vector3 pos)
        {
            if (!_buildingActive) return;
            if (!GameData.Instance.CheckCoinCost(_placeCost))
            {
                // 金币不足提示
                GameEvent.Instance.ShowTipEvent.RaiseEvent("金币不足");
                return;
            }

            PlaceCurrent();
            GameData.Instance.BuildingDataManager.RefreshCellState();
            GameEvent.Instance.CellUpdateEvent.RaiseEvent();
            if (PlaceMode == PlaceMode.Once && _placeDone)
            {
                ClosePlaceable(Vector3.zero);
            }
        }

        private void PlaceCurrent()
        {
            var setBuilding = Current.ItemType == ItemType.Building || Current.ItemType == ItemType.Land;
            if (_findUnlockAble && !_findUnlocked && setBuilding)
            {
                foreach (var cell in TouchCells)
                {
                    cell.HexCellArea.SetHexState(HexCellState.UnLocked);
                    _placeDone = true;
                }

                if (Current.ItemType == ItemType.Building)
                {
                    Debug.Log($"spawn building {Current.PlaceablePrefab.name}");
                    var building = GameData.Instance.SpawnBuilding(Current.PlaceablePrefab);
                    building.SetItemData(Current.ItemID);
                    GameData.Instance.BuildingDataManager.CellHolds[TouchCells[0]].SetBuilding(building);
                    GameData.Instance.TryCostCoins(_placeCost);
                    _placeDone = true;
                }

                if (_placeDone)
                {
                    _randomCardUI.PlaceComplete();
                }
            }
            else if (_findUnlocked && !setBuilding)
            {
                var crop = GameData.Instance.SpawnCrop();
                crop.SetItemData(Current.ItemID);
                GameData.Instance.BuildingDataManager.CellHolds[TouchCells[0]].SetBuilding(crop);
                GameData.Instance.TryCostCoins(_placeCost);
                _placeDone = true;
            }
        }

        private void TouchCell(Vector3 position)
        {
            if (!_buildingActive) return;
            // 重置地块显示状态
            GameData.Instance.BuildingDataManager.ResetAllCellState();
            // 显示当前地块状态
            TouchCells.Clear();
            HexCoordinates coord = HexCoordinates.FromPosition(position);
            // 显示当前Hex
            var getCell = GameData.Instance.BuildingDataManager.TryGetCellHold(coord, out var cellHold);
            var withLand = Current.ItemType == ItemType.Building || Current.ItemType == ItemType.Land;
            if (getCell && withLand)
            {
                _findUnlockAble = false;
                _findUnlocked = false;
                var origin = cellHold.Cell.Coord;
                foreach (var offset in Current.LandMass.LandPos)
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
                        // cell.HexCellArea.SetHexStateTemp(PermitStatus.Permitted);
                    }
                }
                else
                {
                    foreach (var cell in TouchCells)
                    {
                        // cell.HexCellArea.SetHexStateTemp(PermitStatus.NotPermitted);
                    }
                }
            }
            else if (getCell)
            {
                TouchCells.Add(cellHold.Cell);
                _findUnlocked = cellHold.Cell.HexCellArea.HexCellState == HexCellState.UnLocked;
                if (_findUnlocked)
                {
                    _findUnlocked = !cellHold.IsHolding;
                }

                // cellHold.Cell.HexCellArea.SetHexStateTemp(_findUnlocked
                //     ? PermitStatus.Permitted
                //     : PermitStatus.NotPermitted);
            }
        }

        public void RegisterController(ItemControllerUI itemControllerUI)
        {
            _itemControllerUis.Add(itemControllerUI);
        }

        private void ShowTips(string content)
        {
            var tip = LeanPool.Spawn(GameData.Instance.TipUIPrefab, this.transform, false);
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition + 50 * Vector3.up);
            tip.transform.position = mousePos;
            tip.SetContent(content);
        }

        public void ShowAddCoins(int coins, Vector3 pos)
        {
            var addCoins = LeanPool.Spawn(GameData.Instance.AddCoinsPrefab, this.transform, false);
            addCoins.SetPos(pos);
            addCoins.SetCoins(coins);
        }

        private void UpdateCellShow(CellHold cellHold)
        {
            switch (GameData.Instance.CurrentPlace)
            {
                case ItemType.Crop:
                    var isPermitted = cellHold.Cell.HexCellArea.HexCellState == HexCellState.UnLocked &&
                                      !cellHold.IsHolding;
                    _cellPermitShow.SetStatus(isPermitted ? PermitStatus.Permitted : PermitStatus.NotPermitted);
                    break;
            }
        }
    }
}