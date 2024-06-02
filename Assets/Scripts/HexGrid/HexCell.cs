using Lean.Pool;
using Raccoon.Core;
using UnityEngine;

namespace Raccoon.Grid
{
    public class HexCell : MonoBehaviour, IPoolable
    {
        [SerializeField] private Transform Socket;
        [SerializeField] private HexCellArea HexCellAreaPrefab;
        public HexCoordinates Coord;
        public Color TestColor;
        public HexCellArea HexCellArea { get; private set; }
        public PlaceableData PlaceableData { get; private set; }

        public void Init()
        {
            HexCellArea = LeanPool.Spawn(HexCellAreaPrefab, Socket);
            HexCellArea.ReSetPosition();
            SetPosition(Coord);
            PlaceableData = new PlaceableData();
        }

        private void SetPosition(HexCoordinates coord)
        {
            transform.localPosition = coord.Position;
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }
    }
}