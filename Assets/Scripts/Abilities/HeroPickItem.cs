using System;
using System.Collections.Generic;
using Core;
using UnityEngine;

namespace Raccoon.Abilities
{
    public class HeroPickItem : HeroAbility
    {
        public override void FixedProcessAbility()
        {
            base.FixedProcessAbility();
            var res = new List<Collider2D> { };
            Owner.Controller.Box.Overlap(results: res);
            foreach (var col in res)
            {
                if (col.TryGetComponent<Item>(out Item item))
                {
                    item.OnPick();
                }
            }
        }
    }
}