using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class Tent : Placeable
    {
        [Tooltip("每秒回复体力")] public int StaminaRecoverSpeed = 30;
        private static readonly int Bounce = Animator.StringToHash("Bounce");
        private Animator BuildingAnimator { get; set; }
        private Character _character;
        private float _timer;

        protected override void Awake()
        {
            base.Awake();
            BuildingAnimator = GetComponentInChildren<Animator>();
        }

        public override void OnPlacePawn()
        {
            TriggerBounce();
            _character = GameData.Instance.SpawnHeroAt(this.transform);
            _character.SetVisibility(false);
            _character.SetHome(this);
            base.OnPlacePawn();
        }

        public override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            if (_character.IsTired && !_character.IsVisible)
            {
                _character.AddStamina((int)(RaccoonMath.IntRate * StaminaRecoverSpeed * deltaTime));
            }
        }

        public void TriggerBounce()
        {
            BuildingAnimator.SetTrigger(Bounce);
        }
    }
}