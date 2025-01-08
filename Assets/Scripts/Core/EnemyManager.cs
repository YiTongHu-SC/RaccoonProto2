using System;
using System.Collections;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    public class EnemyManager : MonoBehaviour
    {
        public AnimationCurve EnemyNumCurve;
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
            StartCoroutine(SpawnEnemiesCoroutine());
        }

        IEnumerator SpawnEnemiesCoroutine()
        {
            var timeIndex =
                Mathf.Clamp01((float)GameData.Instance.LevelDirector.Date / GameConfig.Instance.MaxEnemyDate);
            int enemyNum = Mathf.RoundToInt(GameConfig.Instance.MaxEnemyNum *
                                            EnemyNumCurve.Evaluate(timeIndex));
            for (int i = 0; i < enemyNum; i++)
            {
                yield return new WaitForSeconds(0.5f);
                RefreshRandPos();
                EnemySocket.position = GetOutSidePos();
                GameData.Instance.SpawnEnemy(EnemySocket);
            }
        }

        public void Tick(float deltaTime)
        {
            if (IsRefreshEnemy && GameData.Instance.LevelDirector.NightTimeProgress > RefreshTime)
            {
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
            if (GameData.Instance.SaveManager.IsZenMode) return;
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