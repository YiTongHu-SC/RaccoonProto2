using System;
using System.Collections.Generic;
using UnityEngine;

namespace Raccoon
{
    [Serializable]
    public struct ItemWeight
    {
        public GameObject Item;
        public float Weight;
    }

    [CreateAssetMenu(fileName = "LootData", menuName = "LootData", order = 0)]
    public class LootData : ScriptableObject
    {
        public List<ItemWeight> Items;
    }
}