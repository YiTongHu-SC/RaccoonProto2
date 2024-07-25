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
        public float TimeNode1 = 0.1f;
        public float TimeNode2 = 0.6f;
        public float TimeNode3 = 0.8f;
        public float TimeNode4 = 1f;
        public float Light0 = 0.6f;
        public float Light1 = 1.0f;
        public float Light2 = 0f;
        public int MaxSlots = 12;
        public Vector2 Offset;
        public float HoldScale = 2.0f;
        public int CoordScale = 1;
        public int CoordW = 10;
        public int CoordH = 10;
        public float GrowInterval = 0.5f;
        public Color ColorLocked;
        public Color ColorUnLocked;
        public Color ColorUnLockable;
        public int InitCellRange = 3;
        public Color ColorPermitted;
        public Color ColorNotPermitted;
        public float CameraScaleSpeed = 1;
        public float CameraInitScale = 4;
        public float CameraMaxScale = 10;
        public float CameraMinScale = 3;
        public float CameraMoveSpeed = 10;
        public int InitCoins = 10;
        public int GachaCost = 100;
        public int ClickWorkForce = 10;
        public int ClickWorkInterval = 0;
        public int InitExp = 0;
        public int CoinsBuyLand = 100;
        public int CoinsRefresh = 100;
        public List<int> InitUnlockCrops;
        public CardPriceData CardPriceData;

        public override void Init()
        {
        }

        public float TimeToLight(float val)
        {
            var light = 0f;
            if (val < TimeNode1)
            {
                light = Mathf.Lerp(Light0, Light1, val / TimeNode1);
            }
            else if (val < TimeNode2)
            {
                light = Light1;
            }
            else if (val < TimeNode3)
            {
                light = Mathf.Lerp(Light1, Light2, (val - TimeNode2) / (TimeNode3 - TimeNode2));
            }
            else
            {
                light = Light2;
            }

            return light;
        }
    }
}