using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class RainProps : MonoBehaviour
    {
        public Transform PropSocket;
        private PlaceVFX _rainVfx;

        private void Start()
        {
            _rainVfx = LeanPool.Spawn(GameData.Instance.RainVFXPrefab, PropSocket, false);
            _rainVfx.transform.position = Vector3.zero;
            _rainVfx.GetComponent<RainVfx>().SetSpawnRate(400);
        }
    }
}