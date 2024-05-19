using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using MatrixTools;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class CellWork
    {
        public HexShow HexShow { get; set; }
        public HexCell HoldCell;
        public Work CurrentWork;
        public bool HasWork { get; private set; }

        public void SetWork(Work work)
        {
            work.SetCurrentCell(HoldCell);
            CurrentWork = work;
            HasWork = true;
        }
    }

    public class GridWorkManager
    {
        public Dictionary<HexCell, CellWork> CellWorks;

        public HexCell OriginCell { get; private set; }

        public GridWorkManager()
        {
            CellWorks = new Dictionary<HexCell, CellWork>();
        }


        public void Init()
        {
            foreach (var cell in GameData.Instance.GameGrid.Cells)
            {
                CellWorks.Add(cell, new CellWork() { HoldCell = cell });
                if (HexMath.Length(cell.Coordinates) == 0)
                {
                    OriginCell = cell;
                }
            }
        }

        public void RemoveWork(Work work)
        {
        }

        public bool TryGetWorks(HexCoordinates coord, out Work current)
        {
            var cell = GameData.Instance.GameGrid.GetCell(coord);
            if (CellWorks.ContainsKey(cell) && CellWorks[cell].HasWork)
            {
                current = CellWorks[cell].CurrentWork;
                return true;
            }

            current = null;
            return false;
        }

        public void TrySetWork(HexCoordinates coord, Work workGo)
        {
            var cell = GameData.Instance.GameGrid.GetCell(coord);
            if (CellWorks.ContainsKey(cell))
            {
                if (!CellWorks[cell].HasWork)
                {
                    var work = GameData.Instance.SpawnWork(workGo);
                    CellWorks[cell].SetWork(work);
                }
            }
            else
            {
                var work = GameData.Instance.SpawnWork(workGo);
                CellWorks.Add(cell, new CellWork());
                CellWorks[cell].SetWork(work);
            }
        }
    }
}