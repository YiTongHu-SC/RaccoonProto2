using System.Collections.Generic;
using MatrixTools;
using UnityEngine;

namespace Raccoon.Core
{
    public class GameCoord
    {
        private float _scale;
        public Dictionary<Vector2Int, Int2Cell> Cells;
        public Dictionary<Int2Cell, List<Work>> CoordWorkDict;

        public GameCoord(float scale)
        {
            _scale = scale;
            Cells = new Dictionary<Vector2Int, Int2Cell>();
            CoordWorkDict = new Dictionary<Int2Cell, List<Work>>();
        }

        public void InitCells(int horizontal, int vertical)
        {
            for (int i = -horizontal; i < horizontal; i++)
            {
                for (int j = -vertical; j < vertical; j++)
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
    }
}