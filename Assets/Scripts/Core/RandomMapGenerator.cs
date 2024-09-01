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
        private Dictionary<int, float> _weights;

        private void Awake()
        {
            _weights = new Dictionary<int, float>();
        }

        private void Start()
        {
            InitWeights();
        }

        private void InitWeights()
        {
            // 归一化
            _weights.Clear();
            foreach (var mapItemWeight in ItemWeightsCrops)
            {
                _weights.Add(mapItemWeight.ItemID, mapItemWeight.Weight * CropWeight);
            }

            foreach (var mapItemWeight in ItemWeightsBuildings)
            {
                _weights.Add(mapItemWeight.ItemID, mapItemWeight.Weight * BuildingWeight);
            }

            float total = _weights.Values.Sum();
            foreach (var itemID in _weights.Keys.ToList())
            {
                _weights[itemID] = _weights[itemID] / total;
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
        }

        private void PutItem(HexCell cell)
        {
            if (cell.CellHold.IsHolding)
            {
                cell.CellHold.CurrentPlaceable.KillSelf();
            }

            var val = Random.value;
            float wei = 0;
            foreach (var itemID in _weights.Keys)
            {
                wei += _weights[itemID];
                if (!(val < wei)) continue;
                var cardData = GameData.Instance.ItemDataManager.GetCardData(itemID);
                switch (cardData.ItemType)
                {
                    case ItemType.Crop:
                        var crop = GameData.Instance.SpawnCrop(itemID);
                        cell.CellHold.SetPlaceable(crop);
                        break;
                    case ItemType.Building:
                        // var cardData = GameData.Instance.ItemDataManager.GetCardData(itemID);
                        var building = GameData.Instance.SpawnBuilding(cardData.PlaceablePrefab, cardData.ItemID);
                        cell.CellHold.SetPlaceable(building);
                        break;
                }

                return;
            }
        }

        private void OnEnable()
        {
            GameEvent.Instance.GameStartEnterEvent.EventRaised += InitMap;
        }

        private void OnDisable()
        {
            GameEvent.Instance.GameStartEnterEvent.EventRaised -= InitMap;
        }

        IEnumerator PutItemDelay(HexCell cell, float delay)
        {
            yield return new WaitForSeconds(delay);
            PutItem(cell);
        }
    }
}