using Raccoon.Core;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Ability
{
    public class OnDoWorkAddValueMultiplier : MonoBehaviour, IOnDoWork
    {
        public float Multiplier = 0.5f;
        private WorkComponent _workComponent;
        private HexCell _cell;

        public void SetOwner(WorkComponent workComponent)
        {
            _workComponent = workComponent;
            Multiplier = 0.01f * _workComponent.CurrentCharacter.Home.BuildingParameter.Parameter0;
        }

        public void Execute()
        {
            var coord = _workComponent.CurrentCharacter.GetCurrentCoord();
            _cell = GameData.Instance.GetCell(coord);
            _cell.PlaceableData.AddPriceMultiplier(_workComponent.CurrentCharacter, Multiplier);
        }

        public void ResetComponent()
        {
            _cell.PlaceableData.RemovePriceMultiplier(_workComponent.CurrentCharacter);
        }
    }
}