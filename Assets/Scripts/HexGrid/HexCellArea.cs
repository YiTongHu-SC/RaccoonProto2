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
        [SerializeField] private SpriteRenderer ShowLinesRender;
        [SerializeField] private Color PermittedColor;
        [SerializeField] private Color NotPermittedColor;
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
            ShowLinesRender.enabled = false;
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
            ShowLinesRender.enabled = true;
            switch (state)
            {
                case HexCellTempState.Permitted:
                    ShowLinesRender.color = PermittedColor;
                    break;
                case HexCellTempState.NotPermitted:
                    ShowLinesRender.color = NotPermittedColor;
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