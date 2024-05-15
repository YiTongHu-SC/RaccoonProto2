using Lean.Pool;
using UnityEngine;

namespace Raccoon.Core
{

    public class Item : MonoBehaviour, IPoolable
    {
        private ItemData _itemData;

        public void SetItemData(ItemData itemData)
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