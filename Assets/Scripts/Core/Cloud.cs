using System;
using DG.Tweening;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class Cloud : MonoBehaviour, IPoolable
    {
        [SerializeField] private Color Color0;
        [SerializeField] private Color Color1;
        [SerializeField] private float InitAlpha;
        [SerializeField] private float SwitchColorDuration = 3;
        private SpriteRenderer _mainSprite;
        private float _speed;
        private bool IsOnBlack { get; set; }

        public float Alpha
        {
            get => _mainSprite.color.a;
            set => SetAlpha(value);
        }

        private void Awake()
        {
            _mainSprite = GetComponent<SpriteRenderer>();
            IsOnBlack = false;
            _mainSprite.color = Color0;
            SetAlpha(InitAlpha);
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

        public void SetSpeed(float speed)
        {
            _speed = speed;
        }

        public void Tick(float deltaTime)
        {
            transform.position += _speed * deltaTime * Vector3.right;
            if (!IsOnBlack && GameData.Instance.IsOnRain)
            {
                ToBlack();
            }
            else if (IsOnBlack && !GameData.Instance.IsOnRain)
            {
                ToWhite();
            }
        }

        private void ToWhite()
        {
            IsOnBlack = false;
            _mainSprite.DOColor(Color0, SwitchColorDuration);
        }

        private void ToBlack()
        {
            IsOnBlack = true;
            _mainSprite.DOColor(Color1, SwitchColorDuration);
        }

        private void SetAlpha(float a)
        {
            var c = _mainSprite.color;
            c.a = a;
            _mainSprite.color = c;
        }
    }
}