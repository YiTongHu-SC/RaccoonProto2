using System.Collections.Generic;
using MatrixTools;
using UnityEngine;

namespace Raccoon.Core
{
    public class GameCoord
    {
        private int _scale;
        public Dictionary<Vector2Int, Int2Cell> Cells;
        public Dictionary<Int2Cell, List<Work>> CoordWorkDict;

        public GameCoord(int scale)
        {
            _scale = scale;
            Cells = new Dictionary<Vector2Int, Int2Cell>();
            CoordWorkDict = new Dictionary<Int2Cell, List<Work>>();
        }

        public void InitCells(int horizontal, int vertical)
        {
            for (int i = -horizontal; i < horizontal + 1; i++)
            {
                for (int j = -vertical; j < vertical + 1; j++)
                {
                    var coord = new Vector2Int(i, j);
                    var cell = new Int2Cell()
                    {
                        Center = new Vector2(i * _scale, j * _scale),
                        Coord = coord
                    };
                    Cells.Add(coord, cell);
                }
            }
        }

        public void AddWork(Work work)
        {
            if (CoordWorkDict.ContainsKey(work.CurrentCell))
            {
                CoordWorkDict[work.CurrentCell].Add(work);
            }
            else
            {
                CoordWorkDict.Add(work.CurrentCell, new List<Work>());
                CoordWorkDict[work.CurrentCell].Add(work);
            }
        }

        public void RemoveWork(Work work)
        {
        }

        public Int2Cell GetCell(Vector2Int coord)
        {
            return Cells[coord];
        }

        public bool CheckValid(Int2Cell cell)
        {
            if (!Cells.ContainsValue(cell))
            {
                return false;
            }

            if (!CoordWorkDict.ContainsKey(cell))
            {
                return true;
            }

            if (CoordWorkDict[cell].Count == 0)
            {
                return true;
            }

            return false;
        }

        public bool TryGetWorks(Vector2Int coord, out List<Work> works)
        {
            if (!Cells.ContainsKey(coord))
            {
                works = new List<Work>();
                return false;
            }

            var cell = Cells[coord];
            if (!CoordWorkDict.ContainsKey(cell))
            {
                works = new List<Work>();
                return false;
            }
            else
            {
                works = CoordWorkDict[cell];
                return true;
            }
        }
    }
}