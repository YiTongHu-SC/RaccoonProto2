using System;
using Lean.Pool;
using Raccoon.Grid;
using TMPro;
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