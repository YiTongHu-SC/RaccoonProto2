using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    /// <summary>
    /// 根据收获价值产出食物
    /// </summary>
    [DisallowMultipleComponent]
    public class TentProduceFoodComponent : PlaceAbleComponent
    {
        [SerializeField] private long FullFoodNum = 30;
        [SerializeField] private Transform Socket;
        [SerializeField] private int FoodID;
        private Tent _home;
        private Food _food;
        private long _currentCoins;
        private long _currentFoodNum;
        private bool HasFood { get; set; }

        public override void OnPlace()
        {
            base.OnPlace();
            if (TryGetComponent(out _home))
            {
                _home.Hero.OnGotFood += OnGotFood;
                _home.Hero.OnGotCoins += OnGotCoins;
                _home.CanTriggerClick = false;
            }

            Owner.CanTriggerClick = false;
            Owner.ClickCostStamina = true;
        }

        public override void Init()
        {
            base.Init();
            _currentCoins = 0;
            _currentFoodNum = 0;
            HasFood = false;
            _food = null;
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            if (_home)
            {
                _home.Hero.OnGotFood -= OnGotFood;
                _home.Hero.OnGotCoins -= OnGotCoins;
            }
        }

        private void OnGotCoins(long addCoins)
        {
            if (HasFood) return;
            _currentCoins += addCoins;
        }

        private void OnGotFood(long addFoodNum)
        {
            if (HasFood) return;
            _currentFoodNum += addFoodNum;
            if (_currentFoodNum >= FullFoodNum)
            {
                ProduceFood();
            }
        }

        private void ProduceFood()
        {
            _currentCoins = 0;
            _currentFoodNum = 0;
            HasFood = true;
            _home.CanTriggerClick = true;
            _home.Hero.IsBaseActive = false;
            _food = GameData.Instance.SpawnFood(FoodID, Socket);
        }

        public override void OnTriggerClick()
        {
            base.OnTriggerClick();
            HasFood = false;
            _home.CanTriggerClick = false;
            _home.Hero.IsBaseActive = true;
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
            output.Add(_currentFoodNum.ToString());
        }

        public override void LoadPlaceableParameters(List<string> output)
        {
            base.LoadPlaceableParameters(output);
            HasFood = Convert.ToBoolean(output[0]);
            _currentCoins = Convert.ToInt64(output[1]);
            _currentFoodNum = Convert.ToInt64(output[2]);
            if (HasFood)
            {
                ProduceFood();
            }
        }
    }
}