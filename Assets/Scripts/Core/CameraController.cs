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
        [SerializeField] private bool UseAbsMovePos = true;
        [SerializeField] private bool SpaceHardMove = false;
        [SerializeField] public Camera UICamera;
        [SerializeField] public Camera MainCamera;
        public float ViewBackSpeed = 30;
        public float CameraScaleSpeed { get; set; }
        public float CameraMaxScale { get; set; }
        public float CameraMinScale { get; set; }

        private Vector3 MouseMoveOrigin { get; set; }
        public float MoveSpeed;
        private Vector3 CameraOrigin { get; set; }

        private Vector2 _gameViewMinPosSoft;
        private Vector2 _gameViewMaxPosSoft;
        public Vector2 GameViewMinPosHard;
        public Vector2 GameViewMaxPosHard;
        public Vector2 GameViewMinPosHardGlobal;
        public Vector2 GameViewMaxPosHardGlobal;
        public Volume GamePostProcessingVolume;
        private VolumeProfile _volumeProfile;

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

        private void CameraMainStart()
        {
            MainCamera.orthographicSize = GameConfig.Instance.CameraMaxScale;
            DOTween.To(() => MainCamera.orthographicSize, (val) => MainCamera.orthographicSize = val,
                GameConfig.Instance.CameraMinScale, GameConfig.Instance.EnterPlayDuration);
        }

        private void OnEnable()
        {
            GameEvent.Instance.CellUpdateEvent.EventRaised += UpdateGameViewScope;
            GameEvent.Instance.GameStartEvent.EventRaised += CameraMainStart;
        }

        private void OnDisable()
        {
            GameEvent.Instance.CellUpdateEvent.EventRaised -= UpdateGameViewScope;
            GameEvent.Instance.GameStartEvent.EventRaised -= CameraMainStart;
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