using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class ProduceFoodUnderTime : PlaceAbleComponent
    {
        [SerializeField] private Transform Socket;
        public float Duration;
        private bool HasFood { get; set; }
        public int FoodID;
        private float Timer { get; set; }
        private Food _food;
        private long _currentCoins;

        public override void OnPlace()
        {
            base.OnPlace();
            _food = null;
            Timer = 0;
            HasFood = false;
            Owner.CanTriggerClick = false;
            Owner.ClickCostStamina = true;
        }

        public override void FixedTick(float deltaTime)
        {
            if (HasFood) return;
            base.FixedTick(deltaTime);
            Timer += deltaTime;
            if (Timer > Duration)
            {
                ProduceFood();
            }
        }

        private void ProduceFood()
        {
            Timer = 0;
            HasFood = true;
            Owner.CanTriggerClick = true;
            _food = GameData.Instance.SpawnFood(FoodID, Socket);
            _currentCoins = GameData.Instance.ItemDataManager.GetItemPrice(FoodID);
            PlaceOwner.ResetWork();
        }

        public override void OnTriggerClick()
        {
            base.OnTriggerClick();
            HasFood = false;
            Owner.CanTriggerClick = false;
            _food.DespawnSelf();
            _currentCoins = (long)(PlaceOwner.CurrentCell.PlaceableData.TotalAnimalFoodPriceMultiplier *
                                   _currentCoins);
            GameData.Instance.AddCoins(_currentCoins);
            GameData.Instance.GameUI.ShowAddCoinsDelay(_currentCoins, this.transform.position);
            PlaceOwner.SetWorkState(WorkState.Done);
            _currentCoins = 0;
        }

        public override void GetPlaceableParameters(out List<string> output)
        {
            base.GetPlaceableParameters(out output);
            output.Add(HasFood.ToString());
            output.Add(_currentCoins.ToString());
            output.Add(Timer.ToString("E2"));
        }

        public override void LoadPlaceableParameters(List<string> output)
        {
            base.LoadPlaceableParameters(output);
            HasFood = Convert.ToBoolean(output[0]);
            _currentCoins = Convert.ToInt64(output[1]);
            Timer = Convert.ToSingle(output[2]);
            if (HasFood)
            {
                ProduceFood();
            }
        }
    }
}