using Lean.Pool;
using MatrixTools;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class WorkShow : MonoBehaviour, IPoolable
    {
        public Building CurrentBuildingGo { get; private set; }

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
                GameData.Instance.BuildingDataManager.TrySetWork(coordinates, CurrentBuildingGo);
            }
        }

        private void UpdateShow(HexCoordinates coordinates)
        {
            transform.position = coordinates.Position;
        }

        public void SetWork(GameObject work)
        {
            CurrentBuildingGo = work.GetComponent<Building>();
        }

        public void SetWork(Building building)
        {
            CurrentBuildingGo = building;
        }
    }
}