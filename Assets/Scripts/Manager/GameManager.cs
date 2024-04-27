using System;
using Core;
using Raccoon.Singletons;
using UI;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Raccoon
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private RectTransform HealthBarSocket;
        [SerializeField] private Light2D GlobalLight;
        private SpawnSocket _spawnHeroSocket;
        public SpawnSocket[] SpawnSockets;
        private float _timer;
        private float _totalDuration;
        private LevelDirector LevelDirector { get; set; }
        private InputManager _inputManager;

        private void Awake()
        {
            GameConfig.Instance.Init();
            GameData.Instance.Init();
            GameEvent.Instance.Init();
            GameData.Instance.HealthBarSocket = HealthBarSocket;
            SpawnSockets = FindObjectsByType<SpawnSocket>(FindObjectsSortMode.None);
            foreach (var socket in SpawnSockets)
            {
                if (socket.SpawnType == SpawnType.Hero)
                {
                    _spawnHeroSocket = socket;
                }
            }

            LevelDirector = GetComponent<LevelDirector>();
            _inputManager = GetComponent<InputManager>();
            GameData.Instance.RegisterInputManager(_inputManager);
        }

        private void Start()
        {
            GameData.Instance.Camera = Camera.main;
            GameData.Instance.GameManager = this;
            GameData.Instance.SpawnHero(_spawnHeroSocket.transform);

            foreach (var socket in SpawnSockets)
            {
                switch (socket.SpawnType)
                {
                    case SpawnType.WorkAble:
                        GameData.Instance.SpawnWorkAble(socket.transform);
                        break;
                    case SpawnType.Loot:
                        GameData.Instance.SpawnLootObject(socket.transform);
                        break;
                }
            }

            _timer = 0;
            _totalDuration = GameConfig.Instance.DayDuration * 60;
            GlobalLight.intensity = 0;

            LevelDirector.Init();
        }

        private void FixedUpdate()
        {
            _timer += Time.fixedDeltaTime;
            if (_timer > _totalDuration)
            {
                _timer = 0;
                LevelDirector.ResetDirector();
            }

            GameData.Instance.CurrentTimeTick =
                Mathf.FloorToInt(GameConfig.Instance.TotalTimeLen * _timer / _totalDuration);
            LevelDirector.Tick();
        }

        private void Update()
        {
            GlobalLight.intensity = GameConfig.Instance.TimeToLight(GameData.Instance.TimeProgress);
        }
    }
}