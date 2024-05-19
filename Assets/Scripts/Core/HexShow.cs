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
        private int SellPrice { get; set; }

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

        public void SetPrice(int price)
        {
            SellPrice = price;
        }

        public void SetPosition(HexCoordinates coord)
        {
            transform.position = coord.Position;
        }

        public void OnSpawn()
        {
            SellPrice = 0;
            SetHexState(HexCellState.Locked);
        }

        public void OnDespawn()
        {
        }
    }
}