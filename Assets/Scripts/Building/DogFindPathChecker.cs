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

        public bool CheckIsTarget(HexCell cell)
        {
            return cell.CellHold.HasEnemy;
        }
    }
}