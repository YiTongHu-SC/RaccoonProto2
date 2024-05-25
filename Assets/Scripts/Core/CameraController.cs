using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private bool UseAbsMovePos = true;
        private Camera _camera;
        public float CameraScaleSpeed { get; set; }
        public float CameraMaxScale { get; set; }
        public float CameraMinScale { get; set; }

        private bool IsMoveCamera { get; set; }
        private Vector3 MouseMoveOrigin { get; set; }
        public float MoveSpeed;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void Start()
        {
            CameraScaleSpeed = GameConfig.Instance.CameraScaleSpeed;
            CameraMinScale = GameConfig.Instance.CameraMinScale;
            CameraMaxScale = GameConfig.Instance.CameraMaxScale;
            MoveSpeed = GameConfig.Instance.CameraMoveSpeed;
        }

        private void Update()
        {
            float scrollDelta = CameraScaleSpeed * Input.mouseScrollDelta.y;
            if (Mathf.Abs(scrollDelta) > GameConfig.Instance.Epsilon)
            {
                _camera.orthographicSize += scrollDelta;
                _camera.orthographicSize = Mathf.Clamp(_camera.orthographicSize, CameraMinScale, CameraMaxScale);
            }

            if (Input.GetMouseButtonDown(2))
            {
                MouseMoveOrigin = _camera.ScreenToWorldPoint(Input.mousePosition);
            }

            if (Input.GetMouseButton(2))
            {
                if (UseAbsMovePos)
                {
                    var mouseTarget = _camera.ScreenToWorldPoint(Input.mousePosition);
                    transform.position += (MouseMoveOrigin - mouseTarget) * (MoveSpeed * Time.deltaTime);
                }
                else
                {
                    var moveX = -Input.GetAxis("Mouse X") * MoveSpeed * Time.deltaTime;
                    var moveY = -Input.GetAxis("Mouse Y") * MoveSpeed * Time.deltaTime;
                    transform.position += moveX * Vector3.right + moveY * Vector3.up;
                }
            }
        }
    }
}