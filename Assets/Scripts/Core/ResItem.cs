using Lean.Pool;
using UnityEngine;

namespace Raccoon.Core
{
    public class ResItem : MonoBehaviour, IPoolable
    {
        private ResData _resData;

        public void SetItemData(ResData resData)
        {
            _resData = resData;
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }
    }
}