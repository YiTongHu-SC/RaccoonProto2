using System;
using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.EventSystems;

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
        [SerializeField] public Transform DetailSocket;
        private Animator ItemSlotAnimator { get; set; }
        public bool IsPlaceActive { get; set; }
        private List<ItemControllerUI> _itemControllerUis;
        private BuildingShow _buildingShow;
        private PlaceData _current;
        private static readonly int IsOpen = Animator.StringToHash("IsOpen");
        public List<HexCell> ActiveCells;
        private float TouchCellTimer { get; set; }
        private HexCell _touchCell;
        private bool IsOnTouchCell { get; set; }
        private bool IsOnTriggerEnterCell { get; set; }
        private DetailUI _detailUI;

        private void Awake()
        {
            ItemSlotAnimator = GetComponent<Animator>();
            _itemControllerUis = new List<ItemControllerUI>();
            ActiveCells = new List<HexCell>();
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
            IsOnTouchCell = false;
            TouchCellTimer = 0;
            IsOnTriggerEnterCell = false;
        }

        private void Update()
        {
            if (IsOnTouchCell)
            {
                TouchCellTimer += Time.deltaTime;
                if (TouchCellTimer > GameConfig.Instance.TouchDuration)
                {
                    TouchCellTimer = 0;
                    IsOnTriggerEnterCell = true;
                }
            }
        }

        private void OnEnable()
        {
            GameEvent.Instance.ShowTipEvent.EventRaised += ShowTips;
            GameEvent.Instance.TouchCellEvent.EventRaised += UpdateCellStatus;
            GameEvent.Instance.TouchCellEvent.EventRaised += OnTouchCell;
            GameEvent.Instance.ClickCellEvent0.EventRaised += PlayerClick;
            GameEvent.Instance.ClickCellEvent0.EventRaised += PlaceCurrent;
            GameEvent.Instance.ClickCellEvent1.EventRaised += OnClosePlaceable;
        }

        /// <summary>
        /// 显示建筑效果范围
        /// </summary>
        /// <param name="cellHold"></param>
        private void OnTouchCell(CellHold cellHold)
        {
            IsOnTouchCell = false;
            if (!GameData.Instance.IsOnDetail) return;
            if (GameData.Instance.GameUI.IsPlaceActive) return;
            if (EventSystem.current.IsPointerOverGameObject())
            {
                if (_detailUI)
                {
                    _detailUI.KillSelf();
                }

                return;
            }

            foreach (var cell in ActiveCells)
            {
                cell.HexCellArea.SetPermitShow(PermitStatus.DeActive);
            }

            ActiveCells.Clear();

            if (_touchCell != cellHold.Cell)
            {
                _touchCell = cellHold.Cell;
                IsOnTouchCell = true;
                TouchCellTimer = 0;
                IsOnTriggerEnterCell = false;
                // 关闭显示
                if (_detailUI)
                {
                    _detailUI.KillSelf();
                }
            }
            else
            {
                IsOnTouchCell = true;
            }

            if (IsOnTriggerEnterCell && cellHold.IsHolding)
            {
                switch (cellHold.CurrentPlaceable.ItemType)
                {
                    case ItemType.Building:
                        // 显示建筑详情信息
                        if (!_detailUI || !_detailUI.IsAlive)
                        {
                            _detailUI = GameData.Instance.SpawnBuildingDetail();
                        }

                        _detailUI.SetItem(cellHold.CurrentPlaceable.ItemData);
                        break;
                    case ItemType.Crop:
                        // 显示作物信息
                        if (!_detailUI || !_detailUI.IsAlive)
                        {
                            _detailUI = GameData.Instance.SpawnCropDetail();
                        }

                        _detailUI.SetItem(cellHold.CurrentPlaceable.ItemData);

                        break;
                }
            }
        }

        private void OnDisable()
        {
            GameEvent.Instance.ShowTipEvent.EventRaised -= ShowTips;
            GameEvent.Instance.TouchCellEvent.EventRaised -= UpdateCellStatus;
            GameEvent.Instance.TouchCellEvent.EventRaised -= OnTouchCell;
            GameEvent.Instance.ClickCellEvent0.EventRaised -= PlaceCurrent;
            GameEvent.Instance.ClickCellEvent1.EventRaised -= OnClosePlaceable;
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

            if (_buildingShow && _buildingShow.IsAlive)
            {
                _buildingShow.KillSelf();
            }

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

            foreach (var cell in ActiveCells)
            {
                cell.HexCellArea.SetPermitShow(PermitStatus.DeActive);
            }

            ActiveCells.Clear();
        }

        private void OnClosePlaceable(CellHold cellHold)
        {
            CloseDetail();
            // if (!IsPlaceActive) return;
            // if (GameData.Instance.Shop.HasChooseCard) return;
            ClosePlaceable(cellHold);
        }

        public void ClosePlaceable()
        {
            CloseDetail();
            ClosePlaceable(GameData.Instance.BuildingDataManager.OriginCellHold);
        }

        private void ClosePlaceable(CellHold cellHold)
        {
            // if (!IsPlaceActive) return;
            _current.PlaceStatus = PlaceStatus.None;
            GameData.Instance.SetCurrentWork(ItemType.None);
            // GameData.Instance.BuildingDataManager.ResetAllCellState();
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

                    GameData.Instance.SoundManager.PlayPlace();
                    break;
                case PlaceStatus.CoinsInsufficient:
                    GameEvent.Instance.ShowTipEvent.RaiseEvent("金币不足");
                    GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.Error);
                    break;
                case PlaceStatus.AreaNotMatch:
                    GameEvent.Instance.ShowTipEvent.RaiseEvent("地形不符");
                    GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.Error);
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
            if (!IsPlaceActive) return;
            foreach (var cell in ActiveCells)
            {
                cell.HexCellArea.SetPermitShow(PermitStatus.DeActive);
            }

            ActiveCells.Clear();
            switch (GameData.Instance.CurrentPlace)
            {
                case ItemType.Crop:
                    ActiveCells.Add(cellHold.Cell);
                    _current.IsPermitted = !cellHold.IsHolding &&
                                           cellHold.Cell.HexCellArea.HexCellState == HexCellState.UnLocked;
                    cellHold.Cell.HexCellArea.SetPermitShow(_current.IsPermitted
                        ? PermitStatus.Permitted
                        : PermitStatus.NotPermitted);
                    if (cellHold.IsHolding)
                    {
                        cellHold.Cell.HexCellArea.SetPermitShow(PermitStatus.DeActive);
                    }

                    break;
                case ItemType.Building:
                case ItemType.Land:
                    ActiveCells = cellHold.Cell.GetNeighbours(_current.Scope);
                    _current.IsPermitted = !cellHold.IsHolding &&
                                           cellHold.Cell.HexCellArea.HexCellState == HexCellState.UnLockAble;
                    foreach (var cell in ActiveCells)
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

        private void PlayerClick(CellHold cellHold)
        {
            ClearActiveCell();
            if (!GameData.Instance.GameManager.WorkPermitted) return;
            // 显示当前Hex
            if (cellHold.IsHolding)
            {
                switch (GameData.Instance.CurrentPlace)
                {
                    case ItemType.Building:
                        // 显示建筑作用范围
                        ActiveCells = cellHold.Cell.GetNeighbours(cellHold.CurrentPlaceable.ItemData.Scope);
                        foreach (var cell in ActiveCells)
                        {
                            cell.HexCellArea.SetPermitShow(PermitStatus.Permitted);
                        }

                        break;
                    case ItemType.None:
                    case ItemType.Crop:
                        switch (cellHold.CurrentPlaceable.ItemType)
                        {
                            case ItemType.Crop:
                                var crop = (Crop)cellHold.CurrentPlaceable;
                                int workForce = GameConfig.Instance.ClickWorkForce > 0
                                    ? GameConfig.Instance.ClickWorkForce * RaccoonMath.IntRate
                                    : int.MaxValue;
                                if (crop.WorkState == WorkState.Idle)
                                {
                                    switch (crop.PlantState)
                                    {
                                        case PlantStatus.Harvest:
                                            crop.SetWorkDone();
                                            ClosePlaceable();
                                            GameEvent.Instance.OnPlayPlaceEvent.RaiseEvent();
                                            break;
                                        default:
                                            if (GameData.Instance.TryCostStamina(GameConfig.Instance.ClickStamina *
                                                    RaccoonMath.IntRate))
                                            {
                                                GameData.Instance.GameManager.WorkPermitted = false;
                                                crop.DoWork(workForce);
                                                ClosePlaceable();
                                                GameEvent.Instance.OnPlayPlaceEvent.RaiseEvent();
                                            }
                                            else
                                            {
                                                GameEvent.Instance.ShowTipEvent.RaiseEvent("体力不足");
                                            }

                                            break;
                                    }
                                }


                                break;
                            case ItemType.Building:
                                // 显示建筑范围
                                GameData.Instance.ClosePlaceable();
                                GameData.Instance.GameUI.ActiveCells =
                                    cellHold.Cell.GetNeighbours(cellHold.CurrentPlaceable.ItemData.Scope);
                                foreach (var cell in GameData.Instance.GameUI.ActiveCells)
                                {
                                    cell.HexCellArea.SetPermitShow(PermitStatus.Permitted);
                                }
                                // 禁止点击建筑工作
                                // WorkPermitted = false;
                                // if (cellHold.CurrentPlaceable.WorkState == WorkState.Idle)
                                // {
                                //     cellHold.CurrentPlaceable.DoWork(GameConfig.Instance.ClickWorkForce *
                                //                                      RaccoonMath.IntRate);
                                // }

                                break;
                        }

                        break;
                    default:
                        break;
                }
            }
        }

        public void OpenDetail()
        {
            GameData.Instance.IsOnDetail = true;
        }

        private void CloseDetail()
        {
            GameData.Instance.IsOnDetail = false;
            if (_detailUI)
            {
                _detailUI.KillSelf();
            }
        }

        private void ClearActiveCell()
        {
            foreach (var cell in ActiveCells)
            {
                cell.HexCellArea.SetPermitShow(PermitStatus.DeActive);
            }

            ActiveCells.Clear();
        }
    }
}