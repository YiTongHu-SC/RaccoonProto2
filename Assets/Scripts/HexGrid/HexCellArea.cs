using System;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using UI;
using UnityEngine;

namespace Raccoon.Grid
{
    public enum HexCellState
    {
        Locked,
        UnLockAble,
        UnLocked,
        Static,
        DeActive
    }

    public class HexCellArea : MonoBehaviour, IPoolable
    {
        [SerializeField] private RandomLandShow ShowUnlockAble;
        [SerializeField] private RandomLandShow ShowLocked;
        [SerializeField] private RandomLandShow ShowUnlocked;
        [SerializeField] private RandomLandShow ShowStatic;
        [SerializeField] private RandomLandShow ShowDeActive;

        private HexCell _cell;
        private bool IsOnDeActive { get; set; }
        private float _timer;
        private CellPermitShow CellPermitShow { get; set; }
        public PermitStatus CellPermitStatus => CellPermitShow.PermitStatus;
        private HexCellState _lastState;

        private GameData _gameData;
        private GameConfig _gameConfig;
        private GameManager _gameManager;
        private BuildingDataManager _buildingDataManager;

        private void Awake()
        {
            CellPermitShow = GetComponentInChildren<CellPermitShow>();
        }

        private void Start()
        {
            CellPermitShow.SetStatus(PermitStatus.DeActive);
            IsOnDeActive = false;
            _gameData = GameData.Instance;
            _gameConfig = GameConfig.Instance;
            _gameManager = _gameData.GameManager;
            _buildingDataManager = _gameData.BuildingDataManager;
        }

        public void SetOwner(HexCell cell)
        {
            _cell = cell;
        }

        public HexCellState HexCellState { get; private set; }

        public void SetHexState(HexCellState hexCellState)
        {
            if (hexCellState == HexCellState.DeActive)
            {
                _timer = 0;
            }

            if (HexCellState == HexCellState.DeActive && IsOnDeActive)
            {
                return;
            }

            _lastState = HexCellState;
            HexCellState = hexCellState;
            switch (hexCellState)
            {
                case HexCellState.UnLocked:
                    ShowUnlockAble.SetShow(false);
                    ShowLocked.SetShow(false);
                    ShowUnlocked.SetShow(true);
                    ShowStatic.SetShow(false);
                    ShowDeActive.SetShow(false);
                    break;
                case HexCellState.Locked:
                    ShowUnlockAble.SetShow(false);
                    ShowLocked.SetShow(true);
                    ShowUnlocked.SetShow(false);
                    ShowStatic.SetShow(false);
                    ShowDeActive.SetShow(false);
                    break;
                case HexCellState.UnLockAble:
                    ShowUnlockAble.SetShow(true);
                    ShowLocked.SetShow(false);
                    ShowUnlocked.SetShow(false);
                    ShowStatic.SetShow(false);
                    ShowDeActive.SetShow(false);
                    break;
                case HexCellState.Static:
                    ShowUnlockAble.SetShow(false);
                    ShowLocked.SetShow(false);
                    ShowUnlocked.SetShow(false);
                    ShowStatic.SetShow(true);
                    ShowDeActive.SetShow(false);
                    break;
                case HexCellState.DeActive:
                    IsOnDeActive = true;
                    ShowUnlockAble.SetShow(false);
                    ShowLocked.SetShow(false);
                    ShowUnlocked.SetShow(false);
                    ShowStatic.SetShow(false);
                    ShowDeActive.SetShow(true);
                    break;
            }
        }

        private void FixedUpdate()
        {
            if (_gameManager.IsPaused || !IsOnDeActive) return;
            _timer += Time.fixedDeltaTime;
            if (_timer > _gameConfig.HexCellDeActiveDuration)
            {
                IsOnDeActive = false;
                SetHexState(_lastState);
                _buildingDataManager.RefreshCellState(_cell);
            }
        }

        public void ReSetPosition()
        {
            transform.localPosition = Vector3.zero;
        }

        public void OnSpawn()
        {
            ShowUnlockAble.SetLand(HexCellState.UnLockAble);
            ShowLocked.SetLand(HexCellState.Locked);
            ShowUnlocked.SetLand(HexCellState.UnLocked);
            ShowStatic.SetLand(HexCellState.Static);
            ShowDeActive.SetLand(HexCellState.DeActive);
            SetHexState(HexCellState.Locked);
            CellPermitShow.SetStatus(PermitStatus.DeActive);
        }

        public void OnDespawn()
        {
        }

        public void SetPermitShow(PermitStatus status)
        {
            CellPermitShow.SetStatus(status);
        }
    }
}