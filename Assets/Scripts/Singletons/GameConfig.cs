using System.Collections.Generic;
using Matrix;
using Matrix.Tools;
using Raccoon.Core;
using UnityEngine;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Singleton/GameConfig", order = 0)]
    public class GameConfig : SingletonScriptableObject<GameConfig>
    {
        [Header("一天时长（分钟）")] public float DayDuration = 8.0f;
        public int CoordW = 10;
        public int CoordH = 10;
        public int InitCellRange = 3;
        public float CameraScaleSpeed = 1;
        public float CameraInitScale = 4;
        public float CameraMaxScale = 10;
        public float CameraMinScale = 3;
        public float CameraMoveSpeed = 10;
        public int InitCoins = 10;
        public int InitStamina = 10;
        public int MaxStamina = 10;
        public int StaminaRecovery = 10;
        public int ClickStamina = 10;
        public int ClickWorkForce = 10;
        public float ClickWorkInterval = 0;
        public int InitExp = 0;
        public List<int> InitUnlock;
        public CardPriceData CardPriceData;
        public List<string> Tips;
        public List<Vector2> DayVignetteParameters;
        public Color GreenColor;
        public Color RedColor;
        public Color BlackColor;
        public Color WhiteColor;
        public float TouchDuration = 0.8f;
        public Vector2 DetailPosLimit;
        public float StartDayDelay = 1.0f;
        public float GiftWeight = 0.05f;
        public int MaxStaminaCount { get; private set; }

        public override void Init()
        {
            MaxStaminaCount = MaxStamina / ClickStamina;
        }

        public float TimeToVignette(float t)
        {
            var t0 = 0f;
            var start = 0f;
            foreach (var parameter in DayVignetteParameters)
            {
                if (t < parameter.x)
                {
                    var intensity = Mathf.Lerp(start, parameter.y, (t - t0) / (parameter.x - t0));
                    return intensity;
                }
                else
                {
                    t0 = parameter.x;
                    start = parameter.y;
                }
            }

            return 0;
        }
    }
}