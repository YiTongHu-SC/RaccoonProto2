using System;
using System.Collections.Generic;
using Lean.Pool;
using Matrix.Tools;
using Raccoon;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    public enum PointerState
    {
        Free,
        Hover,
        Hold
    }

    public enum PointerTrans
    {
        HoverItem,
        HoldItem,
        FreeItem
    }

    public class ShowInfoUI : MonoBehaviour
    {
        [SerializeField] private GameObject RaycastSocket;
        [SerializeField] private RectTransform UISocket;
        public PointerState DebugPointerState;
        private ShowItemInfoUI _showItemInfo;
        private PointerState _currentPointerState;
        private ItemIcon _activeIcon;
        private StateMachine<ShowInfoUI, PointerState, PointerTrans> _stateMachine;
        private PackUI PackUI { get; set; }
        private ItemSlotUI CheckSlot { get; set; }
        private ItemIcon CheckIcon { get; set; }

        private void Awake()
        {
            _stateMachine = new StateMachine<ShowInfoUI, PointerState, PointerTrans>(this);
            PackUI = GetComponentInChildren<PackUI>();
        }

        private void Start()
        {
            _currentPointerState = PointerState.Free;
            var freeState = new FreeState(PointerState.Free);
            var hoverState = new HoverState(PointerState.Hover);
            var holdState = new HoldState(PointerState.Hold);
            freeState.AddTransition(PointerTrans.HoverItem, PointerState.Hover);
            freeState.AddTransition(PointerTrans.HoldItem, PointerState.Hold);
            hoverState.AddTransition(PointerTrans.FreeItem, PointerState.Free);
            hoverState.AddTransition(PointerTrans.HoldItem, PointerState.Hold);
            holdState.AddTransition(PointerTrans.FreeItem, PointerState.Free);
            _stateMachine.AddState(freeState);
            _stateMachine.AddState(hoverState);
            _stateMachine.AddState(holdState);
            _stateMachine.SetCurrent(PointerState.Free);
        }

        private void Update()
        {
            _stateMachine.Tick(Time.deltaTime);
            DebugPointerState = _stateMachine.CurrentStateID;
        }

        /// <summary>
        /// 获取鼠标停留处UI,canvas必须有GraphicRaycaster
        /// </summary>
        /// <param name="canvas"></param>
        /// <param name="res"></param>
        /// <returns></returns>
        private void GetOverUI(GameObject canvas, out List<GameObject> res)
        {
            res = new List<GameObject>();
            PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
            pointerEventData.position = Input.mousePosition;
            GraphicRaycaster gr = canvas.GetComponent<GraphicRaycaster>();
            List<RaycastResult> results = new List<RaycastResult>();
            gr.Raycast(pointerEventData, results);
            foreach (var result in results)
            {
                res.Add(result.gameObject);
            }
        }

        public void SetActiveIcon(ItemIcon icon)
        {
            _activeIcon = icon;
            GameData.Instance.CurrentPointerItem = icon.ItemData;
        }

        private class FreeState : FsmState<ShowInfoUI, PointerState, PointerTrans>
        {
            public FreeState(PointerState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
            }

            public override void Exit()
            {
            }

            public override void Reason(float deltaTime = 0)
            {
                var findIcon = false;
                Context.GetOverUI(Context.RaycastSocket, out List<GameObject> results);
                foreach (var res in results)
                {
                    if (res.TryGetComponent(out ItemIcon icon))
                    {
                        findIcon = true;
                        Context.SetActiveIcon(icon);
                        break;
                    }
                }

                if (findIcon)
                {
                    Context._stateMachine.PerformTransition(Input.GetMouseButtonDown(0)
                        ? PointerTrans.HoldItem
                        : PointerTrans.HoverItem);
                }
            }

            public override void Act(float deltaTime = 0)
            {
            }
        }

        private class HoldState : FsmState<ShowInfoUI, PointerState, PointerTrans>
        {
            public HoldState(PointerState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                Context._activeIcon.SetHold();
            }

            public override void Exit()
            {
            }

            public override void Reason(float deltaTime = 0)
            {
                if (Input.GetMouseButtonUp(0))
                {
                    var findIcon = false;
                    var findSlot = false;
                    Context.GetOverUI(Context.RaycastSocket, out List<GameObject> results);
                    foreach (var res in results)
                    {
                        if (!findIcon && res.TryGetComponent(out ItemIcon icon))
                        {
                            if (icon != Context._activeIcon)
                            {
                                Context.CheckIcon = icon;
                                findIcon = true;
                            }
                        }

                        if (!findSlot && res.TryGetComponent(out ItemSlotUI slot))
                        {
                            Context.CheckSlot = slot;
                            findSlot = true;
                        }
                    }

                    // 检测松开状态
                    // 1 - 空状态 ， Free
                    // 2 - 有槽位，无物品Icon 放入slot
                    // 3 - 有槽位，有物品Icon 交换Icon 或者 Num+1
                    if (!findSlot && !findIcon)
                    {
                        Context._activeIcon.ResetPosition();
                        Context._stateMachine.PerformTransition(PointerTrans.FreeItem);
                    }
                    else if (findSlot && !findIcon)
                    {
                        // 放入slot
                        var num = Context._activeIcon.CurrentSlot.ItemSlot.Num;
                        var itemId = Context._activeIcon.ItemData.ItemID;
                        GameData.Instance.RemoveItem(Context._activeIcon.CurrentSlot.SlotID);
                        Context.PackUI.RemoveIcon(Context._activeIcon.CurrentSlot.SlotID);
                        LeanPool.Despawn(Context._activeIcon);
                        GameData.Instance.AddItem(Context.CheckSlot.SlotID, GameData.Instance.GetItemData(itemId), num);
                        var newIcon = Context.PackUI.SpawnItemIcon();
                        newIcon.Init(GameData.Instance.GetSlotData(Context.CheckSlot.SlotID), Context.CheckSlot);
                        Context.PackUI.AddIcon(newIcon);
                        Context._stateMachine.PerformTransition(PointerTrans.FreeItem);
                    }
                    else if (findSlot && findIcon)
                    {
                        // 交换Icon 或者 Num+1

                        var targetSlotId = Context.CheckIcon.CurrentSlot.SlotID;
                        var targetNum = Context.CheckIcon.CurrentSlot.ItemSlot.Num;
                        var originSlotId = Context._activeIcon.CurrentSlot.SlotID;
                        var originNum = Context._activeIcon.CurrentSlot.ItemSlot.Num;
                        if (!Context.CheckIcon.ItemData.StackAble ||
                            Context.CheckIcon.ItemData.ItemID != Context._activeIcon.ItemData.ItemID)
                        {
                            // 取出
                            GameData.Instance.RemoveItem(originSlotId);
                            Context.PackUI.RemoveIcon(originSlotId);
                            Context.CheckIcon.SetSlot(Context.PackUI.GetSlot(originSlotId));
                            Context.CheckIcon.ResetPosition();
                            GameData.Instance.AddItem(originSlotId, Context.CheckIcon.ItemData, targetNum);
                            Context.PackUI.AddIcon(Context.CheckIcon);
                            // 放入
                            GameData.Instance.RemoveItem(targetSlotId);
                            Context.PackUI.RemoveIcon(targetSlotId);
                            Context._activeIcon.SetSlot(Context.PackUI.GetSlot(targetSlotId));
                            Context._activeIcon.ResetPosition();
                            GameData.Instance.AddItem(targetSlotId, Context._activeIcon.ItemData, originNum);
                            Context.PackUI.AddIcon(Context._activeIcon);
                            Context._stateMachine.PerformTransition(PointerTrans.FreeItem);
                        }
                    }
                }
            }

            public override void Act(float deltaTime = 0)
            {
                Context._activeIcon.SetPos(Input.mousePosition);
            }
        }

        private class HoverState : FsmState<ShowInfoUI, PointerState, PointerTrans>
        {
            public HoverState(PointerState stateId) : base(stateId)
            {
            }

            public override void Enter()
            {
                Context._showItemInfo = LeanPool.Spawn(GameData.Instance.ShowItemInfoGo, Context.UISocket);
                Context._showItemInfo.SetInfo(GameData.Instance.CurrentPointerItem);
                Debug.Log("PointerEnterItem");
            }

            public override void Exit()
            {
                LeanPool.Despawn(Context._showItemInfo);
                Debug.Log("PointerExitItem");
            }

            public override void Reason(float deltaTime = 0)
            {
                var findIcon = false;
                Context.GetOverUI(Context.RaycastSocket, out List<GameObject> results);
                foreach (var res in results)
                {
                    if (res.TryGetComponent(out ItemIcon icon))
                    {
                        findIcon = true;
                        Context.SetActiveIcon(icon);
                        break;
                    }
                }

                if (findIcon)
                {
                    if (Input.GetMouseButtonDown(0))
                    {
                        Context._stateMachine.PerformTransition(PointerTrans.HoldItem);
                    }
                }
                else
                {
                    Context._stateMachine.PerformTransition(PointerTrans.FreeItem);
                }
            }

            public override void Act(float deltaTime = 0)
            {
                Context._showItemInfo.SetPos(Input.mousePosition);
            }
        }
    }
}