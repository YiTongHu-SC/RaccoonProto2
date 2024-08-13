using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class Tent : Placeable
    {
        [SerializeField] private Character HeroPrefab;
        [Tooltip("每秒回复体力")] public int StaminaRecoverSpeed = 30;
        private Character _character;

        public override void OnPlacePawn()
        {
            _character = GameData.Instance.SpawnCharacter(HeroPrefab, this.transform);
            _character.SetVisibility(false);
            _character.SetHome(this);
            base.OnPlacePawn();
        }

        public override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            if (!_character.IsActive && _character.IsOnRest)
            {
                _character.AddStamina((int)(RaccoonMath.IntRate * StaminaRecoverSpeed * deltaTime));
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            _character.KillSelfDelay(0);
        }
    }
}