using System;
using Raccoon.Ability;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class ClickAddCoinsComponent : PlaceAbleComponent
    {
        public long AddCoins = 1;
        private long _addCoins;

        public override void OnTriggerClick()
        {
            base.OnTriggerClick();
            float mul = PlaceOwner.CurrentCell.PlaceableData.TotalBuildingBuffMultiplier;
            _addCoins = Convert.ToInt64(mul * AddCoins);
            GameData.Instance.AddCoins(_addCoins);
            GameData.Instance.GameUI.ShowAddCoinsDelay(_addCoins,
                this.transform.position + PlaceOwner.ShowTipOffset * Vector3.up);
            PlaceOwner.TriggerBounce();
        }
    }
}