using System;
using System.Collections.Generic;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    [Serializable]
    public struct CloudZone
    {
        public Vector2 InitPosMin;
        public Vector2 InitPosMax;
    }

    public class WorldProps : MonoBehaviour
    {
        [SerializeField] private int CloudNum = 3;
        [SerializeField] private Transform PropSocket;
        [SerializeField] private float HorizontalOffset = 5;
        [SerializeField] private Vector2 CloudSpeedLimit;
        [SerializeField] private List<CloudZone> CloudZones;
        private List<List<GameObject>> _clouds;
        private List<GameObject> CloudPrefabs { get; set; }
        private List<float> CloudSpeed { get; set; }
        private float MaxCoordX => GameData.Instance.CameraController.GameViewMaxPosHard.x + HorizontalOffset;
        private float MinCoordX => GameData.Instance.CameraController.GameViewMinPosHard.x - HorizontalOffset;
        private float MaxCoordY => GameData.Instance.CameraController.GameViewMaxPosHard.y + HorizontalOffset;
        private float MinCoordY => GameData.Instance.CameraController.GameViewMinPosHard.y - HorizontalOffset;

        private void Awake()
        {
            _clouds = new List<List<GameObject>>();
            CloudPrefabs = new List<GameObject>();
            CloudSpeed = new List<float>();
        }

        private void Start()
        {
            for (int i = 0; i < CloudZones.Count; i++)
            {
                _clouds.Add(new List<GameObject>());
            }

            LoadData();
            SpawnClouds();
        }

        private void SpawnClouds()
        {
            for (int i = 0; i < CloudZones.Count; i++)
            {
                for (int j = 0; j < CloudNum; j++)
                {
                    int ci = Random.Range(0, CloudPrefabs.Count);
                    var cloud = LeanPool.Spawn(CloudPrefabs[ci], PropSocket, false);
                    cloud.transform.position = GetRandomInitPos(CloudZones[i]);
                    _clouds[i].Add(cloud);
                    CloudSpeed.Add(GetRandomSpeed());
                }
            }
        }

        private void LoadData()
        {
            CloudPrefabs.Add(Resources.Load<GameObject>("Prefab/Cloud_0"));
            CloudPrefabs.Add(Resources.Load<GameObject>("Prefab/Cloud_1"));
            CloudPrefabs.Add(Resources.Load<GameObject>("Prefab/Cloud_2"));
        }

        private void Update()
        {
            int index = 0;
            foreach (var cloudsList in _clouds)
            {
                foreach (var cloudGameObject in cloudsList)
                {
                    cloudGameObject.transform.position += Time.deltaTime * CloudSpeed[index] * Vector3.right;
                    index++;
                }
            }

            index = 0;
            for (var i = 0; i < _clouds.Count; i++)
            {
                for (var j = 0; j < _clouds[i].Count; j++)
                {
                    if (_clouds[i][j].transform.position.x > MaxCoordX)
                    {
                        LeanPool.Despawn(_clouds[i][j]);
                        var ci = Random.Range(0, CloudPrefabs.Count);
                        _clouds[i][j] = LeanPool.Spawn(CloudPrefabs[ci]);
                        _clouds[i][j].transform.position = GetRandomLeftPos(CloudZones[i]);
                        CloudSpeed[i] = GetRandomSpeed();
                    }

                    index++;
                }
            }
        }

        private Vector3 GetRandomLeftPos(CloudZone zone)
        {
            Vector3 initPos = Vector3.zero;
            initPos.x = MinCoordX;
            initPos.y = Random.Range(zone.InitPosMin.y, zone.InitPosMax.y);
            return initPos;
        }

        private Vector3 GetRandomInitPos(CloudZone zone)
        {
            Vector3 initPos = Vector3.zero;
            initPos.x = Random.Range(zone.InitPosMin.x, zone.InitPosMax.x);
            initPos.y = Random.Range(zone.InitPosMin.y, zone.InitPosMax.y);
            return initPos;
        }

        private float GetRandomSpeed()
        {
            return Random.Range(CloudSpeedLimit[0], CloudSpeedLimit[1]);
        }
    }
}