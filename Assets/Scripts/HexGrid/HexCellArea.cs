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
        Static
    }

    public class HexCellArea : MonoBehaviour, IPoolable
    {
        [SerializeField] private RandomLandShow ShowUnlockAble;
        [SerializeField] private RandomLandShow ShowLocked;
        [SerializeField] private RandomLandShow ShowUnlocked;
        [SerializeField] private RandomLandShow ShowStatic;
        private CellPermitShow CellPermitShow { get; set; }
        public PermitStatus CellPermitStatus => CellPermitShow.PermitStatus;

        private void Awake()
        {
            CellPermitShow = GetComponentInChildren<CellPermitShow>();
        }

        private void Start()
        {
            CellPermitShow.SetStatus(PermitStatus.DeActive);
        }

        public HexCellState HexCellState { get; private set; }

        public void SetHexState(HexCellState hexCellState)
        {
            HexCellState = hexCellState;
            switch (hexCellState)
            {
                case HexCellState.UnLocked:
                    ShowUnlockAble.SetShow(false);
                    ShowLocked.SetShow(false);
                    ShowUnlocked.SetShow(true);
                    ShowStatic.SetShow(false);
                    break;
                case HexCellState.Locked:
                    ShowUnlockAble.SetShow(false);
                    ShowLocked.SetShow(true);
                    ShowUnlocked.SetShow(false);
                    ShowStatic.SetShow(false);
                    break;
                case HexCellState.UnLockAble:
                    ShowUnlockAble.SetShow(true);
                    ShowLocked.SetShow(false);
                    ShowUnlocked.SetShow(false);
                    ShowStatic.SetShow(false);
                    break;
                case HexCellState.Static:
                    ShowUnlockAble.SetShow(false);
                    ShowLocked.SetShow(false);
                    ShowUnlocked.SetShow(false);
                    ShowStatic.SetShow(true);
                    break;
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