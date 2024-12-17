using Raccoon.Ability;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class PlantCropChecker : MonoBehaviour, IFindPathChecker
    {
        private FindPathComponent _owner;

        public void SetOwner(FindPathComponent owner)
        {
            _owner = owner;
        }

        /// <summary>
        /// 检查地块是否符合种植条件
        /// </summary>
        /// <param name="cell"></param>
        /// <returns></returns>
        public bool TryRegisterTarget(HexCell cell)
        {
            if (cell.CellHold.IsHolding) return false;
            if (cell.CellHold.HasPlantTool)
            {
                if (cell.CellHold.PlantTool.CurrentWorker is null)
                {
                    cell.CellHold.PlantTool.SetWorker(_owner.Owner);
                    _owner.ResetTarget(cell.CellHold.PlantTool);
                    return true;
                }

                if (cell.CellHold.PlantTool.CurrentWorker == _owner.Owner)
                {
                    // cell.CellHold.PlantTool.SetWorker(_owner.Owner);
                    _owner.ResetTarget(cell.CellHold.PlantTool);
                    return true;
                }
            }
            else
            {
                var plantCrop = GameData.Instance.SpawnPlantCropTool(cell);
                plantCrop.SetWorker(_owner.Owner);
                _owner.ResetTarget(plantCrop);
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
            if (_owner.CurrentTarget is PlantCropTool findWork)
            {
                if (findWork.IsDead) return false;
                return findWork.WorkState != WorkState.Done &&
                       (!findWork.CurrentWorker || findWork.CurrentWorker == _owner.Owner);
            }

            return false;
        }
    }
}