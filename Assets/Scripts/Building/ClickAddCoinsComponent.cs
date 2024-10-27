using System;
using Raccoon.Ability;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class ClickAddCoinsComponent : PlaceAbleComponent
    {
        public int AddCoins = 1;
        private ulong _addCoins;

        public override void OnTriggerClick()
        {
            base.OnTriggerClick();
            float mul = PlaceOwner.CurrentCell.PlaceableData.TotalBuildingBuffMultiplier;
            _addCoins = Convert.ToUInt64(Mathf.RoundToInt(AddCoins * mul));
            GameData.Instance.AddCoins(_addCoins);
            GameData.Instance.GameUI.ShowAddCoinsDelay(_addCoins,
                this.transform.position + PlaceOwner.ShowTipOffset * Vector3.up);
            PlaceOwner.TriggerBounce();
        }
    }
}