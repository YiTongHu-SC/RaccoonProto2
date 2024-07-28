using System.Collections.Generic;
using DG.Tweening;
using FullscreenEditor;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Raccoon.Core
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private bool UseAbsMovePos = true;
        [SerializeField] private bool SpaceHardMove = false;
        [SerializeField] public Camera UICamera;
        [SerializeField] public Camera MainCamera;
        public float ViewBackSpeed = 30;
        public float CameraScaleSpeed { get; set; }
        public float CameraMaxScale { get; set; }
        public float CameraMinScale { get; set; }

        private bool IsMoveCamera { get; set; }
        private Vector3 MouseMoveOrigin { get; set; }
        public float MoveSpeed;
        private Vector3 CameraOrigin { get; set; }
        public Vector2 GameViewMinPos;
        public Vector2 GameViewMaxPos;
        public Volume GamePostProcessingVolume;
        private VolumeProfile _volumeProfile;
        private float TimeProcess => GameData.Instance.GameManager.TimeProgress;

        private void Awake()
        {
            GameViewMinPos = new Vector2();
            GameViewMaxPos = new Vector2();
        }

        private void Start()
        {
            CameraOrigin = transform.position;
            CameraScaleSpeed = GameConfig.Instance.CameraScaleSpeed;
            CameraMinScale = GameConfig.Instance.CameraMinScale;
            CameraMaxScale = GameConfig.Instance.CameraMaxScale;
            MoveSpeed = GameConfig.Instance.CameraMoveSpeed;
            GameData.Instance.RegisterCamera(this);
            MainCamera.orthographicSize = GameConfig.Instance.CameraInitScale;
            UICamera.orthographicSize = GameConfig.Instance.CameraInitScale;
            _volumeProfile = GamePostProcessingVolume.profile;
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
            // 鼠标控制
            float scrollDelta = CameraScaleSpeed * Input.mouseScrollDelta.y;
            if (Mathf.Abs(scrollDelta) > RaccoonMath.Epsilon)
            {
                MainCamera.orthographicSize += scrollDelta;
                MainCamera.orthographicSize =
                    Mathf.Clamp(MainCamera.orthographicSize, CameraMinScale, CameraMaxScale);
            }

            if (UseAbsMovePos && (Input.GetMouseButtonDown(2) || Input.GetMouseButtonDown(1)))
            {
                MouseMoveOrigin = MainCamera.ScreenToWorldPoint(Input.mousePosition);
            }

            if (Input.GetMouseButton(2) || Input.GetMouseButton(1))
            {
                if (UseAbsMovePos)
                {
                    var mouseTarget = MainCamera.ScreenToWorldPoint(Input.mousePosition);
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
            if (currentPos.x < GameViewMinPos.x)
            {
                currentPos.x = Mathf.MoveTowards(currentPos.x, GameViewMinPos.x, ViewBackSpeed * Time.deltaTime);
            }

            if (currentPos.x > GameViewMaxPos.x)
            {
                currentPos.x = Mathf.MoveTowards(currentPos.x, GameViewMaxPos.x, ViewBackSpeed * Time.deltaTime);
            }

            if (currentPos.y < GameViewMinPos.y)
            {
                currentPos.y = Mathf.MoveTowards(currentPos.y, GameViewMinPos.y, ViewBackSpeed * Time.deltaTime);
            }

            if (currentPos.y > GameViewMaxPos.y)
            {
                currentPos.y = Mathf.MoveTowards(currentPos.y, GameViewMaxPos.y, ViewBackSpeed * Time.deltaTime);
            }

            transform.position = new Vector3(currentPos.x, currentPos.y, transform.position.z);

            // PostProcessing 天气效果
            // UpdateDayTimePostProcessing();
        }

        public void SetVignette(float val)
        {
            if (_volumeProfile.TryGet(out Vignette vignette))
            {
                vignette.intensity.value = val;
            }
        }

        private void UpdateGameViewScope()
        {
            foreach (var cell in GameData.Instance.GameGrid.Cells)
            {
                if (cell.HexCellArea.HexCellState == HexCellState.UnLocked)
                {
                    if (GameViewMinPos.x > cell.Coord.Position.x)
                    {
                        GameViewMinPos.x = cell.Coord.Position.x;
                    }

                    if (GameViewMinPos.y > cell.Coord.Position.y)
                    {
                        GameViewMinPos.y = cell.Coord.Position.y;
                    }

                    if (GameViewMaxPos.x < cell.Coord.Position.x)
                    {
                        GameViewMaxPos.x = cell.Coord.Position.x;
                    }

                    if (GameViewMaxPos.y < cell.Coord.Position.y)
                    {
                        GameViewMaxPos.y = cell.Coord.Position.y;
                    }
                }
            }
        }
    }
}