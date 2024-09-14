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

        public bool CheckIsTarget(HexCell cell)
        {
            if (GameData.Instance.BuildingDataManager.TryGetWork(cell, out Placeable findWork))
            {
                if (findWork.WorkState != WorkState.Done &&
                    (!findWork.CurrentWorker || findWork.CurrentWorker == _owner.Owner))
                {
                    findWork.SetWorker(_owner.Owner);
                    _owner.ResetTarget(findWork);
                    return true;
                }
            }

            return false;
        }
    }
}