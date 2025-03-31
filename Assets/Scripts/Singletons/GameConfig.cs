using System.Collections.Generic;
using Matrix.Tools;
using UnityEngine;

namespace Raccoon.Singletons
{
    public enum GameVersion
    {
        Demo,
        Release
    }

    [CreateAssetMenu(fileName = "GameConfig", menuName = "Singleton/GameConfig", order = 0)]
    public class GameConfig : SingletonScriptableObject<GameConfig>
    {
        public GameVersion GameVersion;

        [Header("时间参数")]
        [Tooltip("白天时长（分钟）")] public float DayDuration = 2f;

        [Tooltip("夜晚时长（分钟）")] public float NightDuration = 1f;

        [Header("环境参数")]
        public float LightingRate = 1;

        public float RainProbabilityCVal = 0.3f;
        public int MaxEnemyNum = 12;
        public int MaxEnemyDate = 30;
        public long ClickBirdAddCoinsPerDay = 4;
        public float RainGrowBuff = 0.15f;
        public float RainDeBuff = 0.8f;
        public int StartRainDate = 4;

        [Header("任务")]
        public int ResentTaskNum = 3;

        [Header("相机参数")]
        public int CoordW = 10;

        public int CoordH = 10;
        public float CameraScaleSpeed = 1;
        public float CameraInitScale = 4;
        public float CameraMaxScale = 10;
        public float CameraMinScale = 3;
        public float CameraMoveSpeed = 10;
        public float CameraMoveSpeed1 = 10;
        public float CameraRestriction = 5;
        public Vector2 CameraRestrictionGlobal;
        public float PointerOffsetScale;

        [Header("初始化参数")]
        public int InitCellRange = 3;

        public long InitCoins = 10;
        public int InitStamina = 10;
        public int MaxStamina = 10;
        public int StaminaRecovery = 10;
        public int ClickStamina = 10;
        public int ClickWorkForce = 10;
        public float ClickWorkPercent = 0.16f;
        public float ClickWorkInterval = 0;
        public int InitExp = 0;
        public List<int> InitUnlock;
        public CardPriceData CardPriceData;
        public List<string> Tips;
        public float GameLoadingMinTime = 5f;

        [Header("白天夜晚效果参数")]
        // 线性插值
        public List<Vector2> DayVignetteParameters;

        [Header("地图参数")]
        // 动态地图扩展
        public int MapSize = 30;

        public Vector2Int InitBoundMin;
        public Vector2Int InitBoundMax;

        [Header("Settings")]
        public long SaveFileVersion = 2024111401;

        public long ValidateSaveFileVersion = 2024111401;

        public float DefaultBgVolume = .5f;
        public float DefaultSfxVolume = .5f;
        public float DefaultEnvVolume = .5f;

        // 其他设置
        public float TwoFingerDetectDelay = 0.1f;
        public Color GreenColor;

        public Color RedColor;
        public Color BlackColor;
        public Color WhiteColor;
        [Tooltip("地块被雷击后恢复需要的时间（s）")]
        public float HexCellDeActiveDuration = 3;
        public float TouchDuration = 0.8f;
        public Vector2 DetailPosLimit;
        public float StartDayDelay = 1.0f;
        public float GiftWeight = 0.05f;
        public CardPoolData CardPoolDataCommon;
        public int LandID = 200000;
        public float EnterPlayDuration = 0.5f;
        public int MaxStaminaCount { get; private set; }

        public float ShowAddDelayFirst = 0.2f;
        public float ShowAddDelaySecond = 0.5f;
        public MapSpriteData MapSpriteData;
        public string CropImagePath;
        public int PreloadNum = 1000;
        public List<Vector2Int> ScreenSizes = new List<Vector2Int>();
        public Vector2Int DefaultScreenSize = new Vector2Int(2560, 1440);

        [Header("Achievements")]
        public long AchCoins0 = 1000;

        public long AchCoins1 = 50000;
        public long AchCoins2 = 1000000;
        public long AchCoins3 = 1000000000;
        public long AchCoinsProduce0 = 100;
        public long AchCoinsProduce1 = 10000;
        public long AchCoinsProduce2 = 200000;
        public int AchUnLockIndex = 2;
        public int AchTouchAnimals = 100;
        public int AchCollectAnimals = 30;
        public int AchAttackBirds = 1000;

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