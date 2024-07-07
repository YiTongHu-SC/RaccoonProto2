using System;
using DG.Tweening;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private bool UseAbsMovePos = true;
        [SerializeField] private bool SpaceHardMove = false;
        public float ViewBackSpeed = 30;
        private Camera _camera;
        public float CameraScaleSpeed { get; set; }
        public float CameraMaxScale { get; set; }
        public float CameraMinScale { get; set; }

        private bool IsMoveCamera { get; set; }
        private Vector3 MouseMoveOrigin { get; set; }
        public float MoveSpeed;
        private Vector3 CameraOrigin { get; set; }
        private Vector2 _gameViewMinPos;
        private Vector2 _gameViewMaxPos;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _gameViewMinPos = new Vector2();
            _gameViewMaxPos = new Vector2();
        }

        private void Start()
        {
            CameraOrigin = transform.position;
            CameraScaleSpeed = GameConfig.Instance.CameraScaleSpeed;
            CameraMinScale = GameConfig.Instance.CameraMinScale;
            CameraMaxScale = GameConfig.Instance.CameraMaxScale;
            MoveSpeed = GameConfig.Instance.CameraMoveSpeed;
        }

        private void OnEnable()
        {
            GameEvent.Instance.CellUpdateEvent.EventRaised += UpdateGameViewScope;
        }

        private void OnDisable()
        {
            GameEvent.Instance.CellUpdateEvent.EventRaised -= UpdateGameViewScope;
        }

        private void Update()
        {
            float scrollDelta = CameraScaleSpeed * Input.mouseScrollDelta.y;
            if (Mathf.Abs(scrollDelta) > RaccoonMath.Epsilon)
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

            // 限制相机位置
            Vector2 currentPos = transform.position;
            if (currentPos.x < _gameViewMinPos.x)
            {
                currentPos.x = Mathf.MoveTowards(currentPos.x, _gameViewMinPos.x, ViewBackSpeed * Time.deltaTime);
            }

            if (currentPos.x > _gameViewMaxPos.x)
            {
                currentPos.x = Mathf.MoveTowards(currentPos.x, _gameViewMaxPos.x, ViewBackSpeed * Time.deltaTime);
            }

            if (currentPos.y < _gameViewMinPos.y)
            {
                currentPos.y = Mathf.MoveTowards(currentPos.y, _gameViewMinPos.y, ViewBackSpeed * Time.deltaTime);
            }

            if (currentPos.y > _gameViewMaxPos.y)
            {
                currentPos.y = Mathf.MoveTowards(currentPos.y, _gameViewMaxPos.y, ViewBackSpeed * Time.deltaTime);
            }

            transform.position = new Vector3(currentPos.x, currentPos.y, transform.position.z);
        }

        private void UpdateGameViewScope()
        {
            foreach (var cell in GameData.Instance.GameGrid.Cells)
            {
                if (cell.HexCellArea.HexCellState == HexCellState.UnLocked)
                {
                    if (_gameViewMinPos.x > cell.Coord.Position.x)
                    {
                        _gameViewMinPos.x = cell.Coord.Position.x;
                    }

                    if (_gameViewMinPos.y > cell.Coord.Position.y)
                    {
                        _gameViewMinPos.y = cell.Coord.Position.y;
                    }

                    if (_gameViewMaxPos.x < cell.Coord.Position.x)
                    {
                        _gameViewMaxPos.x = cell.Coord.Position.x;
                    }

                    if (_gameViewMaxPos.y < cell.Coord.Position.y)
                    {
                        _gameViewMaxPos.y = cell.Coord.Position.y;
                    }
                }
            }
        }
    }
}