using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Raccoon
{
    public class PackData
    {
        private List<SlotData> _slots;

        public PackData(int slotNum)
        {
            _slots = new List<SlotData>();
            for (int i = 0; i < slotNum; i++)
            {
                _slots.Add(new SlotData(slotId: i));
            }
        }

        public SlotData GetSlot(int i)
        {
            return _slots[i];
        }

        /// <summary>
        /// 尝试向背包添加物品
        /// </summary>
        /// <param name="item"></param>
        /// <param name="num"></param>
        /// <returns> slotId,-1 添加物品失败 </returns>
        public int TryAddItem(ItemData item, int num = 1)
        {
            if (item.StackAble)
            {
                // 可叠加物品
                // 检查是否在背包中
                foreach (var itemSlot in _slots.Where(itemSlot =>
                             itemSlot.IsHoldItem && itemSlot.ItemData.ItemID == item.ItemID))
                {
                    itemSlot.ItemNum += 1;
                    return itemSlot.SlotId;
                }
            }

            // 如果不在背包中，尝试添加进背包
            foreach (var itemSlot in _slots.Where(itemSlot => !itemSlot.IsHoldItem))
            {
                itemSlot.SetItem(item);
                return itemSlot.SlotId;
            }

            // 背包满了，返回false
            return -1;
        }

        public bool TryAddItemAt(int slotId, ItemData item, int num = 1)
        {
            var success = true;
            if (item.StackAble)
            {
                // 可叠加物品
                if (_slots[slotId].IsHoldItem)
                {
                    _slots[slotId].ItemNum += num;
                }
                else
                {
                    _slots[slotId].SetItem(item, num);
                }
            }
            else
            {
                // 不可叠加物品
                if (_slots[slotId].IsHoldItem)
                {
                    // 不能放入，因为已经有物品占用背包格子
                    success = false;
                }
                else
                {
                    _slots[slotId].SetItem(item, num);
                }
            }

            return success;
        }

        public void RemoveAt(int slotId)
        {
            _slots[slotId].ResetSlot();
        }

        public void SetAt(int slotId, ItemData item, int num = 1)
        {
            _slots[slotId].SetItem(item, num);
        }

        public void SwapItem(int origin, int target)
        {
            var item = _slots[origin].ItemData;
            var itemNum = _slots[origin].ItemNum;
            SetAt(origin, _slots[target].ItemData, _slots[target].ItemNum);
            SetAt(target, item, itemNum);
        }
    }
}