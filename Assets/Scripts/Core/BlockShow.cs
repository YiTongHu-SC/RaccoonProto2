using System;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;

namespace Core
{
    public class BlockShow : MonoBehaviour, IPoolable
    {
        private BlockUnit Owner { get; set; }
        public BlockType BlockType;
        public bool IsActive { get; set; }
        public Vector2 Position { get; set; }

        private void Awake()
        {
            IsActive = true;
            Position = this.transform.position;
        }

        public void OnSpawn()
        {
            IsActive = true;
        }

        public void OnDespawn()
        {
            this.transform.SetParent(null);
            Owner.RemoveBlock(this);
            IsActive = false;
        }

        public void SetPos(Vector2 pos)
        {
            Position = pos;
            transform.position = pos;
        }

        public void DespawnSelf()
        {
            LeanPool.Despawn(this);
        }

        public void SetOwner(BlockUnit blockUnit)
        {
            Owner = blockUnit;
        }
    }
}