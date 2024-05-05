using Lean.Pool;
using UnityEngine;

namespace Core
{
    public class BlockShow : MonoBehaviour, IPoolable
    {
        public BlockType BlockType;
        public bool IsActive { get; set; }
        public Vector2 Position { get; set; }

        public void OnSpawn()
        {
            IsActive = true;
        }

        public void OnDespawn()
        {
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
    }
}