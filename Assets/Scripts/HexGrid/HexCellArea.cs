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

    public enum HexCellTempState
    {
        Permitted,
        NotPermitted
    }

    public class HexCellArea : MonoBehaviour, IPoolable
    {
        [SerializeField] private GameObject IdleLandSocket;
        [SerializeField] private GameObject ShowLandSocket;
        public HexCellState HexCellState { get; private set; }
        private RandomLandShow _showIdle;
        private RandomLandShow _showLand;

        private void Awake()
        {
            _showIdle = IdleLandSocket.GetComponent<RandomLandShow>();
            _showLand = ShowLandSocket.GetComponent<RandomLandShow>();
        }

        public void SetHexState(HexCellState hexCellState)
        {
            HexCellState = hexCellState;
            switch (hexCellState)
            {
                case HexCellState.UnLocked:
                    _showIdle.SetShow(false);
                    _showLand.SetShow(true);
                    break;
                case HexCellState.Locked:
                    _showIdle.SetShow(true);
                    _showLand.SetShow(false);
                    break;
                case HexCellState.UnLockAble:
                    _showIdle.SetShow(true);
                    _showLand.SetShow(false);
                    break;
            }
        }

        public void SetHexStateTemp(HexCellTempState state)
        {
            switch (state)
            {
                case HexCellTempState.Permitted:
                    _showIdle.SetShow(false);
                    _showLand.SetShow(true);
                    break;
                case HexCellTempState.NotPermitted:
                    _showIdle.SetShow(true);
                    _showLand.SetShow(false);
                    break;
            }
        }

        public void ReSetPosition()
        {
            transform.localPosition = Vector3.zero;
        }

        public void OnSpawn()
        {
            _showIdle.InitRandomPic();
            _showLand.InitRandomPic();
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