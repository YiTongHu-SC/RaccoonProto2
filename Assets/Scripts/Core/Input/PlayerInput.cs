using System.Collections;
using System.Collections.Generic;
using Raccoon.Core;
using Raccoon.Grid;
using Raccoon.Singletons;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core.Input
{
    public enum PlayerInputAction
    {
        Select,
        GameDebug,
        Release,
        SecondaryPressDown,
        SecondaryReleaseUp,
        ReturnAction,
        TurnLeftItem1,
        TurnRightItem1,
        TurnLeftItem2,
        TurnRightItem2,
        ChooseItem,
        Zoom,
        CenterMap,
        CloseUI,
        StartMoveMap,
        EndMoveMap,
        MoveMap,
        CancelSelectItem
    }

    public class PlayerInput : InputManager
    {
        [SerializeField] private LayerMask BackLayerMask; // UI
        [SerializeField] private LayerMask HitTriggerMask; // HitBox
        public GameCursor GameCursor { get; private set; }
        public HexCoordinates CurrentCoord { get; private set; }
        public Vector2 InputPos => Adapter.MousePosition; // 指针位置，跨平台
        private List<Pawn> _touchedPawns;
        private Vector2 PointerOffset { get; set; }
        private InputAction MoveActionW { get; set; }
        private InputAction MoveActionA { get; set; }
        private InputAction MoveActionS { get; set; }
        private InputAction MoveActionD { get; set; }
        private IInputHandler Adapter { get; set; }
        private bool IsTriggerSelectMap { get; set; }

        private void Awake()
        {
            _touchedPawns = new List<Pawn>();
            GameData.Instance.RegisterInput(this);
        }

        private void Start()
        {
            Init();
            var defaultMap = InputSystem.actions.FindActionMap("UI");
            MoveActionW = defaultMap.FindAction("MoveW");
            MoveActionA = defaultMap.FindAction("MoveA");
            MoveActionS = defaultMap.FindAction("MoveS");
            MoveActionD = defaultMap.FindAction("MoveD");
            Adapter = InputConfigLoader.LoadPlatformAdapter(Application.platform);
            Adapter.Initialize();
            InputRouter.SetAdapter(Adapter);
            // 注册全局输入
            InputRouter.RegisterAction(PlayerInputAction.Select, OnPlayerSelect);
            InputRouter.RegisterAction(PlayerInputAction.GameDebug, OnGameDebug);
            InputRouter.RegisterAction(PlayerInputAction.Release, OnRelease);
            InputRouter.RegisterAction(PlayerInputAction.SecondaryPressDown, SecondaryPressDownOnPerformed);
            InputRouter.RegisterAction(PlayerInputAction.SecondaryReleaseUp, SecondaryReleaseUpOnPerformed);
            InputRouter.RegisterAction(PlayerInputAction.TurnLeftItem1, LeftItemOnPerformed1);
            InputRouter.RegisterAction(PlayerInputAction.TurnRightItem1, RightItemOnPerformed1);
            InputRouter.RegisterAction(PlayerInputAction.TurnLeftItem2, LeftItemOnPerformed2);
            InputRouter.RegisterAction(PlayerInputAction.TurnRightItem2, RightItemOnPerformed2);
            InputRouter.RegisterAction(PlayerInputAction.ChooseItem, ChooseItemOnPerformed);
            InputRouter.RegisterAction(PlayerInputAction.Zoom, ZoomActionOnPerformed);
            InputRouter.RegisterAction(PlayerInputAction.CenterMap, CenterActionOnPerformed);
            InputRouter.RegisterAction(PlayerInputAction.ReturnAction, ReturnActionOnPerformed);
            InputRouter.RegisterAction(PlayerInputAction.CloseUI, CloseUI);
            InputRouter.RegisterAction(PlayerInputAction.StartMoveMap, StartMoveMap);
            InputRouter.RegisterAction(PlayerInputAction.EndMoveMap, EndMoveMap);
            InputRouter.RegisterAction(PlayerInputAction.MoveMap, MoveMap);
            InputRouter.RegisterAction(PlayerInputAction.CancelSelectItem, CancelSelectItem);
            // 使用扩展方法订阅事件
        }

        private void CancelSelectItem()
        {
            GameEvent.Instance.ClickCellEvent1.RaiseEvent(new CellHold());
        }

        private void MoveMap(Vector2 pos)
        {
            if (GameData.Instance.GameManager.IsPaused) return;
            GameEvent.Instance.UpdateMoveMapEvent.RaiseEvent(pos);
        }

        private void EndMoveMap()
        {
            if (GameData.Instance.GameManager.IsPaused) return;
            GameEvent.Instance.EndMoveMapEvent.RaiseEvent();
            IsTriggerSelectMap = false;
        }

        private void StartMoveMap(Vector2 pos)
        {
            if (GameData.Instance.GameManager.IsPaused) return;
            GameEvent.Instance.StartMoveMapEvent.RaiseEvent(pos);
            IsTriggerSelectMap = true;
        }

        private void CloseUI(InputAction.CallbackContext arg0)
        {
            if (GameData.Instance.GameManager.CurrentState != GameState.Play) return;
            if (GameData.Instance.GameManager.IsPaused) return;
            GameData.Instance.GameUI.SetMainSocketsEnable(!GameData.Instance.GameUI.IsMainSocketOn);
        }

        /// <summary>
        /// 释放事件
        /// </summary>
        /// <param name="ctx"></param>
        private void OnRelease(InputAction.CallbackContext ctx)
        {
#if !PLATFORM_ANDROID || UNITY_EDITOR
            GameCursor.SetPress(false);
#endif
        }

        /// <summary>
        /// toggle GameDebug
        /// </summary>
        /// <param name="ctx"></param>
        private void OnGameDebug(InputAction.CallbackContext ctx)
        {
#if !PLATFORM_ANDROID || UNITY_EDITOR
            GameEvent.Instance.ToggleGameDebugEvent.RaiseEvent();
#endif
        }

        /// <summary>
        /// 处理点击事件
        /// </summary>
        /// <param name="ctx"></param>
        private void OnPlayerSelect(InputAction.CallbackContext ctx)
        {
            Debug.Log("OnPlayerSelect");
            StartCoroutine(DelayPerformPlayerSelect(GameConfig.Instance.TwoFingerDetectDelay));
        }

        IEnumerator DelayPerformPlayerSelect(float delay)
        {
            var timer = 0f;
            while (timer < delay)
            {
                if (IsTriggerSelectMap)
                {
                    yield break;
                }

                timer += Time.deltaTime;
                yield return null;
            }

            if (GameData.Instance.GameManager.CurrentState == GameState.Play)
            {
                OnPerformPlayerSelect();
            }
        }

        private void OnPerformPlayerSelect()
        {
#if !PLATFORM_ANDROID || UNITY_EDITOR
            GameCursor.SetPress(true);
#endif
            // 检测可点击物体
            if (GameData.Instance.GameManager.CurrentState != GameState.Play) return;
            if (GameData.Instance.GameManager.IsPaused) return;
            if (!Camera.main) return;
            UpdateGameInteractive();
            var mousePos = Camera.main.ScreenToWorldPoint(InputPos + PointerOffset);
            mousePos.z = 0;
            var findCol = Physics2D.OverlapCircle(mousePos, RaccoonMath.ClickTriggerRadius, HitTriggerMask);
            if (findCol && findCol.gameObject.TryGetComponent(out HitBox hitBox))
            {
                if (Adapter.CheckIsPointOverUI())
                {
                    Debug.Log("Press UI");
                    return;
                }

                hitBox.OnTriggerHitBox(null);
                GameEvent.Instance.OnPlayPlaceEvent.RaiseEvent(); // 触发点击
            }

            // 鼠标地块交互
            var inputRay = GameData.Instance.MainCamera.ScreenPointToRay(InputPos + PointerOffset);
            if (Physics.Raycast(inputRay, out var hit, RaccoonMath.RayMaxDistance, BackLayerMask.value))
            {
                CurrentCoord = HexCoordinates.FromPosition(hit.point);
                var getCell = GameData.Instance.BuildingDataManager.TryGetCellHold(CurrentCoord, out var cellHold);
                if (getCell)
                {
                    if (Adapter.CheckIsPointOverUI())
                    {
                        Debug.Log("Press UI");
                        return;
                    }

                    GameEvent.Instance.ClickCellEvent0.RaiseEvent(cellHold);
                }
            }
        }


        private void ReturnActionOnPerformed(InputAction.CallbackContext obj)
        {
            if (GameData.Instance.GameManager.CurrentState != GameState.Play) return;
            GameEvent.Instance.EscEvent.RaiseEvent();
        }

        private void CenterActionOnPerformed(InputAction.CallbackContext obj)
        {
            if (GameData.Instance.GameManager.CurrentState != GameState.Play) return;
            GameEvent.Instance.CenteredEvent.RaiseEvent();
        }

        /// <summary>
        /// 缩放 移动端实现双指缩放
        /// </summary>
        /// <param name="delta"></param>
        private void ZoomActionOnPerformed(float delta)
        {
            if (GameData.Instance.GameManager.CurrentState != GameState.Play) return;
            if (Mathf.Abs(delta) < RaccoonMath.Epsilon) return;
            GameEvent.Instance.ZoomEvent.RaiseEvent(delta);
        }

        private void RightItemOnPerformed2(InputAction.CallbackContext obj)
        {
            if (GameData.Instance.GameManager.CurrentState != GameState.Play) return;
            GameData.Instance.GameUI.ItemControllerUIList[1].TurnRight();
        }

        private void LeftItemOnPerformed2(InputAction.CallbackContext obj)
        {
            if (GameData.Instance.GameManager.CurrentState != GameState.Play) return;
            GameData.Instance.GameUI.ItemControllerUIList[1].TurnLeft();
        }

        private void RightItemOnPerformed1(InputAction.CallbackContext obj)
        {
            if (GameData.Instance.GameManager.CurrentState != GameState.Play) return;
            GameData.Instance.GameUI.ItemControllerUIList[0].TurnRight();
        }

        private void LeftItemOnPerformed1(InputAction.CallbackContext obj)
        {
            if (GameData.Instance.GameManager.CurrentState != GameState.Play) return;
            GameData.Instance.GameUI.ItemControllerUIList[0].TurnLeft();
        }

        /// <summary>
        /// 道具栏快捷键 ，数字键 0-9
        /// </summary>
        /// <param name="context"></param>
        private void ChooseItemOnPerformed(InputAction.CallbackContext context)
        {
            // 游戏暂停时，忽略快捷键
            if (GameData.Instance.GameManager.IsPaused) return;
            if (GameData.Instance.GameManager.IsOnEditMode) return;
            var num = context.control.displayName;
            Debug.Log($"ChooseItem:{num}");
            switch (num)
            {
                case "1":
                    GameData.Instance.GameUI.OnChooseItem(0);
                    break;
                case "2":
                    GameData.Instance.GameUI.OnChooseItem(1);
                    break;
                case "3":
                    GameData.Instance.GameUI.OnChooseItem(2);
                    break;
                case "4":
                    GameData.Instance.GameUI.OnChooseItem(3);
                    break;
                case "5":
                    GameData.Instance.GameUI.OnChooseItem(4);
                    break;
                case "6":
                    GameData.Instance.GameUI.OnChooseItem(5);
                    break;
                case "7":
                    GameData.Instance.GameUI.OnChooseItem(6);
                    break;
                case "8":
                    GameData.Instance.GameUI.OnChooseItem(7);
                    break;
                case "9":
                    GameData.Instance.GameUI.OnChooseItem(8);
                    break;
                case "0":
                    GameData.Instance.GameUI.OnChooseItem(9);
                    break;
            }
        }


        private void SecondaryPressDownOnPerformed(InputAction.CallbackContext context)
        {
            Debug.Log("Perform Secondary");
            GameEvent.Instance.PressSecondaryEvent.RaiseEvent();
#if !PLATFORM_ANDROID || UNITY_EDITOR
            GameCursor.SetPress(true);
#endif
            // 地块交互
            if (GameData.Instance.GameManager.CurrentState != GameState.Play) return;
            var inputRay = GameData.Instance.MainCamera.ScreenPointToRay(InputPos + PointerOffset);
            if (Physics.Raycast(inputRay, out var hit, RaccoonMath.RayMaxDistance, BackLayerMask.value))
            {
                CurrentCoord = HexCoordinates.FromPosition(hit.point);
                var getCell = GameData.Instance.BuildingDataManager.TryGetCellHold(CurrentCoord, out var cellHold);
                if (getCell)
                {
                    if (Adapter.CheckIsPointOverUI())
                    {
                        Debug.Log("Press UI");
                        return;
                    }

                    GameEvent.Instance.ClickCellEvent1.RaiseEvent(cellHold);
                }
            }
        }

        private void SecondaryReleaseUpOnPerformed(InputAction.CallbackContext context)
        {
            Debug.Log("Release Secondary");
            GameEvent.Instance.ReleaseSecondaryEvent.RaiseEvent();
#if !PLATFORM_ANDROID || UNITY_EDITOR
            GameCursor.SetPress(false);
#endif
        }


        private void Init()
        {
#if UNITY_STANDALONE // 只有需要指针的平台需要有偏移
            // var offsetUnit = new Vector2(1, -1);
            // PointerOffset = GameConfig.Instance.PointerOffsetScale
            //                 * (Screen.width * Screen.height) * 1e-6f
            //                 * offsetUnit;
# elif (UNITY_ANDROID || Unity_Editor) // 移动端平台 
            PointerOffset = Vector2.zero; // 安卓版本没有指针，OffsetPos为0
#endif
            Cursor.visible = false;
            IsTriggerSelectMap = false;
        }

        public void Update()
        {
            Cursor.visible = false;
            Adapter.Tick(Time.deltaTime);
            UpdateCursorPos();
            switch (GameData.Instance.GameManager.CurrentState)
            {
                case GameState.Play:
                    UpdateGameInteractive();
                    UpdateMapMove();
                    break;
            }
        }

        private void UpdateMapMove()
        {
            if (GameData.Instance.GameManager.IsPaused) return;
            var moveValueW = MoveActionW.ReadValue<float>();
            if (moveValueW > 0.5f)
            {
                GameEvent.Instance.MoveEventW.RaiseEvent();
            }

            var moveValueA = MoveActionA.ReadValue<float>();
            if (moveValueA > 0.5f)
            {
                GameEvent.Instance.MoveEventA.RaiseEvent();
            }

            var moveValueS = MoveActionS.ReadValue<float>();
            if (moveValueS > 0.5f)
            {
                GameEvent.Instance.MoveEventS.RaiseEvent();
            }

            var moveValueD = MoveActionD.ReadValue<float>();
            if (moveValueD > 0.5f)
            {
                GameEvent.Instance.MoveEventD.RaiseEvent();
            }
        }

        private void UpdateCursorPos()
        {
#if !PLATFORM_ANDROID || UNITY_EDITOR
            if (!Camera.main) return;
            if (!GameCursor) return;
            Vector3 mousePos;
            switch (GameData.Instance.GameManager.CurrentState)
            {
                case GameState.Main:
                    mousePos = Camera.main.ScreenToWorldPoint(InputPos + PointerOffset);
                    GameCursor.UpdatePosition(mousePos); // 鼠标指针跟随
                    break;
                case GameState.Play:
                    mousePos = GameData.Instance.UICamera.ScreenToWorldPoint(InputPos + PointerOffset);
                    GameCursor.UpdatePosition(mousePos); // 鼠标指针跟随
                    break;
            }
#endif
        }

        public void SetGameCursor(GameCursor gameCursor)
        {
            GameCursor = gameCursor;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            gameCursor.gameObject.SetActive(false);
#endif
        }

        /// <summary>
        /// 游戏界面交互
        /// </summary>
        private void UpdateGameInteractive()
        {
            if (GameData.Instance.GameManager.IsPaused) return;
            //// 显示物体描边
            // 先清除上次的描边
            foreach (var pawn in _touchedPawns)
            {
                pawn.SetOutline(false);
            }

            _touchedPawns.Clear();
            if (!Camera.main) return;
            var mousePos = Camera.main.ScreenToWorldPoint(InputPos + PointerOffset);
            mousePos.z = 0;
            var findCol = Physics2D.OverlapCircle(mousePos, RaccoonMath.ClickTriggerRadius, HitTriggerMask);
            if (findCol && findCol.gameObject.TryGetComponent(out HitBox hitBox))
            {
                if (Adapter.CheckIsPointOverUI())
                {
                    Debug.Log("Press UI");
                    return;
                }

                hitBox.Owner.SetOutline(true); // 显示描边
                _touchedPawns.Add(hitBox.Owner); // 记录物体，下一帧如果没有点击，则清除描边
            }

            // 鼠标地块交互
            var inputRay = GameData.Instance.MainCamera.ScreenPointToRay(InputPos + PointerOffset);
            if (Physics.Raycast(inputRay, out var hit, RaccoonMath.RayMaxDistance, BackLayerMask.value))
            {
                CurrentCoord = HexCoordinates.FromPosition(hit.point);
                var getCell = GameData.Instance.BuildingDataManager.TryGetCellHold(CurrentCoord, out var cellHold);
                if (getCell)
                {
                    if (Adapter.CheckIsPointOverUI())
                    {
                        Debug.Log("Press UI");
                        return;
                    }

                    GameEvent.Instance.TouchCellEvent.RaiseEvent(cellHold);
                }
            }
        }
    }
}