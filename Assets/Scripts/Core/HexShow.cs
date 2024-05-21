using Lean.Pool;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum HexCellState
    {
        Locked,
        UnLockAble,
        UnLocked
    }

    public class HexShow : MonoBehaviour, IPoolable
    {
        private SpriteRenderer _spriteRenderer;
        private HexCellState _hexCellState;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void SetHexState(HexCellState hexCellState)
        {
            _hexCellState = hexCellState;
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
    }
}