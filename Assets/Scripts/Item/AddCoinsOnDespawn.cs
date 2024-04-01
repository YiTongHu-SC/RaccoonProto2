using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    public class AddCoinsOnDespawn : ItemComponent
    {
        [SerializeField] private int Coins;
        public override void OnDespawn()
        {
            base.OnDespawn();
            GameData.Instance.AddCoins(Coins);
        }
    }
}