using System;
using System.Collections.Generic;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    public class WorldProps : MonoBehaviour
    {
        [SerializeField] private Transform PropSocket;
        [SerializeField] private float HorizontalOffset = 5;
        [SerializeField] private Vector2 CloudSpeedLimit;
        [SerializeField] private Vector2 GenerateCloudDurationLimit;

        [Tooltip("防止云重合，Lambda越大，云生成位置越可能排斥")] //
        [SerializeField]
        [Range(0, 1)]
        private float CloudPosLambda;

        private List<Cloud> _clouds;
        private List<Cloud> _cloudsDespawn;
        private float _timer;
        private float _duration;
        private float _lastGeneratePosY;
        private float MinPosX => GameData.Instance.CameraController.GameViewMinPosHard.x - HorizontalOffset;
        private float MaxPosX => GameData.Instance.CameraController.GameViewMaxPosHard.x + HorizontalOffset;
        private float MinPosY => GameData.Instance.CameraController.GameViewMinPosHard.y - HorizontalOffset;
        private float MaxPosY => GameData.Instance.CameraController.GameViewMaxPosHard.y + HorizontalOffset;

        private void Awake()
        {
            _clouds = new List<Cloud>();
            _cloudsDespawn = new List<Cloud>();
        }

        private void Start()
        {
            _lastGeneratePosY = 0;
            _timer = 0;
            _duration = GenerateCloudDurationLimit[0] / (MaxPosY - MinPosX);
        }

        private void Update()
        {
            if (GameData.Instance.GameManager.IsPaused) return;
            _timer += Time.deltaTime;
            if (_timer > _duration)
            {
                _timer = 0;
                _duration = Random.Range(GenerateCloudDurationLimit[0], GenerateCloudDurationLimit[1]);
                _duration /= MaxPosY - MinPosX;
                GenerateCloud();
            }

            // cloud Tick, Recycle
            _cloudsDespawn.Clear();
            foreach (var cloud in _clouds)
            {
                cloud.Tick(Time.deltaTime);
                if (cloud.transform.position.x > MaxPosX)
                {
                    cloud.DespawnSelf();
                    _cloudsDespawn.Add(cloud);
                }
            }

            foreach (var cloudRemove in _cloudsDespawn)
            {
                _clouds.Remove(cloudRemove);
            }
        }

        private void GenerateCloud()
        {
            var index = Random.Range(0, GameData.Instance.CloudPrefabs.Count);
            var cloud = LeanPool.Spawn(GameData.Instance.CloudPrefabs[index], PropSocket);
            cloud.SetSpeed(Random.Range(CloudSpeedLimit[0], CloudSpeedLimit[1]));
            var posY = Random.Range(MinPosY, MaxPosY);
            _lastGeneratePosY += (1 + CloudPosLambda) * (posY - _lastGeneratePosY);
            _lastGeneratePosY = Mathf.Clamp(_lastGeneratePosY, MinPosY, MaxPosY);
            cloud.transform.position = new Vector3(MinPosX, _lastGeneratePosY, 0);
            _clouds.Add(cloud);
        }
    }
}