using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;

namespace Raccoon.Core
{
    public class GraphicQualityManager
    {
        /// <summary>
        /// 使用Unity的平台设置画质选项
        /// </summary>
        /// <param name="graphicQuality">画质选项枚举，会自动转换至Unity平台的索引</param>
        public void SetQualityLevel(GraphicQuality graphicQuality)
        {
            var targetLevel = 0;
            switch (graphicQuality)
            {
                case GraphicQuality.LOW:
                    targetLevel = 0;
                    Application.targetFrameRate = 30;
                    QualitySettings.vSyncCount = 0;
                    break;
                case GraphicQuality.MID:
                    targetLevel = 2;
                    Application.targetFrameRate = 60;
                    QualitySettings.vSyncCount = 1;
                    break;
                case GraphicQuality.ULTRA:
                    targetLevel = 5;
                    Application.targetFrameRate = -1;
                    QualitySettings.vSyncCount = 1;
                    break;
            }

            QualitySettings.SetQualityLevel(targetLevel, true);
        }
    }

    /// <summary>
    /// 画质枚举，对应Unity的Project Settings中的Quality的档位索引
    /// </summary>
    public enum GraphicQuality
    {
        /// <summary>
        /// 对应索引0的最低的Very Low档位
        /// </summary>
        LOW = 0,
        /// <summary>
        /// 对应索引2的Medium档位
        /// </summary>
        MID = 1,
        /// <summary>
        /// 对应索引5的Ultra档位
        /// </summary>
        ULTRA = 2
    }
}
