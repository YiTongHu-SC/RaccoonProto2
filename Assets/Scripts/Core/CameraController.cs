using System;
using DG.Tweening;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private bool UseAbsMovePos = true;
        [SerializeField] private bool SpaceHardMove = false;
        private Camera _camera;
        public float CameraScaleSpeed { get; set; }
        public float CameraMaxScale { get; set; }
        public float CameraMinScale { get; set; }

        private bool IsMoveCamera { get; set; }
        private Vector3 MouseMoveOrigin { get; set; }
        public float MoveSpeed;
        private Vector3 CameraOrigin { get; set; }

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void Start()
        {
            CameraOrigin = transform.position;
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

            if (UseAbsMovePos && (Input.GetMouseButtonDown(2) || Input.GetMouseButtonDown(1)))
            {
                MouseMoveOrigin = _camera.ScreenToWorldPoint(Input.mousePosition);
            }

            if (Input.GetMouseButton(2) || Input.GetMouseButton(1))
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

            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (SpaceHardMove)
                {
                    transform.position = CameraOrigin;
                }
                else
                {
                    transform.DOMove(CameraOrigin, 0.8f);
                }
            }
        }
    }
}