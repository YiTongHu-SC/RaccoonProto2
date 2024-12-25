using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using Raccoon.Core;
using UnityEngine;

namespace Raccoon.Grid
{
    [SelectionBase]
    public class HexCell : MonoBehaviour, IPoolable
    {
        [SerializeField] private Transform Socket;
        [SerializeField] private HexCellArea HexCellAreaPrefab;
        public HexCoordinates Coord;
        public Color TestColor;
        public HexCellArea HexCellArea { get; private set; }
        public PlaceableData PlaceableData { get; private set; }
        public List<HexCell> Neighbours { get; private set; }
        public CellHold CellHold { get; private set; }

        private void Awake()
        {
            Neighbours = new List<HexCell>();
        }

        public void Init()
        {
            HexCellArea = LeanPool.Spawn(HexCellAreaPrefab, Socket);
            HexCellArea.ReSetPosition();
            HexCellArea.SetOwner(this);
            SetPosition(Coord);
            PlaceableData = new PlaceableData();
        }

        public void SetCellHold(CellHold cellHold)
        {
            CellHold = cellHold;
        }

        private void SetPosition(HexCoordinates coord)
        {
            transform.localPosition = coord.Position;
        }

        public void OnSpawn()
        {
            Neighbours.Clear();
        }

        public void OnDespawn()
        {
        }

        public void AddNeighbour(HexCell neighbour)
        {
            Neighbours.Add(neighbour);
        }

        public void UnLockArea()
        {
            HexCellArea.SetHexState(HexCellState.UnLocked);
        }

        public List<HexCell> GetNeighbours(int r)
        {
            var cells = new List<HexCell> { this };
            for (var i = 0; i < r; i++)
            {
                foreach (var cell in cells.ToList())
                {
                    foreach (var neighbour in cell.Neighbours)
                    {
                        if (!cells.Contains(neighbour))
                        {
                            cells.Add(neighbour);
                        }
                    }
                }
            }

            return cells;
        }

        public void ClearNeighbour()
        {
            Neighbours.Clear();
        }
    }
}