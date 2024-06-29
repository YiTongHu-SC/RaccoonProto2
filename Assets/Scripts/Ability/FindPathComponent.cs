using System;
using System.Collections.Generic;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Ability
{
    public class PathNode
    {
        public PathNode LastNode;
        public HexCell CurrentCell;
    }

    public class FindPathComponent : MonoBehaviour
    {
        public List<PathNode> Path;
        private Vector2 TargetPos { get; set; }
        private HexCell TargetCell { get; set; }

        private void Awake()
        {
            Path = new List<PathNode>();
        }

        public void SetTargetPos(Vector2 targetPos)
        {
            TargetPos = targetPos;
            HexCoordinates coordinates = HexCoordinates.FromPosition(targetPos);
            int index = GameData.Instance.GameGrid.GetCellIndex(coordinates);
            TargetCell = GameData.Instance.GameGrid.Cells[index];
        }

        public void SetTargetCell(HexCell cell)
        {
            TargetCell = cell;
        }
    }
}