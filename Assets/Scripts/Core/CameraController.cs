using DG.Tweening;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Raccoon.Core
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private bool SpaceHardMove = false;
        [SerializeField] public Camera UICamera;
        [SerializeField] public Camera MainCamera;
        public float ViewBackSpeed = 30;
        public float CameraScaleSpeed { get; set; }
        public float CameraMaxScale { get; set; }
        public float CameraMinScale { get; set; }

        private Vector3 MouseMoveOrigin { get; set; }
        public float CameraMoveSpeed0;
        public float CameraMoveSpeed1;
        private Vector3 CameraOrigin { get; set; }

        private Vector2 _gameViewMinPosSoft;
        private Vector2 _gameViewMaxPosSoft;
        public Vector2 GameViewMinPosHard;
        public Vector2 GameViewMaxPosHard;
        public Vector2 GameViewMinPosHardGlobal;
        public Vector2 GameViewMaxPosHardGlobal;
        public Volume GamePostProcessingVolume;
        private VolumeProfile _volumeProfile;
        private bool IsMoveMap { get; set; }

        private float CameraSize
        {
            get => MainCamera.orthographicSize;
            set => MainCamera.orthographicSize = value;
        }

        private void Awake()
        {
            _gameViewMinPosSoft = new Vector2();
            _gameViewMaxPosSoft = new Vector2();
            GameViewMinPosHard = new Vector2(0, 0);
            GameViewMaxPosHard = new Vector2(0, 0);
        }

        private void Start()
        {
            IsMoveMap = false;
            CameraOrigin = transform.position;
            CameraScaleSpeed = GameConfig.Instance.CameraScaleSpeed;
            CameraMinScale = GameConfig.Instance.CameraMinScale;
            CameraMaxScale = GameConfig.Instance.CameraMaxScale;
            CameraMoveSpeed0 = GameConfig.Instance.CameraMoveSpeed;
            CameraMoveSpeed1 = GameConfig.Instance.CameraMoveSpeed1;
            GameData.Instance.RegisterCamera(this);
            MainCamera.orthographicSize = GameConfig.Instance.CameraInitScale;
            UICamera.orthographicSize = GameConfig.Instance.CameraInitScale;
            _volumeProfile = GamePostProcessingVolume.profile;
        }

        private void CameraMainStart()
        {
            MainCamera.orthographicSize = GameConfig.Instance.CameraMaxScale;
            DOTween.To(() => MainCamera.orthographicSize, (val) => MainCamera.orthographicSize = val,
                GameConfig.Instance.CameraMinScale, GameConfig.Instance.EnterPlayDuration);
        }

        private void OnEnable()
        {
            GameEvent.Instance.CellUpdateEvent.EventRaised += UpdateGameViewScope;
            GameEvent.Instance.OnPlayStartEvent.EventRaised += CameraMainStart;
            GameEvent.Instance.ZoomEvent.EventRaised += Zoom;
            GameEvent.Instance.MoveEventW.EventRaised += OnMoveW;
            GameEvent.Instance.MoveEventA.EventRaised += OnMoveA;
            GameEvent.Instance.MoveEventS.EventRaised += OnMoveS;
            GameEvent.Instance.MoveEventD.EventRaised += OnMoveD;
            GameEvent.Instance.CenteredEvent.EventRaised += OnCenter;
            GameEvent.Instance.StartMoveMapEvent.EventRaised += StartMoveMap;
            GameEvent.Instance.EndMoveMapEvent.EventRaised += EndMoveMap;
            GameEvent.Instance.UpdateMoveMapEvent.EventRaised += UpdateMoveMap;
        }


        private void OnDisable()
        {
            GameEvent.Instance.CellUpdateEvent.EventRaised -= UpdateGameViewScope;
            GameEvent.Instance.OnPlayStartEvent.EventRaised -= CameraMainStart;
            GameEvent.Instance.ZoomEvent.EventRaised -= Zoom;
            GameEvent.Instance.MoveEventW.EventRaised -= OnMoveW;
            GameEvent.Instance.MoveEventA.EventRaised -= OnMoveA;
            GameEvent.Instance.MoveEventS.EventRaised -= OnMoveS;
            GameEvent.Instance.MoveEventD.EventRaised -= OnMoveD;
            GameEvent.Instance.CenteredEvent.EventRaised -= OnCenter;
            GameEvent.Instance.StartMoveMapEvent.EventRaised -= StartMoveMap;
            GameEvent.Instance.EndMoveMapEvent.EventRaised -= EndMoveMap;
            GameEvent.Instance.UpdateMoveMapEvent.EventRaised -= UpdateMoveMap;
        }

        private void UpdateMoveMap(Vector2 pos)
        {
            if (GameData.Instance.GameManager.IsPaused) return;
            // 移动地图
            if (IsMoveMap)
            {
                var mouseTarget = MainCamera.ScreenToWorldPoint(GameData.Instance.GamePlayerInput.InputPos);
                transform.position += (MouseMoveOrigin - mouseTarget) * (CameraMoveSpeed0 * Time.deltaTime);
            }
        }

        private void StartMoveMap(Vector2 pos)
        {
            IsMoveMap = true;
            MouseMoveOrigin = MainCamera.ScreenToWorldPoint(pos);
        }

        private void EndMoveMap()
        {
            IsMoveMap = false;
        }

        private void OnCenter()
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

        private void OnMoveW()
        {
            Debug.Log("OnMoveW");
            transform.position += Time.deltaTime * CameraMoveSpeed1 * Vector3.up;
        }

        private void OnMoveA()
        {
            Debug.Log("OnMoveA");
            transform.position += Time.deltaTime * CameraMoveSpeed1 * Vector3.left;
        }

        private void OnMoveS()
        {
            Debug.Log("OnMoveS");
            transform.position += Time.deltaTime * CameraMoveSpeed1 * Vector3.down;
        }

        private void OnMoveD()
        {
            Debug.Log("OnMoveD");
            transform.position += Time.deltaTime * CameraMoveSpeed1 * Vector3.right;
        }

        /// <summary>
        /// 相机缩放
        /// </summary>
        /// <param name="delta"></param>
        private void Zoom(float delta)
        {
            if (GameData.Instance.GameManager.IsPaused) return;
            float scrollDelta = CameraScaleSpeed * delta;
            if (Mathf.Abs(scrollDelta) > RaccoonMath.Epsilon)
            {
                MainCamera.orthographicSize += scrollDelta;
                MainCamera.orthographicSize =
                    Mathf.Clamp(MainCamera.orthographicSize, CameraMinScale, CameraMaxScale);
            }
        }

        private void Update()
        {
            if (GameData.Instance.GameManager.IsPaused) return;
            // 相机位置限制
            // camera position restriction
            // soft restriction
            Vector2 currentPos = transform.position;
            if (currentPos.x < _gameViewMinPosSoft.x)
            {
                currentPos.x = Mathf.MoveTowards(currentPos.x, _gameViewMinPosSoft.x, ViewBackSpeed * Time.deltaTime);
            }

            if (currentPos.x > _gameViewMaxPosSoft.x)
            {
                currentPos.x = Mathf.MoveTowards(currentPos.x, _gameViewMaxPosSoft.x, ViewBackSpeed * Time.deltaTime);
            }

            if (currentPos.y < _gameViewMinPosSoft.y)
            {
                currentPos.y = Mathf.MoveTowards(currentPos.y, _gameViewMinPosSoft.y, ViewBackSpeed * Time.deltaTime);
            }

            if (currentPos.y > _gameViewMaxPosSoft.y)
            {
                currentPos.y = Mathf.MoveTowards(currentPos.y, _gameViewMaxPosSoft.y, ViewBackSpeed * Time.deltaTime);
            }

            // hard restriction
            currentPos.x = Mathf.Max(currentPos.x, GameViewMinPosHard.x);
            currentPos.y = Mathf.Max(currentPos.y, GameViewMinPosHard.y);
            currentPos.x = Mathf.Min(currentPos.x, GameViewMaxPosHard.x);
            currentPos.y = Mathf.Min(currentPos.y, GameViewMaxPosHard.y);
            // hard restriction Global
            currentPos.x = Mathf.Max(currentPos.x, GameViewMinPosHardGlobal.x);
            currentPos.y = Mathf.Max(currentPos.y, GameViewMinPosHardGlobal.y);
            currentPos.x = Mathf.Min(currentPos.x, GameViewMaxPosHardGlobal.x);
            currentPos.y = Mathf.Min(currentPos.y, GameViewMaxPosHardGlobal.y);

            transform.position = new Vector3(currentPos.x, currentPos.y, transform.position.z);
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
                    if (_gameViewMinPosSoft.x > cell.Coord.Position.x)
                    {
                        _gameViewMinPosSoft.x = cell.Coord.Position.x;
                    }

                    if (_gameViewMinPosSoft.y > cell.Coord.Position.y)
                    {
                        _gameViewMinPosSoft.y = cell.Coord.Position.y;
                    }

                    if (_gameViewMaxPosSoft.x < cell.Coord.Position.x)
                    {
                        _gameViewMaxPosSoft.x = cell.Coord.Position.x;
                    }

                    if (_gameViewMaxPosSoft.y < cell.Coord.Position.y)
                    {
                        _gameViewMaxPosSoft.y = cell.Coord.Position.y;
                    }
                }

                if (GameViewMinPosHardGlobal.x > cell.Coord.Position.x)
                {
                    GameViewMinPosHardGlobal.x = cell.Coord.Position.x;
                }

                if (GameViewMinPosHardGlobal.y > cell.Coord.Position.y)
                {
                    GameViewMinPosHardGlobal.y = cell.Coord.Position.y;
                }

                if (GameViewMaxPosHardGlobal.x < cell.Coord.Position.x)
                {
                    GameViewMaxPosHardGlobal.x = cell.Coord.Position.x;
                }

                if (GameViewMaxPosHardGlobal.y < cell.Coord.Position.y)
                {
                    GameViewMaxPosHardGlobal.y = cell.Coord.Position.y;
                }
            }

            GameViewMinPosHard = _gameViewMinPosSoft - GameConfig.Instance.CameraRestriction * Vector2.one;
            GameViewMaxPosHard = _gameViewMaxPosSoft + GameConfig.Instance.CameraRestriction * Vector2.one;
            GameViewMinPosHardGlobal += GameConfig.Instance.CameraRestrictionGlobal * Vector2.one;
            GameViewMaxPosHardGlobal -= GameConfig.Instance.CameraRestrictionGlobal * Vector2.one;
        }
    }
}