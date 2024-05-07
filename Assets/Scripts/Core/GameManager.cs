using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Core
{
    public class GameManager : MonoBehaviour
    {
        private void Awake()
        {
            GameEvent.Instance.Init();
            GameConfig.Instance.Init();
            GameData.Instance.Init();
        }
    }
}