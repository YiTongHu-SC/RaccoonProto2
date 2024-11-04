using System;
using System.Collections;
using Lean.Pool;
using Raccoon.Grid;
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
        public float LightingTimer;
    }

    public class RainProps : MonoBehaviour, IPropController
    {
        public float LightingRate = 1;
        public Transform PropSocket;
        public float RainProbabilityCVal = 0.2f;
        public AnimationCurve RainRateCurve;
        private RainVfx _rainVfx;
        private float _currentRainVal;
        private float RainTimer { get; set; }
        private float RainDuration { get; set; }
        private float _lightingDuration;
        private float LightingTimer { get; set; }

        private void RainStart()
        {
            RainTimer = 0;
            LightingTimer = 0;
            GameData.Instance.IsOnRain = true;
            _rainVfx = (RainVfx)LeanPool.Spawn(GameData.Instance.RainVFXPrefab, PropSocket, false);
            _rainVfx.transform.position = Vector3.zero;
            _rainVfx.SetSpawnRate(0);
        }

        private void RainStop()
        {
            GameData.Instance.IsOnRain = false;
            if (_rainVfx)
            {
                _rainVfx.KillSelf();
            }
        }

        private void CheckRainLogic()
        {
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
            LightingRate = GameConfig.Instance.LightingRate;
            _currentRainVal = RainProbabilityCVal;
            GameData.Instance.IsOnRain = false;
            var totalDuration = GameConfig.Instance.DayDuration + GameConfig.Instance.NightDuration;
            RainDuration = 0.9f * totalDuration * 60;
            _lightingDuration = 1 / LightingRate;
        }

        public void Tick(float deltaTime)
        {
            if (!GameData.Instance.IsOnRain) return;
            RainTimer += deltaTime;
            var rainRate = (int)RainRateCurve.Evaluate(RainTimer / RainDuration);
            _rainVfx.SetSpawnRate(rainRate);
            // lighting
            LightingTimer += 2f * Random.value * deltaTime;
            if (LightingTimer > _lightingDuration)
            {
                Lighting();
            }

            if (RainTimer > RainDuration)
            {
                RainStop();
            }
        }

        private void Lighting()
        {
            LightingTimer = 0;
            var cellNum = GameData.Instance.BuildingDataManager.DynamicCells.Count;
            var cell = GameData.Instance.BuildingDataManager.DynamicCells[Random.Range(0, cellNum - 1)];
            var pos = cell.Coord.Position;
            StartCoroutine(DeActiveCellDelay(cell, 0.3f));
            LeanPool.Spawn(GameData.Instance.LightingVfxPrefab, pos, Quaternion.identity);
        }

        IEnumerator DeActiveCellDelay(HexCell cell, float delay)
        {
            yield return new WaitForSeconds(delay);
            cell.CellHold.HardDeleteCell();
            cell.HexCellArea.SetHexState(HexCellState.DeActive);
        }

        public RainPropsData GetSavingData()
        {
            var savingData = new RainPropsData()
            {
                IsOnRain = GameData.Instance.IsOnRain,
                CurrentRainVal = _currentRainVal,
                RainTimer = RainTimer,
                LightingTimer = LightingTimer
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
            LightingTimer = rainPropsData.LightingTimer;
        }

        public void AddRainProbability(float totalAddProbability)
        {
            _currentRainVal += totalAddProbability;
        }
    }
}