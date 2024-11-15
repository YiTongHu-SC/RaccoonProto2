using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class LevelData
    {
        public bool IsOnDayTime;
        public int Date;
        public float DayTimer;
        public float NightTimer;
    }

    /// <summary>
    /// 关卡管理
    /// 时间系统、天气系统、敌人刷新
    /// </summary>
    public class LevelDirector : MonoBehaviour
    {
        public EnemyManager EnemyManager { get; private set; }
        private float DayTimer { get; set; }
        private float NightTimer { get; set; }
        private float MaxDayTime { get; set; }
        private float MaxNightTime { get; set; }
        public float TimeProgress => DayTimeProgress + NightTimeProgress;
        public float DayTimeProgress => Mathf.Clamp01(DayTimer / MaxDayTime);
        public float NightTimeProgress => Mathf.Clamp01(NightTimer / MaxNightTime);
        public int Date { get; private set; }
        public bool IsOnDayTime { get; private set; }
        private bool _isLoadData;

        private void Awake()
        {
            EnemyManager = GetComponentInChildren<EnemyManager>();
            _isLoadData = false;
        }

        private void Start()
        {
            GameData.Instance.LevelDirector = this;
            Init();
        }

        private void Init()
        {
            DayTimer = 0;
            NightTimer = 0;
            MaxDayTime = GameConfig.Instance.DayDuration * 60;
            MaxNightTime = GameConfig.Instance.NightDuration * 60;
            Date = 0;
            IsOnDayTime = true;
        }

        public void PlayStart()
        {
            if (_isLoadData) return;
            DayTimer = 0;
            Date = 1;
            GameEvent.Instance.DayStartEvent.RaiseEvent();
        }

        public void FixedTick(float deltaTime)
        {
            if (IsOnDayTime)
            {
                DayTimer += deltaTime;
                if (DayTimer > MaxDayTime)
                {
                    UpdateDateTime();
                }
            }
            else
            {
                NightTimer += deltaTime;
                if (NightTimer > MaxNightTime)
                {
                    UpdateDateTime();
                }
            }

            EnemyManager.FixedTick(deltaTime);
        }

        public void Tick(float deltaTime)
        {
            // 白天黑夜遮罩
            var intensity = GameConfig.Instance.TimeToVignette(TimeProgress);
            GameData.Instance.CameraController.SetVignette(intensity);
            // EnemyManger
            EnemyManager.Tick(deltaTime);
        }

        private void UpdateDateTime()
        {
            if (IsOnDayTime)
            {
                IsOnDayTime = false;
                GameEvent.Instance.NightStartEvent.RaiseEvent();
            }
            else
            {
                IsOnDayTime = true;
                DayTimer = 0;
                NightTimer = 0;
                Date++;
                GameData.Instance.SetStaminaFull();
                GameEvent.Instance.DayStartEvent.RaiseEvent();
            }
        }

        public LevelData GetLevelData()
        {
            return new LevelData()
            {
                IsOnDayTime = IsOnDayTime,
                Date = Date,
                DayTimer = DayTimer,
                NightTimer = NightTimer
            };
        }

        public void LoadLevelData(LevelData levelData)
        {
            _isLoadData = true;
            IsOnDayTime = levelData.IsOnDayTime;
            Date = levelData.Date;
            DayTimer = levelData.DayTimer;
            NightTimer = levelData.NightTimer;
        }
    }
}