using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;

namespace Core
{
    public abstract class WorkAbleObject : MonoBehaviour, IPoolable
    {
        public BlockShow BlockShow { get; private set; }
        public bool IsWorkAble { get; protected set; }
        public Vector2 Position => BlockShow.Position;

        public virtual void Awake()
        {
            BlockShow = GetComponent<BlockShow>();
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
            IsWorkAble = true;
            GameData.Instance.AddWorkAble(this);
        }

        public virtual void OnDespawn()
        {
        }
    }
}