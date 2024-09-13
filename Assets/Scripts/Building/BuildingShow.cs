using System;
using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class BuildingShow : MonoBehaviour, IPoolable
    {
        private List<MaterialAutoSetUp> ModelSetUps { get; set; }
        public bool IsAlive { get; set; }

        private void Awake()
        {
            ModelSetUps = GetComponentsInChildren<MaterialAutoSetUp>().ToList();
        }

        private void SetPos(Vector3 pos)
        {
            transform.position = pos;
        }

        public void OnSpawn()
        {
            IsAlive = true;
            foreach (var setUp in ModelSetUps)
            {
                setUp.SetAlpha(0.5f);
            }

            SetPos(GameData.Instance.GamePlayerInput.CurrentCoord.Position);
        }

        public void OnDespawn()
        {
            IsAlive = false;
        }

        private void Update()
        {
            SetPos(GameData.Instance.GamePlayerInput.CurrentCoord.Position);
        }

        public void KillSelf()
        {
            LeanPool.Despawn(this);
        }
    }
}