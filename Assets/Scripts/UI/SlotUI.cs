using Lean.Pool;
using Raccoon;
using UnityEngine;

namespace UI
{
    public class SlotUI : MonoBehaviour, IPoolable
    {
        public RectTransform Socket;
        public int SlotID { get; private set; }
        public ItemIcon CurrentIcon { get; set; }
        public bool IsHoldItem { get; set; }

        public void Init(int slotId)
        {
            SlotID = slotId;
            IsHoldItem = false;
        }

        public void OnSpawn()
        {
            IsHoldItem = false;
        }

        public void OnDespawn()
        {
        }
    }
}