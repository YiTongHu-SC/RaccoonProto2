using System;
using System.Collections;
using System.Collections.Generic;
using Matrix.Events;
using Raccoon.Singletons;
using UI;
using UnityEngine;

namespace Raccoon.Core
{
    public class SaveManager : MonoBehaviour
    {
        public bool IsLoadGameSucceed { get; private set; }
        public bool IsSaveGameSucceed { get; private set; }
        public bool IsAutoSaving { get; private set; }
        private UnlockItemData _unlockItemData;
        private GameMapData _gameMapData;
        private TaskSavingData _taskSavingData;
        private CoinsTaskData _coinsTaskData;
        private LevelData _levelData;
        private ulong _coins;
        private int _landNum;

        private void Awake()
        {
            GameData.Instance.RegisterSaveManager(this);
            _unlockItemData = new UnlockItemData();
            _gameMapData = new GameMapData();
        }

        public void Init()
        {
            var autoSave = PlayerPrefs.GetInt(RaccoonSaveData.IsAutoSaving, 0);
            switch (autoSave)
            {
                case 0:
                    IsAutoSaving = false;
                    break;
                case 1:
                    IsAutoSaving = true;
                    break;
            }
        }

        public void EnterMain()
        {
            IsLoadGameSucceed = false;
            IsSaveGameSucceed = false;
        }

        public void EnterPlay()
        {
            IsSaveGameSucceed = false;
        }

        public void SaveGame()
        {
            StartCoroutine(SaveGameCoroutine());
        }

        public void ClearGameSavingData()
        {
            ES3.DeleteFile();
            ES3.Save(RaccoonSaveData.HasSaveData, false);
            IsLoadGameSucceed = false;
            IsSaveGameSucceed = false;
        }

        /// <summary>
        /// 存档
        /// </summary>
        /// <returns></returns>
        IEnumerator SaveGameCoroutine()
        {
            IsSaveGameSucceed = false;
            GameEvent.Instance.OnGameSaving.RaiseEvent();
#if UNITY_EDITOR
            Debug.Log("SaveManager: Save Game Start");
#endif
            ES3.Save(RaccoonSaveData.HasSaveData, true);
            yield return null;
            // save unlock items
            _unlockItemData.Clear();
            foreach (var itemStatusData in GameData.Instance.GameProcessManager.ItemStatusData.Values)
            {
                if (itemStatusData.UnlockStatus == ItemUnlockStatus.Unlocked)
                {
                    _unlockItemData.UnlockItems.Add(itemStatusData.ItemID);
                }
            }

            ES3.Save(RaccoonSaveData.UnlockItemData, _unlockItemData);
            yield return null;
            // save coins
            ES3.Save(RaccoonSaveData.Coins, GameData.Instance.Coins);
            yield return null;
            // save map data
            _gameMapData.Clear();
            int cellIndex = 0;
            foreach (var hexCell in GameData.Instance.Cells)
            {
                var hexCellData = new HexCellData()
                {
                    CellID = cellIndex,
                    HexCellState = hexCell.HexCellArea.HexCellState,
                    IsHoldItem = hexCell.CellHold.IsHolding
                };
                if (hexCellData.IsHoldItem)
                {
                    hexCellData.HoldItem = new HoldItem()
                    {
                        ItemID = hexCell.CellHold.CurrentPlaceable.ItemID,
                        ItemType = hexCell.CellHold.CurrentPlaceable.ItemType,
                        WorkState = hexCell.CellHold.CurrentPlaceable.WorkState,
                        Progress = hexCell.CellHold.CurrentPlaceable.CurrentProgress
                    };
                    hexCell.CellHold.CurrentPlaceable.GetSavingData(out var output);
                    hexCellData.HoldItem.SavingData = output;
                    hexCellData.HoldItem.PlaceableParameters = new List<List<string>>();
                    foreach (var placeAble in hexCell.CellHold.CurrentPlaceable.GetComponents<PlaceAbleComponent>())
                    {
                        placeAble.GetPlaceableParameters(out var outputPars);
                        hexCellData.HoldItem.PlaceableParameters.Add(outputPars);
                    }
                }

                _gameMapData.HexCellDataList.Add(hexCellData);
                cellIndex++;
            }

            ES3.Save(RaccoonSaveData.GameMapData, _gameMapData);
            yield return null;
            // save tasks
            _taskSavingData = GameData.Instance.TaskManager.GetTaskSavingData();
            ES3.Save(RaccoonSaveData.TaskSavingData, _taskSavingData);
            yield return null;
            // save coins task
            _coinsTaskData = GameData.Instance.CoinsTask.GetCoinsTaskData();
            ES3.Save(RaccoonSaveData.CoinsTaskSavingData, _coinsTaskData);
            yield return null;
            // save Leve Data
            _levelData = GameData.Instance.LevelDirector.GetLevelData();
            ES3.Save(RaccoonSaveData.LevelData, _levelData);
            _landNum = GameData.Instance.GameCardRecord.GetSavingData();
            ES3.Save(RaccoonSaveData.LandNum, _landNum);
            yield return null;
#if UNITY_EDITOR
            Debug.Log("SaveManager: Save Game Data Succeed.");
#endif
            IsSaveGameSucceed = true;
        }

