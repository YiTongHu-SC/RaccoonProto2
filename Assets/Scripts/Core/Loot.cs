using System;
using System.Collections.Generic;
using Core;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon
{
    [SelectionBase]
    [RequireComponent(typeof(HitComponent))]
    public class Loot : MonoBehaviour, IPoolable
    {
        public bool UseCustomLootData;
        public LootData LootData;
        private List<float> _cumulativeProbability;
        public float MinSpeed = 2;
        public float MaxSpeed = 8;
        private HealthComponent _healthComponent;

        private void Awake()
        {
            _cumulativeProbability = new List<float>();
            _healthComponent = GetComponent<HealthComponent>();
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

        public void SpawnItems(Vector2 hitDir)
        {
            // Debug.Log("SpawnItems");
            var item = LeanPool.Spawn(GameData.Instance.ItemPawn);
            if (UseCustomLootData)
            {
                var r = Random.value;
                var findItemIndex = 0;
                for (int i = 0; i < _cumulativeProbability.Count; i++)
                {
                    if (r < _cumulativeProbability[i])
                    {
                        findItemIndex = i;
                        break;
                    }
                }

                item.Init(GameData.Instance.ItemDataDict[LootData.ItemWeightData[findItemIndex].ItemId]);
            }
            else
            {
                item.Init(GameData.Instance.GetRandomItem());
            }

            var velocity = Quaternion.Euler(0, 0, Random.Range(-60, 60)) * hitDir;
            item.Controller.SetPosition(transform.position);
            item.Controller.SetMovement(Random.Range(MinSpeed, MaxSpeed) * velocity.normalized);
            item.Controller.RotatePresentation = true;
            item.Controller.SetRotation(Random.Range(0, 360));
            float dir = 2 * Random.Range(0, 2) - 1;
            item.Controller.SetRotate(dir * Random.Range(80, 100));
        }

        public void OnSpawn()
        {
            _healthComponent.Init();
        }

        public void OnDespawn()
        {
        }
    }
}