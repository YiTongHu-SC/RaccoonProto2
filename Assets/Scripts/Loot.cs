using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    public class Loot : MonoBehaviour
    {
        public LootData LootData;

        private void OnEnable()
        {
            GameEvent.Instance.GetItemEvent.EventRaised += SpawnItems;
        }

        private void OnDisable()
        {
            GameEvent.Instance.GetItemEvent.EventRaised -= SpawnItems;
        }

        private void SpawnItems()
        {
            Debug.Log("test SpawnItems");
        }
    }
}