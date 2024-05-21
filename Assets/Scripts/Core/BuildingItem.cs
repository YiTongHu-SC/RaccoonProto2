using Lean.Pool;
using UnityEngine;

namespace Raccoon.Core
{

    public class BuildingItem : MonoBehaviour, IPoolable
    {
        private BuildingData _buildingData;

        public void SetItemData(BuildingData buildingData)
        {
            _buildingData = buildingData;
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }
    }
}