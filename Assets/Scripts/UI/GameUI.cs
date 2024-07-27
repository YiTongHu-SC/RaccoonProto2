using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public enum PlaceStatus
    {
        None,
        Ongoing,
        Done,
        CoinsInsufficient,
        AreaNotMatch
    }

    public class PlaceData
    {
        public CardData CardData = new();
        public bool IsPermitted;
        public PlaceMode PlaceMode;
        public PlaceStatus PlaceStatus = PlaceStatus.None;
        public int Cost;
        public int Scope = 0;
        public ItemData ItemData => CardData.ItemData;
        public ItemType ItemType => CardData.ItemType;
    }

    public enum PlaceMode
    {
        Once,
        Multi
    }

    public class GameUI : MonoBehaviour
    {
        private Animator ItemSlotAnimator { get; set; }
        private bool IsPlaceActive { get; set; }
        private List<ItemControllerUI> _itemControllerUis;
        private BuildingShow _buildingShow;
        private PlaceData _current;
        private static readonly int IsOpen = Animator.StringToHash("IsOpen");
        private List<HexCell> _activeCells;

        private void Awake()
        {
            ItemSlotAnimator = GetComponent<Animator>();
            _itemControllerUis = new List<ItemControllerUI>();
            _activeCells = new List<HexCell>();
        }

        private void Start()
        {
            _current = new PlaceData()
            {
                CardData = new CardData(),
                IsPermitted = false,
            };
            IsPlaceActive = false;
            GameData.Instance.RegisterGameUI(this);
        }

        private void OnEnable()
        {
            GameEvent.Instance.ShowTipEvent.EventRaised += ShowTips;
            GameEvent.Instance.TouchCellEvent.EventRaised += UpdateCellStatus;
            GameEvent.Instance.ClickCellEvent0.EventRaised += PlaceCurrent;
            GameEvent.Instance.ClickCellEvent1.EventRaised += TryClosePlaceable;
        }

        private void OnDisable()
        {
            GameEvent.Instance.ShowTipEvent.EventRaised -= ShowTips;
            GameEvent.Instance.TouchCellEvent.EventRaised -= UpdateCellStatus;
            GameEvent.Instance.ClickCellEvent0.EventRaised -= PlaceCurrent;
            GameEvent.Instance.ClickCellEvent1.EventRaised -= TryClosePlaceable;
        }

        public void SetPlaceItem(CardData cardData, PlaceMode placeMode = PlaceMode.Once, int cost = 0)
        {
            IsPlaceActive = true;
            _current.CardData = cardData;
            _current.IsPermitted = false;
            _current.PlaceMode = placeMode;
            _current.PlaceStatus = PlaceStatus.Ongoing;
            _current.Cost = cost;
            _current.Scope = cardData.ItemData.Scope;
            GameData.Instance.SetCurrentWork(cardData.ItemType);

            if (cardData.ItemType == ItemType.Building)
            {
                _buildingShow = GameData.Instance.SpawnBuildingShow(cardData.ItemID);
            }
        }

        private void ClosePlaceShow()
        {
            if (IsPlaceActive)
            {
                IsPlaceActive = false;
                if (_buildingShow && _buildingShow.IsAlive)
                {
                    _buildingShow.KillSelf();
                }
            }
        }

        private void TryClosePlaceable(CellHold cellHold)
        {
            if (!IsPlaceActive) return;
            // if (_current.ItemType == ItemType.Building) return;
            ClosePlaceable(cellHold);
        }

        public void ClosePlaceable()
        {
            ClosePlaceable(GameData.Instance.BuildingDataManager.OriginCellHold);
        }

        private void ClosePlaceable(CellHold cellHold)
        {
            if (!IsPlaceActive) return;
            _current.PlaceStatus = PlaceStatus.None;
            GameData.Instance.SetCurrentWork(ItemType.None);
            GameData.Instance.BuildingDataManager.ResetAllCellState();
            ClosePlaceShow();
            RefreshItemSlot();
        }

        private void RefreshItemSlot()
        {
            foreach (var itemController in _itemControllerUis)
            {
                itemController.CloseSlotHighlight();
                itemController.RefreshSlotPrice();
            }
        }

        /// <summary>
        /// 放置当前道具，可能是作物、建筑或者空地块
        /// </summary>
        /// <param name="cellHold"> 当前单元 </param>
        private void PlaceCurrent(CellHold cellHold)
        {
            if (!IsPlaceActive) return;
            UpdateCellStatus(cellHold);
            if (_current.IsPermitted)
            {
                switch (_current.ItemType)
                {
                    case ItemType.Land:
                        if (GameData.Instance.TryCostCoins(_current.Cost))
                        {
                            cellHold.Cell.UnLockArea();
                            GameData.Instance.SpawnVfx(cellHold.Cell.Coord.Position);
                            _current.PlaceStatus = PlaceStatus.Done;
                            GameData.Instance.GameCardRecord.UpdateCardNum(_current.ItemData.ItemID);
                        }
                        else
                        {
                            _current.PlaceStatus = PlaceStatus.CoinsInsufficient;
                        }

                        break;
                    case ItemType.Building:
                        if (GameData.Instance.TryCostCoins(_current.Cost))
                        {
                            Debug.Log($"Place Building {_current.ItemData.Name}");
                            cellHold.Cell.UnLockArea();
                            var building = GameData.Instance.SpawnBuilding(_current.CardData.PlaceablePrefab);
                            building.SetItemData(_current.ItemData.ItemID);
                            cellHold.SetPlaceable(building);
                            GameData.Instance.SpawnVfx(cellHold.Cell.Coord.Position);
                            _current.PlaceStatus = PlaceStatus.Done;
                            GameData.Instance.GameCardRecord.UpdateCardNum(_current.ItemData.ItemID);
                        }
                        else
                        {
                            _current.PlaceStatus = PlaceStatus.CoinsInsufficient;
                        }

                        break;
                    case ItemType.Crop:
                        if (GameData.Instance.TryCostCoins(_current.Cost))
                        {
                            var crop = GameData.Instance.SpawnCrop();
                            crop.SetItemData(_current.ItemData.ItemID);
                            cellHold.SetPlaceable(crop);
                            _current.PlaceStatus = PlaceStatus.Done;
                        }
                        else
                        {
                            _current.PlaceStatus = PlaceStatus.CoinsInsufficient;
                        }

                        break;
                }
            }
            else
            {
                _current.PlaceStatus = PlaceStatus.AreaNotMatch;
            }

            switch (_current.PlaceStatus)
            {
                case PlaceStatus.Done:
                    Debug.Log("PlaceStatus.Done");
                    GameEvent.Instance.PlaceDoneEvent.RaiseEvent();
                    GameData.Instance.BuildingDataManager.RefreshCellState();
                    GameEvent.Instance.CellUpdateEvent.RaiseEvent();
                    if (_current.PlaceMode == PlaceMode.Once)
                    {
                        ClosePlaceable();
                    }

                    break;
                case PlaceStatus.CoinsInsufficient:
                    GameEvent.Instance.ShowTipEvent.RaiseEvent("金币不足");
                    break;
                case PlaceStatus.AreaNotMatch:
                    GameEvent.Instance.ShowTipEvent.RaiseEvent("地形不符");
                    break;
            }
        }

        public void RegisterController(ItemControllerUI itemControllerUI)
        {
            _itemControllerUis.Add(itemControllerUI);
        }

        private void ShowTips(string content)
        {
            var tip = LeanPool.Spawn(GameData.Instance.TipUIPrefab, this.transform, false);
            var mousePos = GameData.Instance.UICamera.ScreenToWorldPoint(Input.mousePosition + 20 * Vector3.up);
            tip.SetPos(mousePos);
            tip.SetContent(content);
        }

        public void ShowAddCoins(int coins, Vector3 pos)
        {
            var addCoins = LeanPool.Spawn(GameData.Instance.AddCoinsPrefab, this.transform, false);
            addCoins.SetCoins(coins);
            var screenPos = GameData.Instance.MainCamera.WorldToScreenPoint(pos);
            var uiPos = GameData.Instance.UICamera.ScreenToWorldPoint(screenPos);
            addCoins.SetPos(uiPos);
        }

        private void UpdateCellStatus(CellHold cellHold)
        {
            foreach (var cell in _activeCells)
            {
                cell.HexCellArea.SetPermitShow(PermitStatus.DeActive);
            }

            _activeCells.Clear();
            if (!IsPlaceActive) return;
            switch (GameData.Instance.CurrentPlace)
            {
                case ItemType.Crop:
                    _activeCells.Add(cellHold.Cell);
                    _current.IsPermitted = cellHold.Cell.HexCellArea.HexCellState == HexCellState.UnLocked &&
                                           !cellHold.IsHolding;
                    cellHold.Cell.HexCellArea.SetPermitShow(_current.IsPermitted
                        ? PermitStatus.Permitted
                        : PermitStatus.NotPermitted);
                    break;
                case ItemType.Building:
                case ItemType.Land:
                    _activeCells.Add(cellHold.Cell);
                    int iter = 0;
                    while (iter < _current.Scope)
                    {
                        foreach (var cell in _activeCells.ToList())
                        {
                            foreach (var neighbour in cell.Neighbours)
                            {
                                if (!_activeCells.Contains(neighbour))
                                {
                                    _activeCells.Add(neighbour);
                                }
                            }
                        }

                        iter++;
                    }

                    _current.IsPermitted = cellHold.Cell.HexCellArea.HexCellState == HexCellState.UnLockAble &&
                                           !cellHold.IsHolding;
                    foreach (var cell in _activeCells)
                    {
                        cell.HexCellArea.SetPermitShow(_current.IsPermitted
                            ? PermitStatus.Permitted
                            : PermitStatus.NotPermitted);
                    }

                    break;
            }
        }

        public void SetItemSlot(bool enable)
        {
            ItemSlotAnimator.SetBool(IsOpen, enable);
        }
    }
}