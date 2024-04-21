using System;
using Core;
using DefaultNamespace;
using Lean.Pool;
using Matrix;
using Matrix.Tools;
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
        private SpawnHeroSocket _spawnHeroSocket;
        private SpawnSocket[] _spawnSockets;
        private float _timer;
        private float _totalDuration;

        private void Awake()
        {
            GameConfig.Instance.Init();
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

            _timer = 0;
            _totalDuration = GameConfig.Instance.DayDuration * 60;
            GlobalLight.intensity = 0;
        }

        private void FixedUpdate()
        {
            _timer += Time.fixedDeltaTime;
            if (_timer > _totalDuration)
            {
                _timer = 0;
            }

            GameData.Instance.CurrentTimeTick =
                Mathf.FloorToInt(GameConfig.Instance.TotalTimeLen * _timer / _totalDuration);
        }

        private void Update()
        {
            GlobalLight.intensity = GameConfig.Instance.TimeToLight(GameData.Instance.TimeProgress);
        }
    }
}