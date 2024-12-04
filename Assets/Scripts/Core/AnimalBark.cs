using System;
using System.Collections.Generic;
using DG.Tweening;
using Lean.Pool;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    public class AnimalBark : MonoBehaviour, IPoolable
    {
        [SerializeField] private List<SpriteRenderer> Sprites;
        [SerializeField] private float FadeDuration;
        [SerializeField] private float StartDistance;
        [SerializeField] private float EndDistance;
        [SerializeField] private Vector2 BarkRange = new Vector2(30, 150);
        private SpriteRenderer _renderer;
        private Color _color;
        private float _timer;

        public void OnSpawn()
        {
            _timer = 0;
            foreach (var sprite in Sprites)
            {
                sprite.gameObject.SetActive(false);
            }

            _renderer = Sprites[Random.Range(0, Sprites.Count)];
            _renderer.gameObject.SetActive(true);
            _color = _renderer.color;
            _color.a = 1f;
            _renderer.color = _color;
            Move();
        }

        private void Move()
        {
            float angle = Mathf.Deg2Rad * Random.Range(BarkRange[0], BarkRange[1]);
            Vector3 direction = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);
            transform.position += direction * StartDistance;
            transform.DOMove(transform.position + direction * EndDistance, FadeDuration);
            _renderer.DOFade(0, FadeDuration);
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer >= FadeDuration)
            {
                LeanPool.Despawn(gameObject);
            }
        }

        public void OnDespawn()
        {
        }
    }
}