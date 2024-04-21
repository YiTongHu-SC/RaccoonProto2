using System;
using UnityEngine;

namespace Raccoon
{
    public class ItemSlot
    {
        public int SlotId = 0;
        public bool HasItem;
        public ItemData HoldItem;
        public int Num;

        public ItemSlot(int slotId)
        {
            SlotId = slotId;
            ResetSlot();
        }

        public void ResetSlot()
        {
            HasItem = false;
            Num = 0;
        }

        public void SetItem(ItemData itemData)
        {
            HasItem = true;
            Num = 1;
            HoldItem = itemData;
        }
    }
}