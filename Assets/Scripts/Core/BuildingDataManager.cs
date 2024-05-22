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
            CurrentBuilding.SetCurrentCell(Cell);
            IsHolding = true;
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
            var cell = GameData.Instance.GameGrid.GetCell(coord);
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
            var cell = GameData.Instance.GameGrid.GetCell(coord);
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
            var cell = GameData.Instance.GameGrid.GetCell(coord);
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
    }
}