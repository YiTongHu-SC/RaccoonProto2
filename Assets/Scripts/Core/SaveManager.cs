using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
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
        public bool IsAutoMute { get; private set; }
        private UnlockItemData _unlockItemData;
        private GameMapData _gameMapData;
        private TaskSavingData _taskSavingData;
        private CoinsTaskData _coinsTaskData;
        private LevelData _levelData;
        private long _coins;
        private int _landNum;
        private ES3Settings _es3Settings;
        public ES3Settings DefaultSettings;
        private string[] _savingFiles;
        private WorldPropData _worldPropData;
        public Dictionary<long, SavingFileData> SavingFileDataDict { get; private set; }
        public bool HasSavingData { get; set; }
        public bool IsZenMode { get; set; }

        private string _dataPath;

        private enum SaveMode
        {
            PersistentDataPath,
            DirectorDataPath
        }

        private void Awake()
        {
            GameData.Instance.RegisterSaveManager(this);
            _unlockItemData = new UnlockItemData();
            _gameMapData = new GameMapData();
            _es3Settings = new ES3Settings();
            DefaultSettings = new ES3Settings();
            SavingFileDataDict = new Dictionary<long, SavingFileData>();
        }

        private void Start()
        {
            // 强制应用程序使用不随地区变化的文化信息，从而统一小数点的表示
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        }

        public void Init()
        {
            SaveMode mode = SaveMode.PersistentDataPath;
#if UNITY_EDITOR || UNITY_ANDROID || PLATFORM_ANDROID
            mode = SaveMode.PersistentDataPath;
#else
            mode = SaveMode.DirectorDataPath;
#endif
            HasSavingData = false;
            _es3Settings.location = ES3.Location.File;
            DefaultSettings.location = ES3.Location.File;
            switch (mode)
            {
                case SaveMode.PersistentDataPath:
                    DefaultSettings.directory = ES3.Directory.PersistentDataPath;
                    _es3Settings.directory = ES3.Directory.PersistentDataPath;
                    _dataPath = RaccoonSaveData.PersistentSavingPath;
                    break;
                case SaveMode.DirectorDataPath:
                    DefaultSettings.directory = ES3.Directory.DataPath;
                    _es3Settings.directory = ES3.Directory.DataPath;
                    _dataPath = RaccoonSaveData.SavingDataPath;
                    break;
            }

            DefaultSettings.path = $"{_dataPath}{RaccoonSaveData.DefaultSaveFileName}{RaccoonSaveData.SavingFileTail}";
            IsAutoSaving = Load<bool>(RaccoonSaveData.IsAutoSaving, false);
            IsAutoMute = Load<bool>(RaccoonSaveData.IsAutoMute, false);
            IsZenMode = Load<bool>(RaccoonSaveData.IsZenMode, false);
            Save(RaccoonSaveData.FileValidation, GameConfig.Instance.SaveFileVersion);
        }

        public void EnterMain()
        {
            IsLoadGameSucceed = false;
            IsSaveGameSucceed = false;
            LoadSavingFiles();
        }

        public void EnterPlay()
        {
            IsSaveGameSucceed = false;
        }

        public void SaveGame()
        {
            StartCoroutine(SaveGameCoroutine());
        }

        // 自动保存或者主动退出时才保存文件，否则忽略存档
        public void StartNewSave()
        {
            IsLoadGameSucceed = false;
            IsSaveGameSucceed = false;
        }

        private void SaveFileHead()
        {
            var fileId = RaccoonSaveData.GetCurrentTimestamp();
            _es3Settings.path =
                $"{_dataPath}{fileId}{RaccoonSaveData.SavingFileTail}";
            // ES3.Save(RaccoonSaveData.HasSaveData, false, _es3Settings);
            ES3.Save(RaccoonSaveData.GameVersion, Application.version, _es3Settings);
            ES3.Save(RaccoonSaveData.FileID, fileId, _es3Settings);
            ES3.Save(RaccoonSaveData.FileValidation, GameConfig.Instance.SaveFileVersion, _es3Settings);
            ES3.Save(RaccoonSaveData.FileName, $"Save{fileId}", _es3Settings);
            ES3.Save(RaccoonSaveData.CreateFileTime, RaccoonSaveData.GetCurrentFileTime(), _es3Settings);
            ES3.Save(RaccoonSaveData.SavingFileTimeStamp, fileId, _es3Settings);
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
            if (GameData.Instance.GameManager.IsStartNewGame)
            {
                SaveFileHead();
            }

            yield return null;
            ES3.Save(RaccoonSaveData.SavingFileTime, RaccoonSaveData.GetCurrentFileTime(), _es3Settings);
            yield return null;
            ES3.Save(RaccoonSaveData.SavingFileTime, RaccoonSaveData.GetCurrentFileTime(), _es3Settings);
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

            ES3.Save(RaccoonSaveData.UnlockItemData, _unlockItemData, _es3Settings);
            yield return null;
            // save coins
            ES3.Save(RaccoonSaveData.Coins, GameData.Instance.Coins, _es3Settings);
            ES3.Save(RaccoonSaveData.PlayDuration, GameData.Instance.GameManager.PlayDuration, _es3Settings);
            ES3.Save(RaccoonSaveData.SavingFileTimeStamp, RaccoonSaveData.GetCurrentTimestamp(), _es3Settings);
            yield return null;
            // save map data
            _gameMapData.Clear();
            _gameMapData.MapSize = GameData.Instance.GameGrid.MapSize;
            _gameMapData.MapCellBound.Add(GameData.Instance.GameGrid.MapCellBound[0]);
            _gameMapData.MapCellBound.Add(GameData.Instance.GameGrid.MapCellBound[1]);
            int cellIndex = 0;
            foreach (var hexCell in GameData.Instance.Cells)
            {
                var hexCellData = new HexCellData()
                {
                    CellID = cellIndex,
                    HexCellState = hexCell.HexCellArea.HexCellState,
                    IsHoldItem = hexCell.CellHold.IsHolding,
                    LastCropIndex = hexCell.CellHold.LastCropIndex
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

            ES3.Save(RaccoonSaveData.GameMapData, _gameMapData, _es3Settings);
            yield return null;
            // save tasks
            _taskSavingData = GameData.Instance.TaskManager.GetTaskSavingData();
            ES3.Save(RaccoonSaveData.TaskSavingData, _taskSavingData, _es3Settings);
            yield return null;
            // save coins task
            _coinsTaskData = GameData.Instance.CoinsTask.GetCoinsTaskData();
            ES3.Save(RaccoonSaveData.CoinsTaskSavingData, _coinsTaskData, _es3Settings);
            yield return null;
            // save Leve Data
            _levelData = GameData.Instance.LevelDirector.GetLevelData();
            ES3.Save(RaccoonSaveData.LevelData, _levelData, _es3Settings);
            _landNum = GameData.Instance.GameCardRecord.GetSavingData();
            ES3.Save(RaccoonSaveData.LandNum, _landNum, _es3Settings);
            yield return null;
            _worldPropData = GameData.Instance.WorldPropManager.GetSavingData();
            ES3.Save(RaccoonSaveData.WorldPropData, _worldPropData, _es3Settings);
#if UNITY_EDITOR
            Debug.Log("SaveManager: Save Game Data Succeed.");
#endif
            IsSaveGameSucceed = true;
        }

        public void LoadGame()
        {
            StartCoroutine(LoadGameCoroutine());
        }

        public void SetSavingID(long savingId)
        {
            _es3Settings.path = SavingFileDataDict[savingId].FilePath;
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
            _unlockItemData =
                ES3.Load<UnlockItemData>(RaccoonSaveData.UnlockItemData, new UnlockItemData(), _es3Settings);
            yield return null;
            // Load Coins
            try
            {
                _coins = ES3.Load<long>(RaccoonSaveData.Coins, 0, _es3Settings);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                _coins = 0;
                // throw;
            }

            GameData.Instance.GameManager.PlayDuration = ES3.Load<float>(RaccoonSaveData.PlayDuration, 0, _es3Settings);
            yield return null;
            _gameMapData = ES3.Load<GameMapData>(RaccoonSaveData.GameMapData, _es3Settings);
            yield return null;
            _taskSavingData = ES3.Load<TaskSavingData>(RaccoonSaveData.TaskSavingData, _es3Settings);
            yield return null;
            _coinsTaskData = ES3.Load<CoinsTaskData>(RaccoonSaveData.CoinsTaskSavingData, _es3Settings);
            yield return null;
            _levelData = ES3.Load<LevelData>(RaccoonSaveData.LevelData, _es3Settings);
            _landNum = ES3.Load<int>(RaccoonSaveData.LandNum, 0, _es3Settings);
            yield return null;
            _worldPropData = ES3.Load<WorldPropData>(RaccoonSaveData.WorldPropData, new WorldPropData(), _es3Settings);
            yield return null;

#if UNITY_EDITOR
            Debug.Log("SaveManager: Load Game Data Succeed.");
#endif
            InitPlayScene();
        }

        private void InitPlayScene()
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
            while (!GameData.Instance.GameGrid)
            {
                yield return null;
            }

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
            GameData.Instance.GameGrid.LoadFromSavingData(_gameMapData);
            while (!GameData.Instance.IsGridInitComplete)
            {
                yield return null;
            }

            foreach (var hexCellData in _gameMapData.HexCellDataList)
            {
                var i = hexCellData.CellID;
                GameData.Instance.Cells[i].HexCellArea.SetHexState(_gameMapData.HexCellDataList[i].HexCellState);
                GameData.Instance.Cells[i].CellHold.LastCropIndex = _gameMapData.HexCellDataList[i].LastCropIndex;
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
                                if (index >= hexCellData.HoldItem.PlaceableParameters.Count) break;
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
            GameData.Instance.WorldPropManager.LoadSavingData(_worldPropData);
            yield return null;
            // load game init
            IsLoadGameSucceed = true;
            GameEvent.Instance.OnGameInit.RaiseEvent();
            GameEvent.Instance.CellUpdateEvent.RaiseEvent();
        }

        public void SetAutoSaving(bool toggleAutoSaving)
        {
            IsAutoSaving = toggleAutoSaving;
            Save(RaccoonSaveData.IsAutoSaving, IsAutoSaving);
        }

        public void SetAutoMute(bool toggleAutoMute)
        {
            IsAutoMute = toggleAutoMute;
            Save(RaccoonSaveData.IsAutoMute, IsAutoMute);
        }

        public void SetZenMode(bool toggleZenMode)
        {
            IsZenMode = toggleZenMode;
            Save(RaccoonSaveData.IsZenMode, IsZenMode);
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

        private void LoadSavingFiles()
        {
            SavingFileDataDict.Clear();
            try
            {
                _savingFiles = ES3.GetFiles(_dataPath, _es3Settings);
                foreach (var fileName in _savingFiles)
                {
                    _es3Settings.path = $"{_dataPath}{fileName}";
                    long fileId = ES3.Load<long>(RaccoonSaveData.FileID, -1, _es3Settings);
                    long validation = ES3.Load<long>(RaccoonSaveData.FileValidation, -1, _es3Settings);
                    if (validation == -1)
                    {
                        // remove invalidate file
                        ES3.DeleteFile(_es3Settings.path, _es3Settings);
                        continue;
                    }
                    else if (validation < GameConfig.Instance.ValidateSaveFileVersion)
                    {
                        // ignore out date file version
                        continue;
                    }

                    SavingFileDataDict.Add(fileId, new SavingFileData()
                    {
                        FileID = fileId,
                        FileName = ES3.Load<string>(RaccoonSaveData.FileName, _es3Settings),
                        SavingFileTimeStamp = ES3.Load<long>(RaccoonSaveData.SavingFileTimeStamp, _es3Settings),
                        CreateFileTime = ES3.Load<string>(RaccoonSaveData.CreateFileTime, _es3Settings),
                        SavingFileTime = ES3.Load<string>(RaccoonSaveData.SavingFileTime, _es3Settings),
                        PlayDuration = ES3.Load<float>(RaccoonSaveData.PlayDuration, 0f, _es3Settings),
                        FilePath = _es3Settings.path
                    });
                }
            }
            catch (Exception e)
            {
                // ignored
            }

            HasSavingData = SavingFileDataDict.Count > 0;
        }

        public void RemoveFile(long savingID)
        {
            if (SavingFileDataDict.ContainsKey(savingID))
            {
                SetSavingID(savingID);
                ES3.DeleteFile(_es3Settings);
                SavingFileDataDict.Remove(savingID);
            }

            HasSavingData = SavingFileDataDict.Count > 0;
        }

        public void Save<T>(string key, T value)
        {
            ES3.Save(key, value, DefaultSettings);
        }

        public T Load<T>(string key, T defaultValue)
        {
            return ES3.Load<T>(key, defaultValue, DefaultSettings);
        }

        public T Load<T>(string key)
        {
            return ES3.Load<T>(key, DefaultSettings);
        }
    }
}