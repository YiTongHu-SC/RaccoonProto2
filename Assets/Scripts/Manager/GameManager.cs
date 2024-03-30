using System;
using Lean.Pool;
using Matrix;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private Hero Hero;
        [SerializeField] private Transform HeroSpawnSocket;

        private void Awake()
        {
            GameData.Instance.Init();
            GameEvent.Instance.Init();
        }

        private void Start()
        {
            var hero = LeanPool.Spawn(Hero, HeroSpawnSocket.position, HeroSpawnSocket.rotation);
            hero.Initialize();
        }
    }
}