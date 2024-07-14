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
        [SerializeField] private int CloudNum = 3;
        [SerializeField] private Transform PropSocket;
        [SerializeField] private float HorizontalOffset = 5;
        [SerializeField] private Vector2 CloudSpeedLimit;
        [SerializeField] private Vector2 InitPosMin;
        [SerializeField] private Vector2 InitPosMax;
        private List<GameObject> CloudPrefabs { get; set; }
        private List<GameObject> Clouds { get; set; }
        private List<float> CloudSpeed { get; set; }
        private float MaxCoordX => GameData.Instance.CameraController.GameViewMinPos.x + HorizontalOffset;
        private float MinCoordX => GameData.Instance.CameraController.GameViewMinPos.x - HorizontalOffset;
        private float MaxCoordY => GameData.Instance.CameraController.GameViewMinPos.y + HorizontalOffset;
        private float MinCoordY => GameData.Instance.CameraController.GameViewMinPos.y - HorizontalOffset;

        private void Awake()
        {
            CloudPrefabs = new List<GameObject>();
            Clouds = new List<GameObject>();
            CloudSpeed = new List<float>();
        }

        private void Start()
        {
            LoadData();
            SpawnClouds();
        }

        private void SpawnClouds()
        {
            for (int i = 0; i < CloudNum; i++)
            {
                int ci = Random.Range(0, 3);
                var cloud = LeanPool.Spawn(CloudPrefabs[ci], PropSocket, false);
                cloud.transform.position = GetRandomInitPos();
                Clouds.Add(cloud);
                CloudSpeed.Add(GetRandomSpeed());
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
            for (int i = 0; i < Clouds.Count; i++)
            {
                Clouds[i].transform.position += Time.deltaTime * CloudSpeed[i] * Vector3.right;
            }

            for (int i = 0; i < Clouds.Count; i++)
            {
                if (Clouds[i].transform.position.x > MaxCoordX)
                {
                    LeanPool.Despawn(Clouds[i]);
                    int ci = Random.Range(0, 3);
                    Clouds[i] = LeanPool.Spawn(CloudPrefabs[ci]);
                    Clouds[i].transform.position = GetRandomLeftPos();
                    CloudSpeed[i] = GetRandomSpeed();
                }
            }
        }

        private Vector3 GetRandomLeftPos()
        {
            Vector3 initPos = Vector3.zero;
            initPos.x = MinCoordX;
            initPos.y = Random.Range(MinCoordY, MaxCoordY);
            return initPos;
        }

        private Vector3 GetRandomInitPos()
        {
            Vector3 initPos = Vector3.zero;
            initPos.x = Random.Range(InitPosMin.x, InitPosMax.x);
            initPos.y = Random.Range(InitPosMin.y, InitPosMax.y);
            return initPos;
        }

        private float GetRandomSpeed()
        {
            return Random.Range(CloudSpeedLimit[0], CloudSpeedLimit[1]);
        }
    }
}