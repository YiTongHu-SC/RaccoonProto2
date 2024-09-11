using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class Food : MonoBehaviour, IPoolable
    {
        [SerializeField] private SpriteRenderer MainImage;

        public void SetItemData(int foodId)
        {
            MainImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(foodId);
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }

        public void DespawnSelf()
        {
            LeanPool.Despawn(this);
        }
    }
}