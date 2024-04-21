using System;
using Core;
using DefaultNamespace;
using Lean.Pool;
using Matrix;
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
        [SerializeField] private RectTransform UISocket;
        private SpawnHeroSocket _spawnHeroSocket;
        private SpawnSocket[] _spawnSockets;
        private float _timer;
        private float _totalDuration;
        private ShowItemInfoUI _showItemInfo;
        private bool _isItemInfoOn;
        public Vector2 MousePosition;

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
            _isItemInfoOn = false;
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

        private void OnEnable()
        {
            GameEvent.Instance.OnPointerEnterEvent.EventRaised += PointerEnterItem;
            GameEvent.Instance.OnPointerExitEvent.EventRaised += PointerExitItem;
            GameEvent.Instance.OnPointerMoveEvent.EventRaised += PointerMoveItem;
        }

        private void OnDisable()
        {
            GameEvent.Instance.OnPointerEnterEvent.EventRaised -= PointerEnterItem;
            GameEvent.Instance.OnPointerExitEvent.EventRaised -= PointerExitItem;
            GameEvent.Instance.OnPointerMoveEvent.EventRaised -= PointerMoveItem;
        }

        private void PointerEnterItem()
        {
            _isItemInfoOn = true;
            _showItemInfo = LeanPool.Spawn(GameData.Instance.ShowItemInfoGo, UISocket);
            _showItemInfo.SetInfo(GameData.Instance.CurrentPointerItem);
            Debug.Log("PointerEnterItem");
        }

        private void PointerExitItem()
        {
            _isItemInfoOn = false;
            LeanPool.Despawn(_showItemInfo);
            Debug.Log("PointerExitItem");
        }

        private void PointerMoveItem()
        {
        }

        private void Update()
        {
            GlobalLight.intensity = GameConfig.Instance.TimeToLight(GameData.Instance.TimeProgress);

            if (_isItemInfoOn)
            {
                _showItemInfo.SetPos(GameData.Instance.MousePosition);
            }
        }
    }
}