using System;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;

namespace Core
{
    public abstract class WorkAbleObject : MonoBehaviour, IPoolable
    {
        public AbstractPawn Owner;
        public BlockShow BlockShow { get; private set; }
        public bool IsWorkAble { get; protected set; }
        public Vector2 Position => BlockShow.Position;
        public bool IsActive { get; set; }

        public virtual void Awake()
        {
            BlockShow = GetComponent<BlockShow>();
        }

        public void SetOwner(AbstractPawn pawn)
        {
            Owner = pawn;
        }

        private void Start()
        {
            IsWorkAble = true;
        }

        public virtual void Perform()
        {
        }

        public virtual void OnSpawn()
        {
            IsActive = true;
            IsWorkAble = true;
            GameData.Instance.AddWorkAble(this);
        }

        public virtual void OnDespawn()
        {
        }

        public virtual void FixedUpdate()
        {
        }

        protected void DespawnSelf()
        {
            IsActive = false;
            LeanPool.Despawn(this);
        }
    }
}