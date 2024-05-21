using UnityEngine;

namespace Raccoon.Core
{
    public class WorkComponent : MonoBehaviour
    {
        public Building Owner { get; private set; }

        public virtual void Init()
        {
        }

        public virtual void SetOwner(Building owner)
        {
            Owner = owner;
        }

        public virtual void ResetComponent()
        {
        }

        public virtual void FixedTick(float deltaTime)
        {
        }
    }
}