using System;
using System.Collections.Generic;
using UnityEngine;

namespace Raccoon
{
    [Serializable]
    public struct CardPackDataStruct
    {
        public bool IsFinalLevel;
        public int CardPackID;
        public List<int> UnLockCards;
    }

    [CreateAssetMenu(fileName = "CoinsTaskData", menuName = "Data/CoinsTaskData", order = 0)]
    public class CoinsTaskData : ScriptableObject
    {
        public List<CardPackDataStruct> CardPackDataStructs;
    }
}