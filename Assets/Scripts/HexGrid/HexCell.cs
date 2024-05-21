using Lean.Pool;
using Raccoon.Core;
using UnityEngine;

namespace Raccoon.Grid
{
    public class HexCell : MonoBehaviour, IPoolable
    {
        [SerializeField] private Transform Socket;
        [SerializeField] private HexShow HexShowPrefab;
        public HexCoordinates Coord;
        public Color TestColor;
        public HexShow HexShow { get; private set; }

        public void Init()
        {
            HexShow = LeanPool.Spawn(HexShowPrefab, Socket);
            HexShow.ReSetPosition();
            SetPosition(Coord);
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