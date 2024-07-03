using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class Tent : Placeable
    {
        private static readonly int Bounce = Animator.StringToHash("Bounce");
        private Animator BuildingAnimator { get; set; }

        protected override void Awake()
        {
            base.Awake();
            BuildingAnimator = GetComponentInChildren<Animator>();
        }

        public override void OnPlacePawn()
        {
            BuildingAnimator.SetTrigger(Bounce);
            var character = GameData.Instance.SpawnHeroAt(this.transform);
            character.SetVisibility(false);
            character.SetHome(this);
            base.OnPlacePawn();
        }
    }
}