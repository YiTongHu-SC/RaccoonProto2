using System;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Raccoon.Core
{
    public class PlayerInput : InputManager
    {
        [SerializeField] private GameObject CursorObject;
        [SerializeField] private LayerMask BackLayerMask; // UI

        private RectTransform _cursorTransform;
        private Animator _cursorAnimator;
        private static readonly int PressOn = Animator.StringToHash("Press_On");

        private void Awake()
        {
            _cursorTransform = CursorObject.GetComponent<RectTransform>();
            _cursorAnimator = CursorObject.GetComponent<Animator>();
        }

        private void Start()
        {
            Cursor.visible = false;
        }

        public void Update()
        {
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

            Work = false;
            if (Input.GetKeyDown(KeyCode.E))
            {
                Work = true;
            }

            // 检测玩家鼠标交互
            if (Camera.main != null)
            {
                // 更新鼠标状态
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                _cursorTransform.position = mousePos;
                if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
                {
                    _cursorAnimator.SetBool(PressOn, true);
                    Cursor.visible = false;
                }

                if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1))
                {
                    _cursorAnimator.SetBool(PressOn, false);
                }

                // 鼠标地块交互
                Ray inputRay = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(inputRay, out var hit, RaccoonMath.RayMaxDistance, BackLayerMask.value))
                {
                    GameEvent.Instance.TouchGroundEvent.RaiseEvent(hit.point);
                    if (!EventSystem.current.IsPointerOverGameObject() && Input.GetMouseButtonDown(0))
                    {
                        GameEvent.Instance.ClickGroundEvent0.RaiseEvent(hit.point);
                    }
                    else if (Input.GetMouseButtonDown(1))
                    {
                        GameEvent.Instance.ClickGroundEvent1.RaiseEvent(hit.point);
                    }
                }
            }
        }
    }
}