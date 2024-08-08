using System;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    public class EnemyManager : MonoBehaviour
    {
        [SerializeField] private Character EnemyPrefab;
        [SerializeField] private Transform EnemySocket;
        [SerializeField] private Vector2 EnemySpawnOffset;
        public float EnemyProbability = 0.8f;

        private float _randomHorizontal = 0;

        [Tooltip("最晚刷新时间")] // 最晚刷新时间
        public float LateRefreshTimeScale = 0.5f;

        private float RefreshTime { get; set; }
        private bool IsRefreshEnemy { get; set; }

        private void Start()
        {
            IsRefreshEnemy = false;
        }

        private void SpawnEnemies()
        {
            EnemySocket.position = GetOutSidePos();
            GameData.Instance.SpawnCharacter(EnemyPrefab, EnemySocket);
        }

        public void Tick(float deltaTime)
        {
            if (IsRefreshEnemy && GameData.Instance.LevelDirector.NightTimeProgress > RefreshTime)
            {
                RefreshRandPos();
                SpawnEnemies();
                IsRefreshEnemy = false;
            }
        }

        public void FixedTick(float deltaTime)
        {
            if (GameData.Instance.LevelDirector.IsOnDayTime) return;
        }

        private void OnEnable()
        {
            GameEvent.Instance.NightStartEvent.EventRaised += OnNightStart;
        }

        private void OnDisable()
        {
            GameEvent.Instance.NightStartEvent.EventRaised -= OnNightStart;
        }

        private void OnNightStart()
        {
            var rnd = Random.value;

            if (rnd < EnemyProbability)
            {
                RefreshTime = rnd * LateRefreshTimeScale;
                IsRefreshEnemy = true;
            }
        }

        private void RefreshRandPos()
        {
            _randomHorizontal = 20 * (Random.value - 0.5f);
        }

        public Vector2 GetOutSidePos()
        {
            var topPos = new Vector2(0.5f * Screen.width, Screen.height);
            var position = (Vector2)GameData.Instance.MainCamera.ScreenToWorldPoint(topPos) + EnemySpawnOffset;
            return position + _randomHorizontal * Vector2.right;
        }
    }
}