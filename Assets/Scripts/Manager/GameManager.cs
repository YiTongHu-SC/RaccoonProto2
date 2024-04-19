using System;
using Core;
using DefaultNamespace;
using Lean.Pool;
using Matrix;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private Transform HealthBarSocket;
        private SpawnHeroSocket _spawnHeroSocket;
        private SpawnSocket[] _spawnSockets;

        private void Awake()
        {
            GameData.Instance.Init();
            GameEvent.Instance.Init();
            GameData.Instance.HealthBarSocket = HealthBarSocket;
            _spawnHeroSocket = FindAnyObjectByType<SpawnHeroSocket>();
            _spawnSockets = FindObjectsByType<SpawnSocket>(FindObjectsSortMode.None);
        }

        private void Start()
        {
            GameData.Instance.SpawnHero(_spawnHeroSocket.transform);

            foreach (var spawnSocket in _spawnSockets)
            {
                GameData.Instance.SpawnLootObject(spawnSocket.transform);
            }
        }
    }
}