using Raccoon.Ability;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class PigFindPathChecker : MonoBehaviour, IFindPathChecker
    {
        private FindPathComponent _owner;

        public void SetOwner(FindPathComponent owner)
        {
            _owner = owner;
        }

        public bool TryRegisterTarget(HexCell cell)
        {
            if (!GameData.Instance.BuildingDataManager.TryGetWork(cell, out Placeable findWork)) return false;
            if (findWork.WorkState == WorkState.Done ||
                (findWork.CurrentWorker && findWork.CurrentWorker != _owner.Owner)) return false;
            if (findWork is not Crop crop) return false;
            if (crop.PlantState != PlantStatus.Harvest) return false;
            findWork.SetWorker(_owner.Owner);
            _owner.ResetTarget(findWork);
            return true;
        }

        public bool UpdateTargetState()
        {
            if (_owner.CurrentTarget == null) return false;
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