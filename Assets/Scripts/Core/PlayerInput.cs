using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class PlayerInput : InputManager
    {
        [SerializeField] private LayerMask BackLayerMask; // UI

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

            // TODO: 检测鼠标点击，执行工作任务
            if (Camera.main != null)
            {
                Ray inputRay = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(inputRay, out var hit, RaccoonMath.RayMaxDistance, BackLayerMask.value))
                {
                    GameEvent.Instance.TouchGroundEvent.RaiseEvent(hit.point);
                    if (Input.GetMouseButtonDown(0))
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