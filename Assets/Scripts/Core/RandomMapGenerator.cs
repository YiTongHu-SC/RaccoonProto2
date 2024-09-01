using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    [Serializable]
    public struct MapItemWeight
    {
        public int ItemID;
        public float Weight;
    }

    public class RandomMapGenerator : MonoBehaviour
    {
        public Vector2 InitOffset;
        public float GrassWeight = 0.5f;
        public float RndDensity = 1;
        public float CropWeight;
        public List<MapItemWeight> ItemWeightsCrops;
        public float BuildingWeight;
        public List<MapItemWeight> ItemWeightsBuildings;
        private Dictionary<int, float> _cropWeights;
        private Dictionary<int, float> _buildingWeights;
        private bool _onInitMap;

        private void Awake()
        {
            _cropWeights = new Dictionary<int, float>();
            _buildingWeights = new Dictionary<int, float>();
        }

        private void Start()
        {
            InitWeights();
        }

        private void InitWeights()
        {
            // 归一化
            _cropWeights.Clear();
            foreach (var mapItemWeight in ItemWeightsCrops)
            {
                _cropWeights.Add(mapItemWeight.ItemID, mapItemWeight.Weight);
            }

            _buildingWeights.Clear();
            foreach (var mapItemWeight in ItemWeightsBuildings)
            {
                _buildingWeights.Add(mapItemWeight.ItemID, mapItemWeight.Weight);
            }

            float total = _cropWeights.Values.Sum();
            foreach (var itemID in _cropWeights.Keys.ToList())
            {
                _cropWeights[itemID] = _cropWeights[itemID] / total;
            }

            total = _buildingWeights.Values.Sum();
            foreach (var itemID in _buildingWeights.Keys.ToList())
            {
                _buildingWeights[itemID] = _buildingWeights[itemID] / total;
            }
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.M))
            {
                InitMap();
            }
#endif
        }

        private void InitMap()
        {
            _onInitMap = true;
            foreach (var cell in GameData.Instance.Cells)
            {
                var x = cell.Coord.InverseX * RndDensity + InitOffset.x;
                var y = cell.Coord.InverseY * RndDensity + InitOffset.y;
                var rnd = Mathf.PerlinNoise(x, y);
                if (rnd < GrassWeight)
                {
                    cell.HexCellArea.SetHexState(HexCellState.UnLocked);
                    StartCoroutine(PutItemDelay(cell, Random.value));
                }
                else
                {
                    cell.HexCellArea.SetHexState(HexCellState.Locked);
                }
            }

            foreach (var cell in GameData.Instance.Cells)
            {
                if (cell.HexCellArea.HexCellState == HexCellState.Locked)
                {
                    foreach (var neighbour in cell.GetNeighbours(1))
                    {
                        if (neighbour.HexCellArea.HexCellState == HexCellState.UnLocked)
                        {
                            cell.HexCellArea.SetHexState(HexCellState.UnLockAble);
                        }
                    }
                }
            }

            GameEvent.Instance.CellUpdateEvent.RaiseEvent();
            _onInitMap = false;
        }

        private void PutItem(HexCell cell, bool isCrop)
        {
            if (cell.CellHold.IsHolding)
            {
                cell.CellHold.CurrentPlaceable.KillSelf();
            }

            if (isCrop)
            {
                PutRandomCrop(cell);
                return;
            }

            var rnd = Random.value * (CropWeight + BuildingWeight);
            if (rnd < CropWeight)
            {
                PutRandomCrop(cell);
            }
            else
            {
                PutRandomBuilding(cell);
            }
        }

        private void PutRandomCrop(HexCell cell)
        {
            int target = 100000;
            var val = Random.value;
            float wei = 0;
            foreach (var itemID in _cropWeights.Keys)
            {
                wei += _cropWeights[itemID];
                if (val < wei)
                {
                    target = itemID;
                    break;
                }
            }

            var crop = GameData.Instance.SpawnCrop(target);
            cell.CellHold.SetPlaceable(crop);
        }

        private void PutRandomBuilding(HexCell cell)
        {
            int target = 200001;
            var val = Random.value;
            float wei = 0;
            foreach (var itemID in _buildingWeights.Keys)
            {
                wei += _buildingWeights[itemID];
                if (val < wei)
                {
                    target = itemID;
                    break;
                }
            }

            var cardData = GameData.Instance.ItemDataManager.GetCardData(target);
            var building = GameData.Instance.SpawnBuilding(cardData.PlaceablePrefab, cardData.ItemID);
            cell.CellHold.SetPlaceable(building);
        }

        private void OnEnable()
        {
            GameEvent.Instance.GameStartEnterEvent.EventRaised += InitMap;
            GameEvent.Instance.OnPawnDespawn.EventRaised += OnPlaceDespawn;
        }

        private void OnDisable()
        {
            GameEvent.Instance.GameStartEnterEvent.EventRaised -= InitMap;
            GameEvent.Instance.OnPawnDespawn.EventRaised -= OnPlaceDespawn;
        }

        IEnumerator PutItemDelay(HexCell cell, float delay, bool isCrop = false)
        {
            yield return new WaitForSeconds(delay);
            PutItem(cell, isCrop);
        }

        private void OnPlaceDespawn(CellHold cellHold)
        {
            if (_onInitMap) return;
            if (cellHold.CurrentPlaceable.ItemType == ItemType.Crop)
            {
                StartCoroutine(PutItemDelay(cellHold.Cell, Random.value, true));
            }
        }
    }
}