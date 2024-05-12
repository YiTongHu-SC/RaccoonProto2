using Lean.Pool;
using MatrixTools;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class WorkShow : MonoBehaviour, IPoolable
    {
        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }

        private void Update()
        {
            var pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            HexCoordinates coordinates = HexCoordinates.FromPosition(pos);
            UpdateShow(coordinates);
            if (Input.GetMouseButtonDown(0))
            {
                GameData.Instance.GridWorkManager.TrySetWork(coordinates);
            }
        }

        private void UpdateShow(HexCoordinates coordinates)
        {
            transform.position = coordinates.Position;
        }
    }
}