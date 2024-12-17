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

            switch (GameData.Instance.GameManager.CurrentState)
            {
                case GameState.Main:
                    UpdateMainInteractive();
                    break;
                case GameState.Play:
                    UpdateGameInteractive();
                    break;
            }

            UpdatePlayerInteractive();
#if UNITY_EDITOR
            Move = Vector2.zero;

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

            // Play交互
        }

        public void SetGameCursor(GameCursor gameCursor)
        {
            GameCursor = gameCursor;
        }

        private void UpdatePlayerInteractive()
        {
            if (GameData.Instance.GameManager.IsPaused) return;
            if (GameData.Instance.GameManager.IsOnDeleteMode) return;
            // SelectItem
            if (Input.GetKeyDown(KeyCode.Alpha0))
            {
                GameData.Instance.GameUI.OnChooseItem(9);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                GameData.Instance.GameUI.OnChooseItem(0);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                GameData.Instance.GameUI.OnChooseItem(1);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                GameData.Instance.GameUI.OnChooseItem(2);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                GameData.Instance.GameUI.OnChooseItem(3);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                GameData.Instance.GameUI.OnChooseItem(4);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha6))
            {
                GameData.Instance.GameUI.OnChooseItem(5);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha7))
            {
                GameData.Instance.GameUI.OnChooseItem(6);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha8))
            {
                GameData.Instance.GameUI.OnChooseItem(7);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha9))
            {
                GameData.Instance.GameUI.OnChooseItem(8);
            }

            // Page Turn
            if (Input.GetKeyDown(KeyCode.R))
            {
                // Crop Turn Left
                GameData.Instance.GameUI.ItemControllerUIList[0].TurnLeft();
            }
            else if (Input.GetKeyDown(KeyCode.T))
            {
                // Crop Turn Right
                GameData.Instance.GameUI.ItemControllerUIList[0].TurnRight();
            }
            else if (Input.GetKeyDown(KeyCode.U))
            {
                // Building Turn Left
                GameData.Instance.GameUI.ItemControllerUIList[1].TurnLeft();
            }
            else if (Input.GetKeyDown(KeyCode.I))
            {
                // Building Turn Right
                GameData.Instance.GameUI.ItemControllerUIList[1].TurnRight();
            }

            // Change UI
            if (Input.GetKeyDown(KeyCode.C))
            {
                GameData.Instance.GameUI.MainUISocketTurn();
            }
        }

        private void UpdateMainInteractive()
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

        private void UpdateGameInteractive()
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

            if (GameData.Instance.GameManager.IsPaused) return;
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
                        hitBox.OnTriggerHitBox(null);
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
}