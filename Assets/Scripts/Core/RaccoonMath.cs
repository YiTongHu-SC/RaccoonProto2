using System;
using UnityEngine;

namespace Raccoon.Core
{
    public static class RaccoonMath
    {
        public const float RayMaxDistance = 20;
        public const float Epsilon = 0.001f;
        public const float MoveEpsilon = 0.2f;
        public const int IntRate = 1000;
        public const float ClickTriggerRadius = 0.2f;
        public const float DespawnDelay = 0.3f;
        public const float DespawnDelay2 = 0.3f;
        public const float CHECK_INTERVAL = 0.3f;
        public const int SignificantDigitsNum = 3;

        /// <summary>
        /// 保留最高位有效数字，其余置零
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static long KeepSignificantDigits(long num)
        {
            if (num <= 0)
            {
                return 0;
            }

            // 确定整数的位数
            int digitCount = Mathf.RoundToInt(Mathf.Log10(num) + 1);
            int significantDigitsToKeep = Mathf.Min(SignificantDigitsNum, digitCount);

            // 计算需要移动的位数，以提取最高3位有效数字
            int shiftAmount = digitCount - significantDigitsToKeep;

            long significantDigits = (long)(Mathf.Pow(10, shiftAmount) + 0.1f);
            // 提取最高3位有效数字
            long result = num / significantDigits;

            // 将提取的数字乘以对应的10的幂次方，恢复到合适的量级，其余位置零
            result *= significantDigits;

            return result;
        }
    }
}