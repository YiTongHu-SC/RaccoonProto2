using System;
using DefaultNamespace;
using Lean.Pool;
using Matrix;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private Hero Hero;
        [SerializeField] private SpawnSocket HeroSpawnSocket;

        private void Awake()
        {
            GameData.Instance.Init();
            GameEvent.Instance.Init();
        }

        private void Start()
        {
            var hero = LeanPool.Spawn(Hero, HeroSpawnSocket.transform.position, HeroSpawnSocket.transform.rotation);
            hero.Initialize();
            GameData.Instance.RegisterHero(hero);
           
        }
    }
}