using Raccoon.Ability;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class FindPathCheckerCommon : MonoBehaviour, IFindPathChecker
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
            // 排除收获工作
            if (findWork is Crop { PlantState: PlantStatus.Harvest }) return false;
            findWork.SetWorker(_owner.Owner);
            _owner.ResetTarget(findWork);
            return true;
        }

        /// <summary>
        /// 每帧检查目标合法性
        /// </summary>
        /// <returns></returns>
        public bool UpdateTargetState()
        {
            if (_owner.CurrentTarget == null) return false;
            if (_owner.CurrentTarget is Placeable findWork)
            {
                if (findWork.IsDead) return false;
                if (findWork is Building && findWork == _owner.Owner.Home) return false;
                if (findWork is Crop { PlantState: PlantStatus.Harvest }) return false;
                return findWork.WorkState != WorkState.Done &&
                       (!findWork.CurrentWorker || findWork.CurrentWorker == _owner.Owner);
            }

            return false;
        }
    }
}