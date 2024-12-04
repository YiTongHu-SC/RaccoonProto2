using Raccoon.Ability;
using Raccoon.Grid;

namespace Raccoon.Core
{
    public interface IFindPathChecker
    {
        public void SetOwner(FindPathComponent owner);
        public bool TryRegisterTarget(HexCell cell);
        bool UpdateTargetState();
    }
}