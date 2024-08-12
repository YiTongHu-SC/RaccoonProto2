using Raccoon.Ability;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class ClickAddCoinsComponent : PawnComponent
    {
        public int AddCoins = 1;
        private int _addCoins;
        private Placeable PlaceOwner { get; set; }

        public override void SetOwner(Pawn pawn)
        {
            base.SetOwner(pawn);
            PlaceOwner = (Placeable)Owner;
        }

        public override void HandleInput()
        {
        }

        public override void Tick(float deltaTime)
        {
        }

        public override void FixedTick(float deltaTime)
        {
        }

        public override void OnTriggerClick()
        {
            base.OnTriggerClick();
            float mul = PlaceOwner.CurrentCell.PlaceableData.TotalPriceMultiplier;
            _addCoins = Mathf.RoundToInt(AddCoins * mul);
            GameData.Instance.AddCoins(_addCoins);
            GameData.Instance.GameUI.ShowAddCoins(_addCoins,
                this.transform.position + PlaceOwner.ShowTipOffset * Vector3.up);
            PlaceOwner.TriggerBounce();
        }
    }
}