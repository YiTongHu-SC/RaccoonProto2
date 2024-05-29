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
        public Building CurrentBuilding;
        public bool IsHolding { get; private set; }

        public void SetBuilding(Building building)
        {
            CurrentBuilding = building;
            CurrentBuilding.SetCurrent(this);
            IsHolding = true;
        }

        public void DetachBuilding()
        {
            IsHolding = false;
            CurrentBuilding = null;
        }
    }

    public class BuildingDataManager
    {
        public Dictionary<HexCell, CellHold> Buildings { get; private set; } = new();

        public HexCell OriginCell { get; private set; }

        public void Init()
        {
            foreach (var cell in GameData.Instance.GameGrid.Cells)
            {
                Buildings.Add(cell, new CellHold() { Cell = cell });
                if (HexMath.Length(cell.Coord) == 0)
                {
                    OriginCell = cell;
                }
            }
        }

        public void RemoveWork(Building building)
        {
        }

        public bool TryGetWorks(HexCoordinates coord, out Building current)
        {
            var cell = GameData.Instance.GetCell(coord);
            if (Buildings.ContainsKey(cell) && Buildings[cell].IsHolding)
            {
                current = Buildings[cell].CurrentBuilding;
                return true;
            }

            current = null;
            return false;
        }

        public void TrySetWork(HexCoordinates coord, Building buildingGo)
        {
            var cell = GameData.Instance.GetCell(coord);
            if (Buildings.ContainsKey(cell))
            {
                if (!Buildings[cell].IsHolding)
                {
                    var work = GameData.Instance.SpawnWork(buildingGo);
                    Buildings[cell].SetBuilding(work);
                }
            }
            else
            {
                var work = GameData.Instance.SpawnWork(buildingGo);
                Buildings.Add(cell, new CellHold());
                Buildings[cell].SetBuilding(work);
            }
        }

        public bool TryGetCellHold(HexCoordinates coord, out CellHold cellHold)
        {
            var cell = GameData.Instance.GetCell(coord);
            if (Buildings.TryGetValue(cell, out var building))
            {
                cellHold = building;
                return true;
            }

            cellHold = null;
            return false;
        }

        public void ResetAllCellState()
        {
            foreach (var cell in Buildings.Keys)
            {
                Buildings[cell].Cell.HexCellArea.ResetHexState();
            }
        }

        public void RefreshCellState()
        {
            foreach (var cell in Buildings.Keys)
            {
                if (cell.HexCellArea.HexCellState == HexCellState.UnLocked)
                {
                    var coord = cell.Coord;
                    var neighbour1 = new HexCoordinates(coord.X + 0, coord.Y + 1);
                    var neighbour2 = new HexCoordinates(coord.X - 1, coord.Y + 1);
                    var neighbour3 = new HexCoordinates(coord.X - 1, coord.Y + 0);
                    var neighbour4 = new HexCoordinates(coord.X + 0, coord.Y - 1);
                    var neighbour5 = new HexCoordinates(coord.X + 1, coord.Y - 1);
                    var neighbour6 = new HexCoordinates(coord.X + 1, coord.Y + 0);

                    var cell1 = GameData.Instance.GetCell(neighbour1);
                    var cell2 = GameData.Instance.GetCell(neighbour2);
                    var cell3 = GameData.Instance.GetCell(neighbour3);
                    var cell4 = GameData.Instance.GetCell(neighbour4);
                    var cell5 = GameData.Instance.GetCell(neighbour5);
                    var cell6 = GameData.Instance.GetCell(neighbour6);

                    if (cell1.HexCellArea.HexCellState != HexCellState.UnLocked)
                    {
                        cell1.HexCellArea.SetHexState(HexCellState.UnLockAble);
                    }

                    if (cell2.HexCellArea.HexCellState != HexCellState.UnLocked)
                    {
                        cell2.HexCellArea.SetHexState(HexCellState.UnLockAble);
                    }

                    if (cell3.HexCellArea.HexCellState != HexCellState.UnLocked)
                    {
                        cell3.HexCellArea.SetHexState(HexCellState.UnLockAble);
                    }

                    if (cell4.HexCellArea.HexCellState != HexCellState.UnLocked)
                    {
                        cell4.HexCellArea.SetHexState(HexCellState.UnLockAble);
                    }

                    if (cell5.HexCellArea.HexCellState != HexCellState.UnLocked)
                    {
                        cell5.HexCellArea.SetHexState(HexCellState.UnLockAble);
                    }

                    if (cell6.HexCellArea.HexCellState != HexCellState.UnLocked)
                    {
                        cell6.HexCellArea.SetHexState(HexCellState.UnLockAble);
                    }
                }
            }
        }
    }
}