        public void LoadGame()
        {
            StartCoroutine(LoadGameCoroutine());
        }

        /// <summary>
        /// 加载存档数据
        /// </summary>
        /// <returns></returns>
        IEnumerator LoadGameCoroutine()
        {
#if UNITY_EDITOR
            Debug.Log("SaveManager: Load Game Data Start.");
#endif
            // Load unlock items
            _unlockItemData = ES3.Load<UnlockItemData>(RaccoonSaveData.UnlockItemData);
            yield return null;
            // Load Coins
            try
            {
                _coins = ES3.Load<ulong>(RaccoonSaveData.Coins, 0);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                _coins = Convert.ToUInt64(ES3.Load<int>(RaccoonSaveData.Coins, 0));
                // throw;
            }

            yield return null;
            _gameMapData = ES3.Load<GameMapData>(RaccoonSaveData.GameMapData);
            yield return null;
            _taskSavingData = ES3.Load<TaskSavingData>(RaccoonSaveData.TaskSavingData);
            yield return null;
            _coinsTaskData = ES3.Load<CoinsTaskData>(RaccoonSaveData.CoinsTaskSavingData);
            yield return null;
            _levelData = ES3.Load<LevelData>(RaccoonSaveData.LevelData);
            _landNum = ES3.Load<int>(RaccoonSaveData.LandNum, 0);
            yield return null;
#if UNITY_EDITOR
            Debug.Log("SaveManager: Load Game Data Succeed.");
#endif
            IsLoadGameSucceed = true;
        }

        public void InitPlayScene()
        {
            StartCoroutine(InitPlaySceneCoroutine());
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        IEnumerator InitPlaySceneCoroutine()
        {
#if UNITY_EDITOR
            Debug.Log("InitPlayScene");
#endif
            // Unlock items
            foreach (var itemId in _unlockItemData.UnlockItems)
            {
                GameData.Instance.GameProcessManager.UnlockItem(itemId);
            }

            yield return null;
            // Set Coins
            GameData.Instance.SetCoins(_coins);
            yield return null;
            // inti game map
            foreach (var hexCellData in _gameMapData.HexCellDataList)
            {
                var i = hexCellData.CellID;
                GameData.Instance.Cells[i].HexCellArea.SetHexState(_gameMapData.HexCellDataList[i].HexCellState);
                // set hold item
                if (hexCellData.IsHoldItem)
                {
                    switch (hexCellData.HoldItem.ItemType)
                    {
                        case ItemType.Crop:
                            var crop = GameData.Instance.SpawnCrop(hexCellData.HoldItem.ItemID);
                            GameData.Instance.Cells[i].CellHold.SetPlaceable(crop);
                            crop.CopyFromSavingData(hexCellData.HoldItem.SavingData,
                                hexCellData.HoldItem.WorkState,
                                hexCellData.HoldItem.Progress);
                            break;
                        case ItemType.Building:
                            var cardData = GameData.Instance.ItemDataManager.GetCardData(hexCellData.HoldItem.ItemID);
                            var building = GameData.Instance.SpawnBuilding(cardData.PlaceablePrefab, cardData.ItemID);
                            GameData.Instance.Cells[i].CellHold.SetPlaceable(building);
                            building.CopyFromSavingData(hexCellData.HoldItem.SavingData,
                                hexCellData.HoldItem.WorkState,
                                hexCellData.HoldItem.Progress);
                            int index = 0;
                            foreach (var placeAble in building.GetComponents<PlaceAbleComponent>())
                            {
                                placeAble.LoadPlaceableParameters(hexCellData.HoldItem.PlaceableParameters[index]);
                                index++;
                            }

                            break;
                    }
                }
            }

            yield return null;
            // set task
            GameData.Instance.TaskManager.LoadTaskSavingData(_taskSavingData);
            GameData.Instance.CoinsTask.LoadCoinsTaskData(_coinsTaskData);
            yield return null;
            GameData.Instance.LevelDirector.LoadLevelData(_levelData);
            GameData.Instance.GameCardRecord.LoadSavingData(_landNum);
            yield return null;
            // load game init
            GameEvent.Instance.OnGameInit.RaiseEvent();
            GameEvent.Instance.CellUpdateEvent.RaiseEvent();
        }

        public void SetAutoSaving(bool toggleAutoSaving)
        {
            IsAutoSaving = toggleAutoSaving;
            PlayerPrefs.SetInt(RaccoonSaveData.IsAutoSaving, toggleAutoSaving ? 1 : 0);
        }

        private void OnEnable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised += OnDayStart;
        }

        private void OnDayStart()
        {
            if (IsAutoSaving && GameData.Instance.LevelDirector.Date > 1)
            {
                SaveGame();
            }
        }

        private void OnDisable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised -= OnDayStart;
        }
    }
}