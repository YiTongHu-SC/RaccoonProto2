using System;
using System.Collections.Generic;
using UnityEngine;

namespace Raccoon.Core
{
    [Serializable]
    public struct LandMass
    {
        public int ItemID;
        public List<Vector3Int> LandPos;
    }

    [CreateAssetMenu(fileName = "LandMassData", menuName = "LandMassData", order = 0)]
    public class LandMassData : ScriptableObject
    {
        public LandMass DefaultLand;
        public List<LandMass> LandMasses;
        private Dictionary<int, LandMass> LandMassDict { get; set; }

        public void Init()
        {
            LandMassDict = new Dictionary<int, LandMass>();
            foreach (var landMass in LandMasses)
            {
                LandMassDict.Add(landMass.ItemID, landMass);
            }
        }

        public LandMass GetLandData(int itemId)
        {
            if (LandMassDict.TryGetValue(itemId, out var data))
            {
                return data;
            }
            else
            {
                return DefaultLand;
            }
        }
    }
}