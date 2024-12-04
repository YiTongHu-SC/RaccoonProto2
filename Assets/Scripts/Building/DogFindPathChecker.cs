using Raccoon.Ability;
using Raccoon.Grid;
using UnityEngine;

namespace Raccoon.Core
{
    public class DogFindPathChecker : MonoBehaviour, IFindPathChecker
    {
        private FindPathComponent _owner;

        public void SetOwner(FindPathComponent owner)
        {
            _owner = owner;
        }

        /// <summary>
        /// 遍历每一个Enemy, 检查是否被标记
        /// </summary>
        /// <param name="cell"></param>
        /// <returns></returns>
        public bool TryRegisterTarget(HexCell cell)
        {
            if (!cell.CellHold.HasEnemy) return false;
            foreach (var enemy in cell.CellHold.Enemies)
            {
                if (enemy.IsInteractable && !enemy.CurrentWorker)
                {
                    enemy.SetWorker(_owner.Owner);
                    _owner.ResetTarget(enemy);
                    return true;
                }
            }

            return false;
        }

        public bool UpdateTargetState()
        {
            if (_owner.CurrentTarget == null) return false;
            return _owner.CurrentTarget.IsInteractable;
        }
    }
}