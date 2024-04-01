using System;
using System.Collections.Generic;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon
{
    [RequireComponent(typeof(HitComponent))]
    public class Loot : MonoBehaviour
    {
        public LootData LootData;
        private List<float> _cumulativeProbability;
        public float MinSpeed = 2;
        public float MaxSpeed = 8;

        private void Awake()
        {
            _cumulativeProbability = new List<float>();
        }

        private void Start()
        {
            float current = 0;
            foreach (var itemWeight in LootData.ItemWeightData)
            {
                current += itemWeight.Weight;
                _cumulativeProbability.Add(current);
            }

            for (int i = 0; i < _cumulativeProbability.Count; i++)
            {
                _cumulativeProbability[i] /= current;
            }
        }

        private void OnEnable()
        {
#if UNITY_EDITOR

            GameEvent.Instance.GetItemEvent.EventRaised += SpawnItems;
#endif
        }

        private void OnDisable()
        {
#if UNITY_EDITOR
            GameEvent.Instance.GetItemEvent.EventRaised -= SpawnItems;
#endif
        }

        public void SpawnItems()
        {
            // Debug.Log("SpawnItems");
            var item = LeanPool.Spawn(GameData.Instance.ItemPawn);
            item.Init(GameData.Instance.GetRandomItem());
            var velocity = new Vector2(Random.value - 0.5f, Random.value - 0.5f);
            item.Controller.SetPosition(transform.position);
            item.Controller.SetMovement(Random.Range(MinSpeed, MaxSpeed) * velocity.normalized);
            item.Controller.RotatePresentation = true;
            item.Controller.SetRotation(Random.Range(0, 360));
            float dir = 2 * Random.Range(0, 2) - 1;
            item.Controller.SetRotate(dir * Random.Range(80, 100));
        }
    }
}