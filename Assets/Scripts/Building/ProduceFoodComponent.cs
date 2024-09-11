using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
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
            // TODO: 生产Food
            _food = GameData.Instance.SpawnFood(FoodID, Socket);
            Debug.Log("Produce Food");
        }

        public override void OnTriggerClick()
        {
            base.OnTriggerClick();
            _hasFood = false;
            _home.CanTriggerClick = false;
            // TODO: 收取Food
            if (_food)
            {
                _food.DespawnSelf();
            }

            Debug.Log("Take Food");
        }
    }
}