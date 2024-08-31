using System;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class RandomMapGenerator : MonoBehaviour
    {
        public float GrassWeight = 0.5f;
        public float RndDensity = 1;

        private void Update()
        {
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.M))
            {
                InitMap();
            }
#endif
        }

        private void InitMap()
        {
            foreach (var cell in GameData.Instance.Cells)
            {
                var x = cell.Coord.InverseX * RndDensity;
                var y = cell.Coord.InverseY * RndDensity;
                var rnd = Mathf.PerlinNoise(x, y);
                if (rnd < GrassWeight)
                {
                    cell.HexCellArea.SetHexState(HexCellState.UnLocked);
                }
                else
                {
                    cell.HexCellArea.SetHexState(HexCellState.Locked);
                }
            }

            foreach (var cell in GameData.Instance.Cells)
            {
                if (cell.HexCellArea.HexCellState == HexCellState.Locked)
                {
                    foreach (var neighbour in cell.GetNeighbours(1))
                    {
                        if (neighbour.HexCellArea.HexCellState == HexCellState.UnLocked)
                        {
                            cell.HexCellArea.SetHexState(HexCellState.UnLockAble);
                        }
                    }
                }
            }

            GameEvent.Instance.CellUpdateEvent.RaiseEvent();
        }

        private void OnEnable()
        {
            GameEvent.Instance.GameStartEnterEvent.EventRaised += InitMap;
        }

        private void OnDisable()
        {
            GameEvent.Instance.GameStartEnterEvent.EventRaised -= InitMap;
        }
    }
}