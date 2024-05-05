using System;
using System.Collections.Generic;
using Raccoon;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Core
{
    [Serializable]
    public struct Wave
    {
        public float Time1;
        public float Time2;
    }

    public class LevelDirector : MonoBehaviour
    {
        [SerializeField] public List<Wave> Waves;
        private List<float> _timeFlags;
        private int _currentIndex;
        private List<SpawnSocket> _spawnSockets;

        private void Awake()
        {
            _timeFlags = new List<float>();
            _spawnSockets = new List<SpawnSocket>();
        }

        public void Init()
        {
            foreach (var spawnSocket in GameData.Instance.GameManager.SpawnSockets)
            {
                if (spawnSocket.SpawnType == SpawnType.Enemy)
                {
                    _spawnSockets.Add(spawnSocket);
                }
            }

            ResetDirector();
        }

        public void ResetDirector()
        {
            _currentIndex = 0;
            _timeFlags.Clear();
            foreach (var wave in Waves)
            {
                _timeFlags.Add(Random.Range(wave.Time1, wave.Time2));
            }
        }

        public void Tick()
        {
            if (_currentIndex >= _timeFlags.Count)
            {
                return;
            }

            if (GameData.Instance.TimeProgress > _timeFlags[_currentIndex])
            {
                Perform();
                _currentIndex += 1;
            }
        }

        /// <summary>
        /// 生成随机敌人
        /// </summary>
        private void Perform()
        {
            if (_spawnSockets.Count == 0) return;
            var r = Random.Range(0, _spawnSockets.Count);
            GameData.Instance.SpawnEnemy(_spawnSockets[r].transform);
        }
    }
}