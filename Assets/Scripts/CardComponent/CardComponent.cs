using UI;
using UnityEngine;

namespace Raccoon.Core
{
    public abstract class CardComponent : MonoBehaviour
    {
        protected CardUI Owner;

        public void SetOwner(CardUI cardUI)
        {
            Owner = cardUI;
        }

        public abstract void OnPurchase();
    }
}