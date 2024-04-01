using System;
using Lean.Pool;
using Matrix;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    [Serializable]
    public class ItemData
    {
        public int ItemID;
    }

    [SelectionBase]
    [RequireComponent(typeof(PawnController))]
    public class Item : MonoBehaviour, IPoolable
    {
        private ItemData _gameData;
        [SerializeField] private bool AutoDespawn = false;
        [SerializeField] private float LifeTime = 3;
        private ItemComponent[] _components;
        public PawnController Controller { get; private set; }
        private bool _isAlive;
        private float _timer;

        private void Awake()
        {
            Controller = GetComponent<PawnController>();
            _components = GetComponents<ItemComponent>();
        }

        private void Start()
        {
            _timer = 0;
            _isAlive = true;
        }

        public void OnSpawn()
        {
            _timer = 0;
            _isAlive = true;
        }

        public void OnDespawn()
        {
            foreach (var itemComponent in _components)
            {
                itemComponent.OnDespawn();
            }
        }

        private void FixedUpdate()
        {
            if (!_isAlive) return;
            if (AutoDespawn)
            {
                _timer += Time.fixedDeltaTime;
                if (_timer > LifeTime)
                {
                    _isAlive = false;
                    LeanPool.Despawn(this);
                }
            }
        }

        public void OnPick()
        {
            if (!_isAlive) return;
            _isAlive = false;
            GameData.Instance.AddHeroItem(_gameData);
            LeanPool.Despawn(this);
        }

        public void Init(ItemData gameData)
        {
            _gameData = gameData;
        }
    }
}