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
        // TODO: 重构，改材质
        private List<SpriteRenderer> _sprites;
        public bool IsAlive { get; set; }

        private void Awake()
        {
            _sprites = GetComponentsInChildren<SpriteRenderer>().ToList();
        }

        private void SetPos(Vector3 pos)
        {
            transform.position = pos;
        }

        public void OnSpawn()
        {
            IsAlive = true;
            foreach (var sprite in _sprites)
            {
                var c = sprite.color;
                c.a = 0.5f;
                sprite.color = c;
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