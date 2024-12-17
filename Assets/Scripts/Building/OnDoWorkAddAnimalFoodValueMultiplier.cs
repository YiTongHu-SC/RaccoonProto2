using Raccoon.Ability;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class OnDoWorkAddAnimalFoodValueMultiplier : MonoBehaviour, IOnDoWork
    {
        public float Multiplier = 0.3f;
        private WorkComponent _workComponent;
        private HexCell _cell;

        public void SetOwner(WorkComponent workComponent)
        {
            _workComponent = workComponent;
        }

        public void Execute()
        {
            Multiplier = 0.01f * _workComponent.CurrentCharacter.Home.BuildingParameter.Parameter0;
            var coord = _workComponent.CurrentCharacter.GetCurrentCoord();
            _cell = GameData.Instance.GetCell(coord);
            _cell.PlaceableData.AddAnimalFoodPriceMultiplier(_workComponent.CurrentCharacter, Multiplier);
        }

        public void ResetComponent()
        {
            _cell.PlaceableData.RemoveAnimalFoodPriceMultiplier(_workComponent.CurrentCharacter);
        }
    }
}