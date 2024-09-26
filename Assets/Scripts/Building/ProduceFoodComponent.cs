using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    /// <summary>
    /// 根据收获价值产出食物
    /// </summary>
    [DisallowMultipleComponent]
    public class ProduceFoodComponent : PlaceAbleComponent
    {
        [SerializeField] private int FullCoins;
        [SerializeField] private Transform Socket;
        [SerializeField] private int FoodID;
        private Tent _home;
        private int _currentCoins;
        private bool _hasFood;
        private Food _food;

        public override void OnPlace()
        {
            base.OnPlace();
            if (TryGetComponent(out _home))
            {
                _home.Hero.OnGotCoins += OnGotCoins;
                _home.CanTriggerClick = false;
            }
        }

        public override void Init()
        {
            base.Init();
            _currentCoins = 0;
            _hasFood = false;
            _food = null;
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            if (_home)
            {
                _home.Hero.OnGotCoins -= OnGotCoins;
            }
        }

        private void OnGotCoins(int addCoins)
        {
            if (_hasFood) return;
            _currentCoins += addCoins;
            if (_currentCoins >= FullCoins)
            {
                ProduceFood();
            }
        }

        private void ProduceFood()
        {
            _currentCoins = 0;
            _hasFood = true;
            _home.CanTriggerClick = true;
            _home.Hero.IsActive = false;
            _food = GameData.Instance.SpawnFood(FoodID, Socket);
        }

        public override void OnTriggerClick()
        {
            base.OnTriggerClick();
            _hasFood = false;
            _home.CanTriggerClick = false;
            _home.Hero.IsActive = true;
            if (_food)
            {
                _food.DespawnSelf();
                GameData.Instance.AddCoins(FullCoins);
                GameData.Instance.GameUI.ShowAddCoinsDelay(FullCoins, this.transform.position);
            }
        }
    }
}