using System;
using System.Collections;
using System.Collections.Generic;
using Lean.Pool;
using Matrix.Events;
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
        AreaNotMatch,
        StaminaInsufficient
    }

    public class PlaceData
    {
        public CardData CardData = new();
        public bool IsPermitted;
        public PlaceMode PlaceMode;
        public PlaceStatus PlaceStatus = PlaceStatus.None;
        public long Cost;
        public int Scope = 0;
        public ItemData ItemData => CardData.ItemData;
        public ItemType ItemType => CardData.ItemType;
    }

    public enum PlaceMode
    {
        Once,
        Multi
    }

    public enum GameUIPlaceState
    {
        Idle,
        Crop,
        Build,
        Delete
    }

    public class GameUI : MonoBehaviour, IGameUISocket
    {
        [SerializeField] public Transform DetailSocket;
        [SerializeField] private List<GameObject> MainSockets;
        [SerializeField] public List<ItemControllerUI> ItemControllerUIList;
        [SerializeField] private PanelSettingUI DeleteModeUI;

        private GameUIPlaceState CurrentState { get; set; }
        private List<HexCell> _activeCells;
        private BuildingShow _buildingShow;
        private PlaceData _current;
        private DetailUI _detailUI;
        private static readonly int IsOpen = Animator.StringToHash("IsOpen");
        private float TouchCellTimer { get; set; }
        private HexCell _touchCell;
        private bool IsOnTouchCell { get; set; }
        private bool IsEnterNewCell { get; set; }
        private Animator ItemSlotAnimator { get; set; }
        public bool IsMainSocketOn { get; set; }
        private GameCursor GameCursor => GameData.Instance.GamePlayerInput.GameCursor;
        private bool IsOnPhotoMode { get; set; }

        private void Awake()
        {
            ItemSlotAnimator = GetComponent<Animator>();
            _activeCells = new List<HexCell>();
        }

        private void Start()
        {
            IsOnPhotoMode = false;
            _current = new PlaceData()
            {
                CardData = new CardData(),
                IsPermitted = false,
            };
            GameData.Instance.RegisterGameUI(this);
            IsOnTouchCell = false;
            TouchCellTimer = 0;
            IsEnterNewCell = false;

            Init();
        }

        private void Init()
        {
            CurrentState = GameUIPlaceState.Idle;
            SetMainSocketsEnable(true);
        }

        private void SetState(GameUIPlaceState state)
        {
            ClosePlaceable();
            CurrentState = state;
            switch (CurrentState)
            {
                case GameUIPlaceState.Build:

                    if (_current.ItemType == ItemType.Building &&
                        _current.ItemData.ItemID != GameConfig.Instance.LandID)
                    {
                        _buildingShow = GameData.Instance.SpawnBuildingShow(_current.ItemData.ItemID);
                    }

                    break;
            }
        }

        private void OnGameInit()
        {
            RefreshSlotsPrice();
        }

        private void OnEnable()
        {
            GameEvent.Instance.ShowTipEvent.EventRaised += ShowTips;
            GameEvent.Instance.TouchCellEvent.EventRaised += OnTouchCell;
            // GameEvent.Instance.ClickCellEvent0.EventRaised += CheckClickMainTransition;
            GameEvent.Instance.ClickCellEvent0.EventRaised += OnPlayerClickMain;
            GameEvent.Instance.ClickCellEvent1.EventRaised += OnPlayerClickDeputy;
            GameEvent.Instance.OnGameInit.EventRaised += OnGameInit;
            GameEvent.Instance.ClickCellEvent0.EventRaised += ExitPhotoMode;
            GameEvent.Instance.ReleaseSecondaryEvent.EventRaised += CloseDetail;
        }

        private void OnDisable()
        {
            GameEvent.Instance.ShowTipEvent.EventRaised -= ShowTips;
            GameEvent.Instance.TouchCellEvent.EventRaised -= OnTouchCell;
            // GameEvent.Instance.ClickCellEvent0.EventRaised -= CheckClickMainTransition;
            GameEvent.Instance.ClickCellEvent0.EventRaised -= OnPlayerClickMain;
            GameEvent.Instance.ClickCellEvent1.EventRaised -= OnPlayerClickDeputy;
            GameEvent.Instance.OnGameInit.EventRaised -= OnGameInit;
            GameEvent.Instance.ClickCellEvent0.EventRaised -= ExitPhotoMode;
            GameEvent.Instance.ReleaseSecondaryEvent.EventRaised -= CloseDetail;
        }

        private void ResetActiveCells()
        {
            foreach (var cell in _activeCells)
            {
                cell.HexCellArea.SetPermitShow(PermitStatus.DeActive);
            }

            _activeCells.Clear();
        }

        /// <summary>
        /// 鼠标悬浮功能
        /// </summary>
        /// <param name="cellHold"></param>
        private void OnTouchCell(CellHold cellHold)
        {
            // reset
            IsEnterNewCell = false;
            if (!_touchCell)
            {
                _touchCell = cellHold.Cell;
                IsEnterNewCell = true;
            }
            else
            {
                if (_touchCell.CellHold.IsHolding)
                {
                    _touchCell.CellHold.CurrentPlaceable.SetOutline(false);
                }

                _touchCell = cellHold.Cell;
                IsEnterNewCell = true;
            }

            // update current
            switch (CurrentState)
            {
                case GameUIPlaceState.Idle:
                    ResetActiveCells();
                    // 闲置状态下 鼠标悬浮
                    if (cellHold.IsHolding)
                    {
                        cellHold.CurrentPlaceable.SetOutline(true);
                        switch (cellHold.CurrentPlaceable.ItemType)
                        {
                            case ItemType.Crop:
                                if (cellHold.CurrentPlaceable.IsDead)
                                {
                                    GameCursor.SetStatus(PointerStatus.Pointer);
                                }
                                else
                                {
                                    if (cellHold.CurrentPlaceable is Crop crop)
                                    {
                                        switch (crop.PlantState)
                                        {
                                            case PlantStatus.Harvest:
                                                GameCursor.SetStatus(PointerStatus.Harvest);
                                                break;
                                            default:
                                                if (GameData.Instance.IsActiveCropGrowAbility)
                                                {
                                                    GameCursor.SetStatus(PointerStatus.Grow);
                                                }
                                                else
                                                {
                                                    GameCursor.SetStatus(PointerStatus.Pointer);
                                                }

                                                break;
                                        }
                                    }
                                }

                                break;
                            case ItemType.Building:
                                // 悬浮显示建筑范围
                                ShowPermitCells(cellHold);
                                // 更新指针状态
                                if (!cellHold.CurrentPlaceable.IsDead && cellHold.CurrentPlaceable.CanTriggerClick)
                                {
                                    GameCursor.SetStatus(PointerStatus.Grow);
                                }
                                else
                                {
                                    GameCursor.SetStatus(PointerStatus.Pointer);
                                }

                                break;
                            default:
                                GameCursor.SetStatus(PointerStatus.Pointer);
                                break;
                        }
                    }
                    else
                    {
                        GameCursor.SetStatus(PointerStatus.Pointer);
                    }

                    // 详情
                    if (!GameData.Instance.IsOnDetail) return;
                    GameCursor.SetStatus(PointerStatus.Check);
                    // 显示详情信息
                    if (EventSystem.current.IsPointerOverGameObject())
                    {
                        if (_detailUI)
                        {
                            _detailUI.KillSelf();
                        }

                        return;
                    }
                    else if (IsEnterNewCell)
                    {
                        if (_detailUI)
                        {
                            _detailUI.KillSelf();
                        }

                        if (cellHold.IsHolding)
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

                    break;
                case GameUIPlaceState.Crop:
                    ResetActiveCells();
                    // 放置作物状态下 鼠标悬浮
                    if (cellHold.IsHolding)
                    {
                        cellHold.CurrentPlaceable.SetOutline(true);
                        // 更新光标状态
                        switch (cellHold.CurrentPlaceable.ItemType)
                        {
                            case ItemType.Crop:
                                if (cellHold.CurrentPlaceable.IsDead)
                                {
                                    GameCursor.SetStatus(PointerStatus.Pointer);
                                }
                                else
                                {
                                    if (cellHold.CurrentPlaceable is Crop crop)
                                    {
                                        switch (crop.PlantState)
                                        {
                                            case PlantStatus.Harvest:
                                                GameCursor.SetStatus(PointerStatus.Harvest);
                                                break;
                                            default:
                                                if (GameData.Instance.IsActiveCropGrowAbility)
                                                {
                                                    GameCursor.SetStatus(PointerStatus.Grow);
                                                }
                                                else
                                                {
                                                    GameCursor.SetStatus(PointerStatus.Pointer);
                                                }

                                                break;
                                        }
                                    }
                                }

                                break;
                            case ItemType.Building:
                                ShowPermitCells(cellHold);
                                // 更新指针状态
                                if (!cellHold.CurrentPlaceable.IsDead && cellHold.CurrentPlaceable.CanTriggerClick)
                                {
                                    GameCursor.SetStatus(PointerStatus.Grow);
                                }
                                else
                                {
                                    GameCursor.SetStatus(PointerStatus.Pointer);
                                }

                                break;
                            default:
                                GameCursor.SetStatus(PointerStatus.Pointer);
                                break;
                        }
                    }
                    else
                    {
                        GameCursor.SetStatus(PointerStatus.Plant);
                    }

                    // touch
                    _activeCells.Add(_touchCell);
                    _current.IsPermitted = !cellHold.IsHolding &&
                                           _touchCell.HexCellArea.HexCellState == HexCellState.UnLocked;
                    if (!cellHold.IsHolding)
                    {
                        cellHold.Cell.HexCellArea.SetPermitShow(_current.IsPermitted
                            ? PermitStatus.Permitted
                            : PermitStatus.NotPermitted);
                    }

                    break;
                case GameUIPlaceState.Build:
                    ResetActiveCells();
                    // 放置作物状态下 鼠标悬浮
                    if (cellHold.IsHolding)
                    {
                        cellHold.CurrentPlaceable.SetOutline(true);
                    }

                    // 更新光标状态
                    GameCursor.SetStatus(PointerStatus.Build);

                    // 更新地块状态
                    int addScope = _current.ItemData.CanAddScope
                        ? cellHold.Cell.PlaceableData.TotalScope
                        : 0;
                    _activeCells = _touchCell.GetNeighbours(_current.Scope + addScope);
                    _current.IsPermitted =
                        (cellHold.IsHolding && cellHold.CurrentPlaceable.ItemType != ItemType.Building) ||
                        (!cellHold.IsHolding &&
                         _touchCell.HexCellArea.HexCellState is HexCellState.UnLockAble or HexCellState.UnLocked);

                    foreach (var cell in _activeCells)
                    {
                        cell.HexCellArea.SetPermitShow(_current.IsPermitted
                            ? PermitStatus.Permitted
                            : PermitStatus.NotPermitted);
                    }

                    break;
                case GameUIPlaceState.Delete:
                    ResetActiveCells();
                    GameData.Instance.GameManager.IsOnEditMode = true;
                    // 更新光标状态
                    GameCursor.SetStatus(PointerStatus.Delete);
                    _activeCells.Add(_touchCell);
                    var isPermitted = cellHold.Cell.HexCellArea.HexCellState == HexCellState.UnLocked;
                    _activeCells[0].HexCellArea.SetPermitShow(isPermitted
                        ? PermitStatus.Permitted
                        : PermitStatus.NotPermitted);

                    if (cellHold.IsHolding)
                    {
                        cellHold.CurrentPlaceable.SetOutline(true);
                    }

                    break;
            }
        }

        /// <summary>
        /// 鼠标左键功能
        /// </summary>
        /// <param name="cellHold"></param>
        private void OnPlayerClickMain(CellHold cellHold)
        {
            // reset
            if (!_touchCell)
            {
                _touchCell = cellHold.Cell;
            }
            else
            {
                if (_touchCell.CellHold.IsHolding)
                {
                    _touchCell.CellHold.CurrentPlaceable.SetOutline(false);
                }

                _touchCell = cellHold.Cell;
            }

            ResetActiveCells();
            // 限制鼠标单击频率
            if (!GameData.Instance.GameManager.WorkPermitted) return;
            switch (CurrentState)
            {
                case GameUIPlaceState.Idle:
                    if (cellHold.IsHolding)
                    {
                        switch (cellHold.CurrentPlaceable.ItemType)
                        {
                            case ItemType.Crop:
                                var crop = (Crop)cellHold.CurrentPlaceable;
                                if (crop.WorkState == WorkState.Idle)
                                {
                                    switch (crop.PlantState)
                                    {
                                        case PlantStatus.Harvest:
                                            if (GameData.Instance.TryCostStamina(GameConfig.Instance.ClickStamina *
                                                                                 RaccoonMath.IntRate))
                                            {
                                                crop.SetWorkDone();
                                                ClosePlaceable();
                                                GameEvent.Instance.OnPlayPlaceEvent.RaiseEvent();
                                            }
                                            else
                                            {
                                                _current.PlaceStatus = PlaceStatus.StaminaInsufficient;
                                            }

                                            break;
                                        default:
                                            if (GameData.Instance.IsActiveCropGrowAbility)
                                            {
                                                if (GameData.Instance.TryCostStamina(GameConfig.Instance.ClickStamina *
                                                                                     RaccoonMath.IntRate))
                                                {
                                                    GameData.Instance.GameManager.WorkPermitted = false;
                                                    crop.DoWorkPercent();
                                                    ClosePlaceable();
                                                    GameEvent.Instance.OnPlayPlaceEvent.RaiseEvent();
                                                }
                                                else
                                                {
                                                    _current.PlaceStatus = PlaceStatus.StaminaInsufficient;
                                                }
                                            }

                                            break;
                                    }
                                }

                                break;
                            case ItemType.Building:
                                // 建筑交互
                                GameData.Instance.GameManager.WorkPermitted = false;
                                if (cellHold.CurrentPlaceable.CanTriggerClick)
                                {
                                    var cost = cellHold.CurrentPlaceable.IsClickCostCoins
                                        ? cellHold.CurrentPlaceable.ClickCostCoins
                                        : 0;
                                    if (cost <= GameData.Instance.Coins)
                                    {
                                        var sta = cellHold.CurrentPlaceable.ClickCostStamina
                                            ? GameConfig.Instance.ClickStamina * RaccoonMath.IntRate
                                            : 0;
                                        if (GameData.Instance.TryCostStamina(sta))
                                        {
                                            GameData.Instance.TryCostCoins(cost);
                                            cellHold.CurrentPlaceable.OnTriggerClick();
                                            GameEvent.Instance.OnPlayPlaceEvent.RaiseEvent();
                                        }
                                        else
                                        {
                                            _current.PlaceStatus = PlaceStatus.StaminaInsufficient;
                                        }
                                    }
                                    else
                                    {
                                        _current.PlaceStatus = PlaceStatus.CoinsInsufficient;
                                    }
                                }

                                break;
                        }
                    }

                    break;
                case GameUIPlaceState.Crop:
                    // 种植模式
                    if (cellHold.IsHolding)
                    {
                        _current.PlaceStatus = PlaceStatus.None;
                        switch (cellHold.CurrentPlaceable.ItemType)
                        {
                            case ItemType.Crop:
                                var crop = (Crop)cellHold.CurrentPlaceable;
                                if (crop.WorkState == WorkState.Idle)
                                {
                                    switch (crop.PlantState)
                                    {
                                        case PlantStatus.Harvest:
                                            // 收获
                                            if (GameData.Instance.TryCostStamina(GameConfig.Instance.ClickStamina *
                                                                                 RaccoonMath.IntRate))
                                            {
                                                crop.SetWorkDone();
                                                // ClosePlaceable();
                                                GameEvent.Instance.OnPlayPlaceEvent.RaiseEvent();
                                            }
                                            else
                                            {
                                                _current.PlaceStatus = PlaceStatus.StaminaInsufficient;
                                            }

                                            break;
                                        default:
                                            // 加速作物
                                            if (GameData.Instance.IsActiveCropGrowAbility)
                                            {
                                                if (GameData.Instance.TryCostStamina(GameConfig.Instance.ClickStamina *
                                                                                     RaccoonMath.IntRate))
                                                {
                                                    GameData.Instance.GameManager.WorkPermitted = false;
                                                    crop.DoWorkPercent();
                                                    ClosePlaceable();
                                                    GameEvent.Instance.OnPlayPlaceEvent.RaiseEvent();
                                                }
                                                else
                                                {
                                                    _current.PlaceStatus = PlaceStatus.StaminaInsufficient;
                                                }
                                            }

                                            break;
                                    }
                                }

                                break;
                            case ItemType.Building:
                                // SetState(GameUIPlaceState.Idle);
                                // 显示建筑范围
                                GameData.Instance.ClosePlaceable();
                                int addScope = cellHold.CurrentPlaceable.ItemData.CanAddScope
                                    ? cellHold.Cell.PlaceableData.TotalScope
                                    : 0;
                                _activeCells =
                                    cellHold.Cell.GetNeighbours(cellHold.CurrentPlaceable.ItemData.Scope + addScope);
                                foreach (var cell in GameData.Instance.GameUI._activeCells)
                                {
                                    cell.HexCellArea.SetPermitShow(PermitStatus.Permitted);
                                }

                                // 建筑交互
                                GameData.Instance.GameManager.WorkPermitted = false;
                                if (cellHold.CurrentPlaceable.CanTriggerClick)
                                {
                                    var cost = cellHold.CurrentPlaceable.IsClickCostCoins
                                        ? cellHold.CurrentPlaceable.ClickCostCoins
                                        : 0;
                                    if (cost <= GameData.Instance.Coins)
                                    {
                                        var sta = cellHold.CurrentPlaceable.ClickCostStamina
                                            ? GameConfig.Instance.ClickStamina * RaccoonMath.IntRate
                                            : 0;
                                        if (GameData.Instance.TryCostStamina(sta))
                                        {
                                            GameData.Instance.TryCostCoins(cost);
                                            cellHold.CurrentPlaceable.OnTriggerClick();
                                            GameEvent.Instance.OnPlayPlaceEvent.RaiseEvent();
                                        }
                                        else
                                        {
                                            _current.PlaceStatus = PlaceStatus.StaminaInsufficient;
                                        }
                                    }
                                    else
                                    {
                                        _current.PlaceStatus = PlaceStatus.CoinsInsufficient;
                                    }
                                }

                                break;
                        }
                    }
                    else
                    {
                        // 放置作物
                        if (GameConfig.Instance.ClickStamina * RaccoonMath.IntRate <= GameData.Instance.RealStamina)
                        {
                            if (_current.IsPermitted)
                            {
                                if (GameData.Instance.TryCostCoins(_current.Cost))
                                {
                                    GameData.Instance.TryCostStamina(GameConfig.Instance.ClickStamina *
                                                                     RaccoonMath.IntRate);
                                    var crop = GameData.Instance.SpawnCrop(_current.ItemData.ItemID);
                                    cellHold.SetPlaceable(crop);
                                    _current.PlaceStatus = PlaceStatus.Done;
                                }
                                else
                                {
                                    _current.PlaceStatus = PlaceStatus.CoinsInsufficient;
                                }
                            }
                            else
                            {
                                _current.PlaceStatus = PlaceStatus.AreaNotMatch;
                            }
                        }
                        else
                        {
                            // 体力不足
                            _current.PlaceStatus = PlaceStatus.StaminaInsufficient;
                        }
                    }

                    break;
                case GameUIPlaceState.Build:
                    // 放置建筑
                    if (_current.IsPermitted)
                    {
                        switch (_current.ItemType)
                        {
                            case ItemType.Building:
                                if (GameData.Instance.TryCostCoins(_current.Cost))
                                {
                                    cellHold.Cell.UnLockArea();
                                    GameData.Instance.BuildingDataManager.RefreshCellState(cellHold.Cell);
                                    if (_current.ItemData.ItemID == GameConfig.Instance.LandID)
                                    {
                                        GameData.Instance.GameCardRecord.AddBuilding(GameConfig.Instance.LandID);
                                    }
                                    else
                                    {
                                        var building = GameData.Instance.SpawnBuilding(
                                            _current.CardData.PlaceablePrefab,
                                            _current.ItemData.ItemID);
                                        // building.SetItemData(_current.ItemData.ItemID);
                                        cellHold.SetPlaceable(building);
                                    }

                                    GameData.Instance.SpawnFogVfx(cellHold.Cell.Coord.Position);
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

                    break;
                case GameUIPlaceState.Delete:
                    // 连续删除
                    if (cellHold.TryDeleteCell())
                    {
                        long refund;
                        if (cellHold.IsHolding)
                        {
                            refund = GameData.Instance.GameCardRecord.GetPrice(cellHold.CurrentPlaceable.ItemData);
                        }
                        else
                        {
                            refund = GameData.Instance.GameCardRecord.GetPrice(GameConfig.Instance.LandID);
                        }

                        refund = (long)(0.5f * refund);

                        GameData.Instance.AddCoins(refund);
                        GameData.Instance.GameUI.ShowAddCoinsDelay(refund, cellHold.Cell.Coord.Position,
                            GameConfig.Instance.ShowAddDelayFirst);
                        GameEvent.Instance.PlaceDoneEvent.RaiseEvent();
                    }

                    break;
            }

            // 点击后返回一个点击状态，根据点击状态反馈
            switch (_current.PlaceStatus)
            {
                case PlaceStatus.Done:
                    GameEvent.Instance.PlaceDoneEvent.RaiseEvent();
                    GameEvent.Instance.CellUpdateEvent.RaiseEvent();
                    if (_current.PlaceMode == PlaceMode.Once)
                    {
                        SetState(GameUIPlaceState.Idle);
                    }

                    GameEvent.Instance.OnPlayPlaceEvent.RaiseEvent();
                    break;
                case PlaceStatus.CoinsInsufficient:
                    GameEvent.Instance.ShowTipEvent.RaiseEvent("Tip_InsufficientCoins");
                    GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.Error);
                    break;
                case PlaceStatus.AreaNotMatch:
                    GameEvent.Instance.ShowTipEvent.RaiseEvent("Tip_TerrainMismatch");
                    GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.Error);
                    break;
                case PlaceStatus.StaminaInsufficient:
                    GameEvent.Instance.ShowTipEvent.RaiseEvent("Tip_InsufficientStamina");
                    GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.Error);
                    break;
            }
        }

        public void PlaceItem(CardData cardData, PlaceMode placeMode = PlaceMode.Once, long cost = 0)
        {
            _current.CardData = cardData;
            _current.IsPermitted = false;
            _current.PlaceMode = placeMode;
            _current.PlaceStatus = PlaceStatus.Ongoing;
            _current.Cost = cost;
            _current.Scope = cardData.ItemData.Scope;
            GameData.Instance.SetCurrentWork(cardData.ItemType);

            switch (_current.ItemType)
            {
                case ItemType.Crop:
                    SetState(GameUIPlaceState.Crop);
                    break;
                case ItemType.Building:
                    SetState(GameUIPlaceState.Build);
                    break;
            }
        }

        private void ClosePlaceBuildingShow()
        {
            if (_buildingShow && _buildingShow.IsAlive)
            {
                _buildingShow.KillSelf();
            }
        }

        private void OnPlayerClickDeputy(CellHold cellHold)
        {
            switch (CurrentState)
            {
                case GameUIPlaceState.Idle:
                case GameUIPlaceState.Crop:
                    if (cellHold.IsHolding)
                    {
                        OpenDetail();
                    }
                    else
                    {
                        SetState(GameUIPlaceState.Idle);
                    }

                    break;
                case GameUIPlaceState.Build:
                    if (GameData.Instance.Shop.HasChooseCard) return;
                    if (cellHold.IsHolding)
                    {
                        OpenDetail();
                    }
                    else
                    {
                        SetState(GameUIPlaceState.Idle);
                    }

                    break;
                case GameUIPlaceState.Delete:
                    ExitDeleteCell();
                    break;
            }
        }

        public void CancelShopSelect()
        {
            SetState(GameUIPlaceState.Idle);
            GameCursor.SetStatus(PointerStatus.Pointer);
        }

        public void ClosePlaceable()
        {
            // SetState(GameUIPlaceState.Idle);
            CloseDetail();
            _current.PlaceStatus = PlaceStatus.None;
            GameData.Instance.SetCurrentWork(ItemType.None);
            ClosePlaceBuildingShow();
            ResetActiveCells();
            RefreshItemSlot();
        }

        public void RefreshItemSlot()
        {
            foreach (var itemController in ItemControllerUIList)
            {
                itemController.CloseSlotHighlight();
                itemController.RefreshSlotsPrice();
                itemController.RefreshItemIcons();
            }
        }

        public void RefreshSlotsPrice()
        {
            foreach (var itemController in ItemControllerUIList)
            {
                itemController.RefreshSlotsPrice();
            }
        }

        private void ShowTips(string content)
        {
            var tip = LeanPool.Spawn(GameData.Instance.TipUIPrefab, this.transform, false);
            var mousePos = GameData.Instance.UICamera.ScreenToWorldPoint(GameData.Instance.GamePlayerInput.InputPos + 20 * Vector2.up);
            tip.SetPos(mousePos);
            tip.SetContent(content);
        }

        public void ShowAddCoinsDelay(long coins, Vector3 pos, float delay = 0)
        {
            if (delay < 0) throw new ArgumentOutOfRangeException(nameof(delay));
            StartCoroutine(ShowCoinsDelay(coins, pos, delay));
        }

        private void ShowAddCoins(long coins, Vector3 pos)
        {
            var addCoins = LeanPool.Spawn(GameData.Instance.AddCoinsPrefab, this.transform, false);
            addCoins.SetItem(0, coins);
            var screenPos = GameData.Instance.MainCamera.WorldToScreenPoint(pos);
            var uiPos = GameData.Instance.UICamera.ScreenToWorldPoint(screenPos);
            addCoins.SetPos(uiPos);
        }

        public void ShowAddCropsDelay(int itemId, long num, Vector3 pos, float delay = 0)
        {
            if (delay < 0) throw new ArgumentOutOfRangeException(nameof(delay));
            StartCoroutine(ShowCropsDelay(itemId, num, pos, delay));
        }

        private void ShowAddCrops(int itemId, long num, Vector3 pos)
        {
            var addCrops = LeanPool.Spawn(GameData.Instance.AddCropsPrefab, this.transform, false);
            addCrops.SetItem(itemId, num);
            var screenPos = GameData.Instance.MainCamera.WorldToScreenPoint(pos);
            var uiPos = GameData.Instance.UICamera.ScreenToWorldPoint(screenPos);
            addCrops.SetPos(uiPos);
        }

        public void SetItemSlot(bool enable)
        {
            ItemSlotAnimator.SetBool(IsOpen, enable);
        }

        public void OpenDetail()
        {
            SetState(GameUIPlaceState.Idle);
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

        private void ShowPermitCells(CellHold cellHold)
        {
            int addScope = cellHold.CurrentPlaceable.ItemData.CanAddScope
                ? cellHold.Cell.PlaceableData.TotalScope
                : 0;
            _activeCells =
                cellHold.Cell.GetNeighbours(cellHold.CurrentPlaceable.ItemData.Scope + addScope);
            foreach (var cell in GameData.Instance.GameUI._activeCells)
            {
                cell.HexCellArea.SetPermitShow(PermitStatus.Permitted);
            }
        }

        /// <summary>
        /// 进入删除模式
        /// </summary>
        public void OpenDeleteCell()
        {
            SetState(GameUIPlaceState.Delete);
            _current.PlaceStatus = PlaceStatus.None;
            SetItemSlot(false);
            SetMainSocketsEnable(false);
            DeleteModeUI.Open();
        }

        /// <summary>
        /// 退出删除模式
        /// </summary>
        public void ExitDeleteCell()
        {
            SetState(GameUIPlaceState.Idle);
            SetItemSlot(true);
            SetMainSocketsEnable(true);
            DeleteModeUI.Close();
            GameData.Instance.GameManager.IsOnEditMode = false;
        }

        IEnumerator ShowCropsDelay(int itemId, long num, Vector3 pos, float delay)
        {
            yield return new WaitForSeconds(delay);
            ShowAddCrops(itemId, num, pos);
        }

        IEnumerator ShowCoinsDelay(long num, Vector3 pos, float delay)
        {
            yield return new WaitForSeconds(delay);
            ShowAddCoins(num, pos);
        }

        public void SetMainSocketsEnable(bool enable)
        {
            IsMainSocketOn = enable;
            foreach (var socket in MainSockets)
            {
                socket.SetActive(IsMainSocketOn);
            }
        }

        public void MainUISocketTurn()
        {
            SetMainSocketsEnable(!IsMainSocketOn);
        }

        public void OnChooseItem(int index)
        {
            if (index < 5)
            {
                ItemControllerUIList[0].SelectItem(index);
            }
            else if (index < 10)
            {
                ItemControllerUIList[1].SelectItem(index - 5);
            }
        }

        /// <summary>
        /// 拍摄模式，隐藏界面UI
        /// </summary>
        public void EnterPhotoMode()
        {
            Debug.Log("EnterPhotoMode");
            StartCoroutine(EnterPhotoModeCoro());
        }

        IEnumerator EnterPhotoModeCoro()
        {
            yield return new WaitForSeconds(0.1f);
            IsOnPhotoMode = true;
            SetMainSocketsEnable(false);
            SetItemSlot(false);
        }

        /// <summary>
        /// 退出拍摄模式
        /// </summary>
        private void ExitPhotoMode(CellHold arg0)
        {
            if (!IsOnPhotoMode) return;
            Debug.Log("ExitPhotoMode");
            StartCoroutine(ExitPhotoModeCoro());
        }

        IEnumerator ExitPhotoModeCoro()
        {
            yield return new WaitForSeconds(0.1f);
            IsOnPhotoMode = false;
            SetMainSocketsEnable(true);
            SetItemSlot(true);
        }
    }
}