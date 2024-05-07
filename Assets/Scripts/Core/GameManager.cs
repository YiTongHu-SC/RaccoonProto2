using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class GameManager : MonoBehaviour
    {
        private SpawnSocket _heroSocket;
        private InputManager _inputManager;

        private void Awake()
        {
            GameEvent.Instance.Init();
            GameConfig.Instance.Init();
            GameData.Instance.Init();

            _inputManager = GetComponent<InputManager>();
        }

        private void Start()
        {
            _heroSocket = FindFirstObjectByType<SpawnSocket>();

            GameData.Instance.InputManager = _inputManager;
            var hero = GameData.Instance.SpawnHero(_heroSocket.transform);
            hero.SetInput(_inputManager);
        }
    }
}