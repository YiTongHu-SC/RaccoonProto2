using System;
using System.Collections.Generic;
using UnityEngine;

namespace Raccoon
{
    [Serializable]
    public struct LandRndData
    {
        public Sprite Image;
        public float Weight;
    }

    [CreateAssetMenu(fileName = "MapSpriteData", menuName = "Data/MapSpriteData", order = 0)]
    public class MapSpriteData : ScriptableObject
    {
        public List<LandRndData> GrassLand;
        public List<LandRndData> SeaLandUnlockAble;
        public List<LandRndData> SeaLandLocked;
        public List<LandRndData> SeaLandStatic;
        public float TotalWeightGrass;
        public float TotalWeightUnlockAble;
        public float TotalWeightLocked;
        public float TotalWeightStatic;

        [ContextMenu("SetWeight")]
        private void SetWeight()
        {
            TotalWeightGrass = 0;
            foreach (var land in GrassLand)
            {
                TotalWeightGrass += land.Weight;
            }

            TotalWeightUnlockAble = 0;
            foreach (var land in SeaLandUnlockAble)
            {
                TotalWeightUnlockAble += land.Weight;
            }

            TotalWeightLocked = 0;
            foreach (var land in SeaLandLocked)
            {
                TotalWeightLocked += land.Weight;
            }

            TotalWeightStatic = 0;
            foreach (var land in SeaLandStatic)
            {
                TotalWeightStatic += land.Weight;
            }
        }
    }
}