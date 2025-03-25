using Raccoon.Ability;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class FindPathHarvestChecker : MonoBehaviour, IFindPathChecker
    {
        private FindPathComponent _owner;

        public void SetOwner(FindPathComponent owner)
        {
            _owner = owner;
        }

        /// <summary>
        /// 检查目标单元格上是否存在合法目标
        /// </summary>
        /// <param name="cell"></param>
        /// <returns></returns>
        public bool TryRegisterTarget(HexCell cell)
        {
            if (!GameData.Instance.BuildingDataManager.TryGetWork(cell, out Placeable findWork)) return false;
            if (findWork.WorkState == WorkState.Done ||
                (findWork.CurrentWorker && findWork.CurrentWorker != _owner.Owner)) return false;
            // 收获筒仓
            if (findWork.ItemType == ItemType.Building)
            {
                findWork.SetWorker(_owner.Owner);
                _owner.ResetTarget(findWork);
                return true;
            }

            // 不是粮仓，判断是否是成熟作物
            if (findWork is Crop crop)
            {
                if (crop.PlantState != PlantStatus.Harvest) return false;
                findWork.SetWorker(_owner.Owner);
                _owner.ResetTarget(findWork);
                return true;
            }

            return false;
        }

        /// <summary>
        /// 每帧检查目标合法性
        /// </summary>
        /// <returns></returns>
        public bool UpdateTargetState()
        {
            if (_owner.CurrentTarget == null) return false;
            if (_owner.CurrentTarget is Building && _owner.CurrentTarget == _owner.Owner.Home) return false;
            if (_owner.CurrentTarget is Placeable { ItemType: ItemType.Building })
            {
                return true;
            }

            if (_owner.CurrentTarget is Crop crop)
            {
                if (crop.WorkState == WorkState.Done ||
                    (crop.CurrentWorker && crop.CurrentWorker != _owner.Owner)) return false;
                return crop.PlantState == PlantStatus.Harvest;
            }

            return false;
        }
    }
}