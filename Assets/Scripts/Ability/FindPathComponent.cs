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

    [DisallowMultipleComponent]
    public class FindPathComponent : MonoBehaviour
    {
        private Character _owner;
        private IFindPathChecker _pathChecker;
        public List<PathNode> Path;
        public List<PathNode> OpenPathNodes;
        private HexCell StartCell { get; set; }
        private List<HexCell> CloseCells { get; set; }
        public Character Owner => _owner;
        public FindType FindType { get; set; }
        private Pawn _currentTarget;
        public Pawn CurrentTarget => _currentTarget;

        // 计算搜索范围
        private int Distance => _owner.Home.ItemData.Scope + _owner.Home.CurrentCell.PlaceableData.TotalScope + 1;

        private void Awake()
        {
            Path = new List<PathNode>();
            OpenPathNodes = new List<PathNode>();
            CloseCells = new List<HexCell>();
            _owner = GetComponent<Character>();
            _pathChecker = GetComponent<IFindPathChecker>();
        }

        private void Start()
        {
            _pathChecker?.SetOwner(this);
        }

        private void SetStartCell()
        {
            // 以角色的帐篷为搜索中心
            // StartCell = _owner.Home.CurrentCell;
            // 以角色本身为搜索中心
            StartCell = GameData.Instance.GetCell(_owner.Controller.Position);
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
            while (iter < 3 * Distance && canFindNewCells)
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
                            if (_currentTarget)
                            {
                                _currentTarget.SetWorker(null);
                                _currentTarget = findTent;
                            }

                            return true;
                        }
                    }

                    break;
                case FindType.FindWork:
                    if (_pathChecker is not null)
                    {
                        return _pathChecker.TryRegisterTarget(cell);
                    }

                    break;
            }

            return false;
        }

        public void ResetTarget(Pawn newTarget)
        {
            if (_currentTarget == newTarget) return;
            _currentTarget?.SetWorker(null);
            _currentTarget = newTarget;
        }
    }
}