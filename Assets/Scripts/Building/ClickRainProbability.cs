using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class ClickRainProbability : PlaceAbleComponent
    {
        public float Cost;
        public float AddProbability;
        private float _totalAddProbability;

        public override void OnPlace()
        {
            base.OnPlace();
            PlaceOwner.SetClickCoins(Cost);
        }

        public override void OnTriggerClick()
        {
            base.OnTriggerClick();
            float mul = PlaceOwner.CurrentCell.PlaceableData.TotalBuildingBuffMultiplier;
            _totalAddProbability = AddProbability * mul;
            GameData.Instance.AddRainProbability(_totalAddProbability);
            PlaceOwner.TriggerBounce();
        }
    }
}