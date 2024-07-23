using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.Serialization;

namespace Raccoon
{
    [Serializable]
    public struct ItemWeight
    {
        public int ItemId;
        public float Weight;
    }

    [CreateAssetMenu(fileName = "LootData", menuName = "Data/LootData", order = 0)]
    public class LootData : ScriptableObject
    {
        public List<ItemWeight> ItemWeightData;
    }
}