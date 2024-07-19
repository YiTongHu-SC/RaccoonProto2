using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using MatrixTools;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class CellHold
    {
        public HexCell Cell;
        public Placeable CurrentPlaceable;
        public bool IsHolding { get; private set; }

        public void SetBuilding(Placeable placeable)
        {
            CurrentPlaceable = placeable;
            CurrentPlaceable.SetCurrent(this);
            CurrentPlaceable.OnPlacePawn();
            IsHolding = true;
        }

        public void DetachBuilding()
        {
            IsHolding = false;
            CurrentPlaceable = null;
        }
    }

    public class BuildingDataManager
    {
        public Dictionary<HexCell, CellHold> CellHolds { get; private set; } = new();

        public HexCell OriginCell { get; private set; }

        public void Init()
        {
            foreach (var cell in GameData.Instance.GameGrid.Cells)
            {
                CellHolds.Add(cell, new CellHold() { Cell = cell });
                if (HexMath.Length(cell.Coord) == 0)
                {
                    OriginCell = cell;
                }
            }
        }

        public void RemoveWork(Placeable placeable)
        {
        }

        public bool TryGetWork(HexCoordinates coord, out Placeable current)
        {
            var cell = GameData.Instance.GetCell(coord);
            if (CellHolds.ContainsKey(cell) && CellHolds[cell].IsHolding)
            {
                current = CellHolds[cell].CurrentPlaceable;
                return true;
            }

            current = null;
            return false;
        }

        public bool TryGetWork(HexCell cell, out Placeable current)
        {
            if (CellHolds.ContainsKey(cell) && CellHolds[cell].IsHolding)
            {
                current = CellHolds[cell].CurrentPlaceable;
                return true;
            }

            current = null;
            return false;
        }

        public void TrySetWork(HexCoordinates coord, Placeable placeableGo)
        {
            var cell = GameData.Instance.GetCell(coord);
            if (CellHolds.ContainsKey(cell))
            {
                if (!CellHolds[cell].IsHolding)
                {
                    var work = GameData.Instance.SpawnWork(placeableGo);
                    CellHolds[cell].SetBuilding(work);
                }
            }
            else
            {
                var work = GameData.Instance.SpawnWork(placeableGo);
                CellHolds.Add(cell, new CellHold());
                CellHolds[cell].SetBuilding(work);
            }
        }

        public bool TryGetCellHold(HexCoordinates coord, out CellHold cellHold)
        {
            var cell = GameData.Instance.GetCell(coord);
            if (!cell)
            {
                cellHold = null;
                return false;
            }

            if (CellHolds.TryGetValue(cell, out var hold))
            {
                cellHold = hold;
                return true;
            }

            cellHold = null;
            return false;
        }

        public void ResetAllCellState()
        {
            foreach (var cell in CellHolds.Keys)
            {
                CellHolds[cell].Cell.HexCellArea.ResetHexState();
            }
        }

        public void RefreshCellState()
        {
            foreach (var cell in CellHolds.Keys)
            {
                if (cell.HexCellArea.HexCellState == HexCellState.UnLocked)
                {
                    foreach (var neighbour in GameData.Instance.NeighbourVec)
                    {
                        var cellNei = GetNeighbourCell(cell, neighbour);

                        if (cellNei.HexCellArea.HexCellState != HexCellState.UnLocked)
                        {
                            cellNei.HexCellArea.SetHexState(HexCellState.UnLockAble);
                        }
                    }
                }
            }
        }

        public HexCell GetNeighbourCell(HexCell cell, Vector2Int neighbourVec)
        {
            var coord = cell.Coord;
            var neighbourCoord = new HexCoordinates(coord.X + neighbourVec[0], coord.Y + neighbourVec[1]);
            return GameData.Instance.GetCell(neighbourCoord);
        }
    }
}