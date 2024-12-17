using System.Collections.Generic;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class BuildingDataManager
    {
        public Dictionary<HexCell, CellHold> CellHolds { get; private set; } = new();
        public List<HexCell> DynamicCells { get; private set; } = new();
        public HexCell OriginCell { get; private set; }
        public CellHold OriginCellHold { get; private set; }

        public void RefreshInitCell()
        {
            foreach (var cell in CellHolds.Keys)
            {
                if (HexMath.Length(cell.Coord) == 0)
                {
                    OriginCell = cell;
                    OriginCellHold = CellHolds[cell];
                }
            }
        }

        public void AddCell(HexCell cell)
        {
            CellHolds.Add(cell, new CellHold() { Cell = cell });
            cell.SetCellHold(CellHolds[cell]);
        }

        public bool TryGetWork(HexCoordinates coord, out Placeable current)
        {
            var cell = GameData.Instance.GetCell(coord);
            return TryGetWork(cell, out current);
        }

        public bool TryGetWork(HexCell cell, out Placeable current)
        {
            if (CellHolds[cell].IsHolding)
            {
                current = CellHolds[cell].CurrentPlaceable;
                return true;
            }
            else
            {
                if (CellHolds[cell].HasPlantTool)
                {
                    current = CellHolds[cell].PlantTool;
                    return true;
                }
            }

            current = null;
            return false;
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

        public void InitRefreshCellState()
        {
            foreach (var cell in GameData.Instance.Cells)
            {
                var dist = HexMath.Distance(cell.Coord, OriginCell.Coord);
                if (dist > GameData.Instance.GameGrid.MapSize)
                {
                    cell.HexCellArea.SetHexState(HexCellState.Static);
                }
            }

            var localCells = OriginCell.GetNeighbours(GameConfig.Instance.InitCellRange + 1);
            foreach (var cell in localCells)
            {
                if (cell.HexCellArea.HexCellState == HexCellState.UnLockAble)
                {
                    cell.HexCellArea.SetHexState(HexCellState.Locked);
                }
            }

            foreach (var cell in localCells)
            {
                if (cell.HexCellArea.HexCellState == HexCellState.UnLocked)
                {
                    foreach (var neighbour in cell.GetNeighbours(1))
                    {
                        if (neighbour.HexCellArea.HexCellState != HexCellState.UnLocked)
                        {
                            neighbour.HexCellArea.SetHexState(HexCellState.UnLockAble);
                        }
                    }
                }
            }

            DynamicCells.Clear();
            foreach (var cell in GameData.Instance.Cells)
            {
                if (cell.HexCellArea.HexCellState != HexCellState.Static)
                {
                    DynamicCells.Add(cell);
                }
            }
        }

        public void RefreshCellState(HexCell center)
        {
            // Refresh Local
            var localCells = center.GetNeighbours(1);
            foreach (var cell in localCells)
            {
                if (cell.HexCellArea.HexCellState == HexCellState.UnLockAble)
                {
                    cell.HexCellArea.SetHexState(HexCellState.Locked);
                }
            }

            // Refresh Local Bigger
            var localCells2 = center.GetNeighbours(2);
            foreach (var cell in localCells2)
            {
                if (cell.HexCellArea.HexCellState == HexCellState.UnLocked)
                {
                    foreach (var neighbour in cell.GetNeighbours(1))
                    {
                        if (neighbour.HexCellArea.HexCellState != HexCellState.UnLocked &&
                            neighbour.HexCellArea.HexCellState != HexCellState.Static)
                        {
                            neighbour.HexCellArea.SetHexState(HexCellState.UnLockAble);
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

        public void InitGrid()
        {
            foreach (var cell in OriginCell.GetNeighbours(GameConfig.Instance.InitCellRange + 1))
            {
                cell.HexCellArea.SetHexState(HexCellState.UnLockAble);
            }

            foreach (var cell in OriginCell.GetNeighbours(GameConfig.Instance.InitCellRange))
            {
                cell.HexCellArea.SetHexState(HexCellState.UnLocked);
            }
        }
    }
}