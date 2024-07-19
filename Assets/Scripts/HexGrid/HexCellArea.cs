using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Grid
{
    public enum HexCellState
    {
        Locked,
        UnLockAble,
        UnLocked
    }


    public class HexCellArea : MonoBehaviour, IPoolable
    {
        [SerializeField] private RandomLandShow ShowUnlockAble;
        [SerializeField] private RandomLandShow ShowLocked;
        [SerializeField] private RandomLandShow ShowUnlocked;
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
                    break;
                case HexCellState.Locked:
                    ShowUnlockAble.SetShow(false);
                    ShowLocked.SetShow(true);
                    ShowUnlocked.SetShow(false);
                    break;
                case HexCellState.UnLockAble:
                    ShowUnlockAble.SetShow(true);
                    ShowLocked.SetShow(false);
                    ShowUnlocked.SetShow(false);
                    break;
            }
        }

        public void ReSetPosition()
        {
            transform.localPosition = Vector3.zero;
        }

        public void OnSpawn()
        {
            ShowUnlockAble.InitRandomPic();
            ShowLocked.InitRandomPic();
            ShowUnlocked.InitRandomPic();
            SetHexState(HexCellState.Locked);
        }

        public void OnDespawn()
        {
        }

        public void ResetHexState()
        {
            SetHexState(HexCellState);
        }
    }
}