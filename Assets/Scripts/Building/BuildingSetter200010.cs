using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class BuildingSetter200010 : MonoBehaviour, IBuildingSetter
    {
        private Bucket _bucket;

        private void Awake()
        {
            TryGetComponent(out _bucket);
        }

        public void SetBuilding(int itemId)
        {
            var parameters = GameData.Instance.ItemDataManager.GetBuildingParameter(itemId);
            _bucket.SetWorkDuration(parameters.Parameter0);
        }
    }
}