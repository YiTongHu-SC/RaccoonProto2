using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class ProduceFoodUnderTime : PlaceAbleComponent
    {
        public float Duration;
        private bool HasFood { get; set; }
        [SerializeField] private Transform Socket;
        public int FoodID;
        private float Timer { get; set; }
        private Food _food;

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
            base.FixedTick(deltaTime);
            Timer += deltaTime;
            if (Timer > Duration)
            {
                ProduceFood();
            }
        }

        private void ProduceFood()
        {
            HasFood = true;
            Owner.CanTriggerClick = true;
            _food = GameData.Instance.SpawnFood(FoodID, Socket);
        }

        public override void OnTriggerClick()
        {
            base.OnTriggerClick();
            HasFood = false;
            Owner.CanTriggerClick = false;
        }

        public override void GetPlaceableParameters(out List<string> output)
        {
            base.GetPlaceableParameters(out output);
        }

        public override void LoadPlaceableParameters(List<string> output)
        {
            base.LoadPlaceableParameters(output);
        }
    }
}