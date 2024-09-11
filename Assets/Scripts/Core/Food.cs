using System;
using System.Collections;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class Food : MonoBehaviour, IPoolable
    {
        private SpriteRenderer _mainImage;
        private Animator _pawnAnimator;
        private MaterialAutoSetUp _materialAutoSetUp;
        private static readonly int Bounce = Animator.StringToHash("Bounce");

        private void Awake()
        {
            _mainImage = GetComponentInChildren<SpriteRenderer>();
            _pawnAnimator = GetComponentInChildren<Animator>();
            _materialAutoSetUp = GetComponentInChildren<MaterialAutoSetUp>();
        }

        public void SetItemData(int foodId)
        {
            _mainImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(foodId);
        }

        public void OnSpawn()
        {
            TriggerBounce();
            _materialAutoSetUp.SetOutline(true);
        }

        public void OnDespawn()
        {
        }

        public void DespawnSelf()
        {
            TriggerBounce();
            StartCoroutine(DespawnDelay(RaccoonMath.DespawnDelay2));
        }

        private void TriggerBounce()
        {
            _pawnAnimator.SetTrigger(Bounce);
        }

        IEnumerator DespawnDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            LeanPool.Despawn(this);
        }
    }
}