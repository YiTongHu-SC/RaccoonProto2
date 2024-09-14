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
        // [SerializeField] private GameCursor GameCursor;
        [SerializeField] private LayerMask BackLayerMask; // UI
        [SerializeField] private LayerMask HitTriggerMask; // HitBox
        public GameCursor GameCursor { get; private set; }
        public HexCoordinates CurrentCoord { get; private set; }
        public Vector2 InputPos { get; set; }
        private List<Pawn> _touchedPawns;
        private Vector2 PointerOffset { get; set; }

        private void Awake()
        {
            _touchedPawns = new List<Pawn>();
            GameData.Instance.RegisterInput(this);
        }

        private void Start()
        {
            InputPos = Vector2.zero;
            var offsetUnit = new Vector2(1, -1);
            PointerOffset = GameConfig.Instance.PointerOffsetScale
                            * (Screen.width * Screen.height) * 1e-6f
                            * offsetUnit;
            Cursor.visible = false;
        }

        public void Update()
        {
            Cursor.visible = false;
#if UNITY_EDITOR
            Move = Vector2.zero;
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

            MainTrigger = false;
            if (Input.GetKeyDown(KeyCode.E))
            {
                MainTrigger = true;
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

            // 主界面交互
            if (GameData.Instance.GameManager.CurrentState == GameState.Main)
            {
                if (Camera.main != null)
                {
                    var mousePos = Camera.main.ScreenToWorldPoint(InputPos + PointerOffset);
                    GameCursor.UpdatePosition(mousePos);
                    if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
                    {
                        GameCursor.SetPress(true);
                    }

                    if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1))
                    {
                        GameCursor.SetPress(false);
                    }
                }
            }

            // Play交互
            if (GameData.Instance.GameManager.CurrentState == GameState.Play)
            {
                // 更新鼠标状态
                var mousePos = GameData.Instance.UICamera.ScreenToWorldPoint(InputPos + PointerOffset);
                GameCursor.UpdatePosition(mousePos);
                if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
                {
                    GameCursor.SetPress(true);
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
                var findCol = Physics2D.OverlapCircle(worldPos, RaccoonMath.ClickTriggerRadius, HitTriggerMask);
                if (findCol && findCol.gameObject.TryGetComponent(out HitBox hitBox))
                {
                    if (!EventSystem.current.IsPointerOverGameObject())
                    {
                        hitBox.Owner.SetOutline(true);
                        _touchedPawns.Add(hitBox.Owner);
                        if (Input.GetMouseButtonDown(0))
                        {
                            hitBox.OnTriggerHitBox();
                            GameEvent.Instance.OnPlayPlaceEvent.RaiseEvent(); // TODO: 点击音效，点鸭子
                            return;
                        }
                    }
                }

                // 鼠标地块交互
                Ray inputRay = GameData.Instance.MainCamera.ScreenPointToRay(InputPos);
                if (Physics.Raycast(inputRay, out var hit, RaccoonMath.RayMaxDistance, BackLayerMask.value))
                {
                    CurrentCoord = HexCoordinates.FromPosition(hit.point);
                    var getCell = GameData.Instance.BuildingDataManager.TryGetCellHold(CurrentCoord, out var cellHold);
                    if (getCell)
                    {
                        // GameCursor.SetStatus(PointerStatus.Pointer);
                        if (!EventSystem.current.IsPointerOverGameObject())
                        {
                            GameEvent.Instance.TouchCellEvent.RaiseEvent(cellHold);

                            if (Input.GetMouseButtonDown(0))
                            {
                                GameEvent.Instance.ClickCellEvent0.RaiseEvent(cellHold);
                            }
                            else if (Input.GetMouseButtonDown(1))
                            {
                                GameEvent.Instance.ClickCellEvent1.RaiseEvent(cellHold);
                            }
                        }
                    }
                }
            }
        }

        public void SetGameCursor(GameCursor gameCursor)
        {
            GameCursor = gameCursor;
        }
    }
}