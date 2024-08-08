using System;
using System.Collections.Generic;
using Raccoon.Grid;
using Raccoon.Singletons;
using UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Raccoon.Core
{
    public class PlayerInput : InputManager
    {
        [SerializeField] private GameCursor GameCursor;
        [SerializeField] private LayerMask BackLayerMask; // UI
        [SerializeField] private LayerMask CharacterLayerMask; // Charater
        public HexCoordinates CurrentCoord { get; private set; }
        public Vector2 InputPos { get; set; }
        public bool IsSelected { get; set; }
        public bool IsCanceled { get; set; }
        private List<Pawn> _touchedPawns;

        private void Awake()
        {
            _touchedPawns = new List<Pawn>();
        }

        private void Start()
        {
            Cursor.visible = false;
            GameCursor.gameObject.SetActive(true);
            GameCursor.SetStatus(PointerStatus.Pointer);
            GameData.Instance.RegisterInput(this);
            InputPos = Vector2.zero;
        }

        private void OnEnable()
        {
            GameEvent.Instance.TouchCellEvent.EventRaised += UpdateCursor;
        }


        private void OnDisable()
        {
            GameEvent.Instance.TouchCellEvent.EventRaised -= UpdateCursor;
        }

        public void Update()
        {
            Move = Vector2.zero;

#if UNITY_EDITOR
            if (Input.GetKey(KeyCode.U))
            {
                GameData.Instance.GameUI.SetItemSlot(true);
            }

            if (Input.GetKey(KeyCode.I))
            {
                GameData.Instance.GameUI.SetItemSlot(false);
            }

            if (Input.GetKey(KeyCode.W))
            {
                Move += Vector2.up;
            }

            if (Input.GetKey(KeyCode.A))
            {
                Move += Vector2.left;
            }

            if (Input.GetKey(KeyCode.S))
            {
                Move += Vector2.down;
            }

            if (Input.GetKey(KeyCode.D))
            {
                Move += Vector2.right;
            }

            Work = false;
            if (Input.GetKeyDown(KeyCode.E))
            {
                Work = true;
            }
#endif

            // 检查触控操作
            if (Application.isMobilePlatform)
            {
                switch (Input.touchCount)
                {
                    case 0:
                        break;
                    case 1:
                        var touch = Input.GetTouch(0);
                        if (touch.phase == TouchPhase.Began)
                        {
                            InputPos = touch.position;
                        }

                        break;
                }
            }
            else
            {
                InputPos = Input.mousePosition;
            }

            // 检测玩家鼠标交互
            if (GameData.Instance.UICamera != null)
            {
                // 更新鼠标状态
                var mousePos = GameData.Instance.UICamera.ScreenToWorldPoint(InputPos);
                GameCursor.SetPosition(mousePos);
                if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
                {
                    GameCursor.SetPress(true);
                    Cursor.visible = false;
                }

                if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1))
                {
                    GameCursor.SetPress(false);
                }

                // 检查 World Obj
                foreach (var pawn in _touchedPawns)
                {
                    pawn.SetOutline(false);
                }

                _touchedPawns.Clear();

                var worldPos = GameData.Instance.MainCamera.ScreenToWorldPoint(InputPos);
                worldPos.z = 0;
                var findCol = Physics2D.OverlapCircle(worldPos, 1, CharacterLayerMask);
                if (findCol && findCol.gameObject.TryGetComponent(out HitBox hitBox))
                {
                    if (!EventSystem.current.IsPointerOverGameObject())
                    {
                        if (Input.GetMouseButtonDown(0))
                        {
                            hitBox.OnTriggerHitBox();
                            Debug.Log($"touch {findCol.gameObject.name}");
                            return;
                        }
                        else
                        {
                            hitBox.Owner.SetOutline(true);
                            _touchedPawns.Add(hitBox.Owner);
                            return;
                        }
                    }
                }

                // 鼠标地块交互
                Ray inputRay = GameData.Instance.MainCamera.ScreenPointToRay(InputPos);
                if (Physics.Raycast(inputRay, out var hit, RaccoonMath.RayMaxDistance, BackLayerMask.value))
                {
                    // 显示当前Hex
                    // GameEvent.Instance.TouchGroundEvent.RaiseEvent(hit.point);
                    CurrentCoord = HexCoordinates.FromPosition(hit.point);
                    var getCell = GameData.Instance.BuildingDataManager.TryGetCellHold(CurrentCoord, out var cellHold);
                    if (getCell)
                    {
                        GameCursor.SetStatus(PointerStatus.Pointer);
                        if (!EventSystem.current.IsPointerOverGameObject())
                        {
                            GameEvent.Instance.TouchCellEvent.RaiseEvent(cellHold);

                            if (Input.GetMouseButtonDown(0))
                            {
                                // GameEvent.Instance.ClickGroundEvent0.RaiseEvent(hit.point);
                                GameEvent.Instance.ClickCellEvent0.RaiseEvent(cellHold);
                            }
                            else if (Input.GetMouseButtonDown(1))
                            {
                                // GameEvent.Instance.ClickGroundEvent1.RaiseEvent(hit.point);
                                GameEvent.Instance.ClickCellEvent1.RaiseEvent(cellHold);
                            }
                        }
                    }
                }
            }
        }

        private void UpdateCursor(CellHold cellHold)
        {
            if (GameData.Instance.IsOnDetail)
            {
                GameCursor.SetStatus(PointerStatus.Check);
                return;
            }

            // 更新鼠标状态
            if (cellHold.IsHolding)
            {
                switch (GameData.Instance.CurrentPlace)
                {
                    case ItemType.Crop:
                    case ItemType.None:
                        // 非空地块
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
                                                GameCursor.SetStatus(PointerStatus.Grow);
                                                break;
                                        }
                                    }
                                }

                                break;
                            default:
                                GameCursor.SetStatus(PointerStatus.Pointer);
                                break;
                        }

                        break;
                    default:
                        GameCursor.SetStatus(PointerStatus.Pointer);
                        break;
                }
            }
            else
            {
                // 空地块
                switch (cellHold.Cell.HexCellArea.HexCellState)
                {
                    case HexCellState.Locked:
                        // 未解锁
                        switch (GameData.Instance.CurrentPlace)
                        {
                            case ItemType.Building:
                                GameCursor.SetStatus(PointerStatus.Build);
                                break;
                            case ItemType.Land:
                                GameCursor.SetStatus(PointerStatus.Build);
                                break;
                            default:
                                GameCursor.SetStatus(PointerStatus.Pointer);
                                break;
                        }

                        break;
                    case HexCellState.UnLocked:
                        // 已解锁
                        switch (GameData.Instance.CurrentPlace)
                        {
                            case ItemType.Crop:
                                GameCursor.SetStatus(PointerStatus.Plant);
                                break;
                            case ItemType.Building:
                                GameCursor.SetStatus(PointerStatus.Build);
                                break;
                            case ItemType.Land:
                                GameCursor.SetStatus(PointerStatus.Build);
                                break;
                            default:
                                GameCursor.SetStatus(PointerStatus.Pointer);
                                break;
                        }

                        break;
                    case HexCellState.UnLockAble:
                        switch (GameData.Instance.CurrentPlace)
                        {
                            case ItemType.Building:
                                GameCursor.SetStatus(PointerStatus.Build);
                                break;
                            case ItemType.Land:
                                GameCursor.SetStatus(PointerStatus.Build);
                                break;
                            default:
                                GameCursor.SetStatus(PointerStatus.Pointer);
                                break;
                        }

                        break;
                }
            }
        }
    }
}