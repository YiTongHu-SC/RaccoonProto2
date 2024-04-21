using System;
using System.Collections.Generic;
using Lean.Pool;
using Matrix.Tools;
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
        [SerializeField] private RectTransform UISocket;
        public PointerState DebugPointerState;
        private ShowItemInfoUI _showItemInfo;
        private PointerState _currentPointerState;
        private ItemIcon _activeIcon;

        private StateMachine<ShowInfoUI, PointerState, PointerTrans> _stateMachine;

        private void Awake()
        {
            _stateMachine = new StateMachine<ShowInfoUI, PointerState, PointerTrans>(this);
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
                Context.GetOverUI(Context.gameObject, out List<GameObject> results);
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
                Context._activeIcon.ResetHold();
            }

            public override void Reason(float deltaTime = 0)
            {
                if (Input.GetMouseButtonUp(0))
                {
                    Context._stateMachine.PerformTransition(PointerTrans.FreeItem);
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
                Context.GetOverUI(Context.gameObject, out List<GameObject> results);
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