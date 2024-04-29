using Raccoon.Singletons;
using UnityEngine;

namespace Core
{
    [SelectionBase]
    public class Pawn : AbstractPawn
    {
        public override void OnDespawn()
        {
            base.OnDespawn();
            GameData.Instance.TryRemoveEnemy(this);
        }
    }
}