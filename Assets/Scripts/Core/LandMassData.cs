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
        public List<LandMass> LandMasses;
    }
}