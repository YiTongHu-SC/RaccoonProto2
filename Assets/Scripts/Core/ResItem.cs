using Lean.Pool;
using UnityEngine;

namespace Raccoon.Core
{
    public class ResItem : MonoBehaviour, IPoolable
    {
        private GameResData _itemData;

        public void SetItemData(GameResData itemData)
        {
            _itemData = itemData;
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }
    }
}