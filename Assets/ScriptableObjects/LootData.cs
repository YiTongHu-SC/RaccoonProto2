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
        public ItemData ItemData;
        public float Weight;
    }

    [CreateAssetMenu(fileName = "LootData", menuName = "LootData", order = 0)]
    public class LootData : ScriptableObject
    {
        [FormerlySerializedAs("Items")] public List<ItemWeight> ItemWeightData;
    }
}