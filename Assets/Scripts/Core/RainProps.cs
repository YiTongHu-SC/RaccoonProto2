using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    public class RainPropsData
    {
        public bool IsOnRain;
        public float CurrentRainVal;
        public float RainTimer;
    }

    public class RainProps : MonoBehaviour, IPropController
    {
        public Transform PropSocket;
        public float RainProbabilityCVal = 0.2f;
        public AnimationCurve RainRateCurve;
        private RainVfx _rainVfx;
        private float _currentRainVal;
        private float RainTimer { get; set; }
        private float RainDuration { get; set; }

        public void RainStart()
        {
            RainTimer = 0;
            GameData.Instance.IsOnRain = true;
            _rainVfx = (RainVfx)LeanPool.Spawn(GameData.Instance.RainVFXPrefab, PropSocket, false);
            _rainVfx.transform.position = Vector3.zero;
            _rainVfx.SetSpawnRate(0);
            GameEvent.Instance.RainStartEvent.RaiseEvent();
        }

        public void RainStop()
        {
            GameData.Instance.IsOnRain = false;
            if (_rainVfx)
            {
                _rainVfx.KillSelf();
            }

            GameEvent.Instance.RainStopEvent.RaiseEvent();
        }

        private void CheckRainLogic()
        {
            if (GameData.Instance.LevelDirector.Date < GameConfig.Instance.StartRainDate)
            {
                // 前 N 天 不会下雨
                return;
            }

            if (GameData.Instance.LevelDirector.Date == GameConfig.Instance.StartRainDate)
            {
                // 第 N 天 必定下雨
                _currentRainVal = RainProbabilityCVal;
                RainStart();
                return;
            }

            if (GameData.Instance.LevelDirector.Date == GameConfig.Instance.StartRainDate + 1)
            {
                // 第 N+1 天 不下雨
                return;
            }

            if (Random.value < _currentRainVal)
            {
                _currentRainVal = RainProbabilityCVal;
                RainStart();
            }
            else
            {
                _currentRainVal += RainProbabilityCVal;
            }
        }

        private void OnDisable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised -= CheckRainLogic;
        }

        private void OnEnable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised += CheckRainLogic;
        }

        public void Init()
        {
            RainProbabilityCVal = GameConfig.Instance.RainProbabilityCVal;
            _currentRainVal = RainProbabilityCVal;
            GameData.Instance.IsOnRain = false;
            var totalDuration = GameConfig.Instance.DayDuration + GameConfig.Instance.NightDuration;
            RainDuration = 0.9f * totalDuration * 60;
        }

        public void Tick(float deltaTime)
        {
            if (!GameData.Instance.IsOnRain) return;
            RainTimer += deltaTime;
            var rainRate = (int)RainRateCurve.Evaluate(RainTimer / RainDuration);
            _rainVfx.SetSpawnRate(rainRate);
            if (RainTimer > RainDuration)
            {
                RainStop();
            }
        }

        public RainPropsData GetSavingData()
        {
            var savingData = new RainPropsData()
            {
                IsOnRain = GameData.Instance.IsOnRain,
                CurrentRainVal = _currentRainVal,
                RainTimer = RainTimer,
            };
            return savingData;
        }

        public void LoadSavingData(RainPropsData rainPropsData)
        {
            GameData.Instance.IsOnRain = rainPropsData.IsOnRain;
            if (GameData.Instance.IsOnRain)
            {
                RainStart();
            }

            _currentRainVal = rainPropsData.CurrentRainVal;
            RainTimer = rainPropsData.RainTimer;
        }

        public void AddRainProbability(float totalAddProbability)
        {
            _currentRainVal += totalAddProbability;
        }
    }
}