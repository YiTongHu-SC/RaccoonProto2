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
        private ulong _currentCoins;

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);
        }

        public override void OnPlace()
        {
            base.OnPlace();
            Timer = 0;
            _food = null;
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
        }

        public override void OnTriggerClick()
        {
            base.OnTriggerClick();
            HasFood = false;
            Owner.CanTriggerClick = false;
            if (_food)
            {
                _food.DespawnSelf();
                GameData.Instance.AddCoins(_currentCoins);
                GameData.Instance.GameUI.ShowAddCoinsDelay(_currentCoins, this.transform.position);
            }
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
            _currentCoins = Convert.ToUInt64(output[1]);
            Timer = Convert.ToSingle(output[2]);
            if (HasFood)
            {
                ProduceFood();
            }
        }
    }
}