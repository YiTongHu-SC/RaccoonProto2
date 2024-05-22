using Lean.Pool;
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
        private SpriteRenderer _spriteRenderer;
        public HexCellState HexCellState { get; private set; }

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void SetHexState(HexCellState hexCellState)
        {
            HexCellState = hexCellState;
            switch (hexCellState)
            {
                case HexCellState.UnLocked:
                    _spriteRenderer.color = GameConfig.Instance.ColorUnLocked;
                    break;
                case HexCellState.Locked:
                    _spriteRenderer.color = GameConfig.Instance.ColorLocked;
                    break;
                case HexCellState.UnLockAble:
                    _spriteRenderer.color = GameConfig.Instance.ColorUnLockable;
                    break;
            }
        }

        public void SetHexStateTemp(HexCellTempState state)
        {
            switch (state)
            {
                case HexCellTempState.Permitted:
                    _spriteRenderer.color = GameConfig.Instance.ColorPermitted;
                    break;
                case HexCellTempState.NotPermitted:
                    _spriteRenderer.color = GameConfig.Instance.ColorNotPermitted;
                    break;
            }
        }

        public void ReSetPosition()
        {
            transform.localPosition = Vector3.zero;
        }

        public void OnSpawn()
        {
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