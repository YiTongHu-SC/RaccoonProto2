using System;
using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class BuildingShow : MonoBehaviour, IPoolable
    {
        private List<MaterialAutoSetUp> ModelSetUps { get; set; }
        public bool IsAlive { get; set; }

        private void Awake()
        {
            ModelSetUps = GetComponentsInChildren<MaterialAutoSetUp>().ToList();
        }

        private void SetPos(Vector3 pos)
        {
            transform.position = pos;
        }

        public void OnSpawn()
        {
            IsAlive = true;
            foreach (var setUp in ModelSetUps)
            {
                setUp.SetAlpha(0.5f);
            }

            SetPos(GameData.Instance.GamePlayerInput.CurrentCoord.Position);
        }

        public void OnDespawn()
        {
            IsAlive = false;
        }

        private void Update()
        {
            SetPos(GameData.Instance.GamePlayerInput.CurrentCoord.Position);
        }

        public void KillSelf()
        {
            LeanPool.Despawn(this);
        }

        [ContextMenu("ClearOtherComponents")]
        public void ClearOtherComponents()
        {
            var components = GetComponents<MonoBehaviour>();
            var maxDestroy = components.Length - 1;
            var num = 0;
            while (num < maxDestroy)
            {
                foreach (var component in components)
                {
                    if (!component || component == this) return;
                    try
                    {
                        DestroyImmediate(component);
                        num += 1;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                    }
                }
            }

            if (TryGetComponent<Rigidbody2D>(out var rigidbody1))
            {
                DestroyImmediate(rigidbody1);
            }
        }
    }
}