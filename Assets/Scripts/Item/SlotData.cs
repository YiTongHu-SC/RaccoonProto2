using System;
using UnityEngine;

namespace Raccoon
{
    public class SlotData
    {
        public ItemData ItemData;
        public int ItemNum;
        public int SlotId { get; }
        public bool IsHoldItem { get; private set; }

        public SlotData(int slotId)
        {
            ItemNum = 0;
            SlotId = slotId;
            ResetSlot();
        }

        public void ResetSlot()
        {
            IsHoldItem = false;
            ItemNum = 0;
        }

        public void SetItem(ItemData itemData, int num = 1)
        {
            IsHoldItem = true;
            ItemNum = num;
            ItemData = itemData;
        }
    }
}