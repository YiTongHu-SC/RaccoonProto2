using System;
using System.Collections.Generic;
using System.Linq;
using Raccoon.Core;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Ability
{
    public class PathNode
    {
        public bool HasLastNode { get; private set; }
        public PathNode LastNode;
        public HexCell CurrentCell;

        public PathNode()
        {
            HasLastNode = false;
        }

        public void SetLastNode(PathNode node)
        {
            LastNode = node;
            HasLastNode = true;
        }
    }

    public enum FindType
    {
        FindTent,
        FindWork
    }

    public class FindPathComponent : MonoBehaviour
    {
        private int Distance { get; set; }
        private Character _owner;
        public List<PathNode> Path;
        public List<PathNode> OpenPathNodes;
        private HexCell StartCell { get; set; }
        private List<HexCell> CloseCells { get; set; }

        public FindType FindType { get; set; }

        private void Awake()
        {
            Path = new List<PathNode>();
            OpenPathNodes = new List<PathNode>();
            CloseCells = new List<HexCell>();
            _owner = GetComponent<Character>();
        }

        private void Start()
        {
            Distance = _owner.Home.ItemData.Scope + 1;
        }

        private void SetStartCell()
        {
            // 以角色的帐篷为搜索中心
            // StartCell = _owner.Home.CurrentCell;
            // 以角色本身为搜索中心
            HexCoordinates coordinates = HexCoordinates.FromPosition(_owner.Controller.Position);
            int index = GameData.Instance.GetCellIndex(coordinates);
            StartCell = GameData.Instance.GameGrid.Cells[index];
        }

        public bool TryFindTargetPlace()
        {
            SetStartCell();
            OpenPathNodes.Clear();
            Path.Clear();
            CloseCells.Clear();
            CloseCells.Add(StartCell);
            var initNode = new PathNode();
            initNode.CurrentCell = StartCell;
            OpenPathNodes.Add(initNode);
            int iter = 0;
            bool canFindNewCells = true;
            while (iter < Distance && canFindNewCells)
            {
                iter += 1;
                // 检查是否有可工作地点
                foreach (var node in OpenPathNodes)
                {
                    if (CheckHasTarget(node.CurrentCell))
                    {
                        // find target
                        var nodeTemp = node;
                        while (nodeTemp.HasLastNode)
                        {
                            Path.Add(nodeTemp);
                            nodeTemp = nodeTemp.LastNode;
                        }

                        Path.Add(nodeTemp);
                        return true;
                    }
                }

                int newCellNum = 0;
                // 迭代，搜索附近单元
                foreach (var currentNode in OpenPathNodes.ToList())
                {
                    foreach (var cell in currentNode.CurrentCell.Neighbours)
                    {
                        if (!CloseCells.Contains(cell) && cell.HexCellArea.HexCellState == HexCellState.UnLocked)
                        {
                            var newNode = new PathNode
                            {
                                CurrentCell = cell
                            };
                            newNode.SetLastNode(currentNode);
                            OpenPathNodes.Add(newNode);
                            CloseCells.Add(newNode.CurrentCell);
                            newCellNum += 1;
                            if (OpenPathNodes.Contains(currentNode))
                            {
                                OpenPathNodes.Remove(currentNode);
                            }
                        }
                    }
                }

                canFindNewCells = newCellNum != 0;
            }

            return false;
        }

        private bool CheckHasTarget(HexCell cell)
        {
            // 限定搜索范围在帐篷附近
            var dist = HexMath.Distance(cell.Coord, _owner.Home.CurrentCell.Coord);
            if (dist >= Distance) return false;
            // 检查目标类型
            switch (FindType)
            {
                case FindType.FindTent:
                    if (GameData.Instance.BuildingDataManager.TryGetWork(cell, out Placeable findTent))
                    {
                        if (findTent == _owner.Home)
                        {
                            return true;
                        }
                    }

                    break;
                case FindType.FindWork:
                    if (GameData.Instance.BuildingDataManager.TryGetWork(cell, out Placeable findWork))
                    {
                        if (findWork.WorkState != WorkState.Done &&
                            (!findWork.CurrentWorker || findWork.CurrentWorker == _owner))
                        {
                            findWork.SetWorker(_owner);
                            return true;
                        }
                    }

                    break;
            }

            return false;
        }
    }
}