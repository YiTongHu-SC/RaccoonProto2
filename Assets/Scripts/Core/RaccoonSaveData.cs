using System;
using System.Collections.Generic;
using Raccoon.Grid;
using UnityEngine;

namespace Raccoon.Core
{
    public class SavingFileData
    {
        public long FileID;
        public long SavingFileTimeStamp;
        public string FileName;
        public string CreateFileTime;
        public string SavingFileTime;
        public float PlayDuration;
        public string FilePath;
    }

    public class UnlockItemData
    {
        public List<int> UnlockItems = new();

        public void Clear()
        {
            UnlockItems.Clear();
        }
    }

    public class GameMapData
    {
        public List<HexCellData> HexCellDataList = new();
        public List<Vector2Int> MapCellBound = new();
        public int MapSize = 0;

        public void Clear()
        {
            HexCellDataList.Clear();
            MapCellBound.Clear();
        }
    }

    public class HexCellData
    {
        public int CellID;
        public HexCellState HexCellState;
        public bool IsHoldItem;
        public HoldItem HoldItem;
        public int LastCropIndex = 100000;
    }

    public class HoldItem
    {
        public int ItemID;
        public ItemType ItemType;
        public WorkState WorkState;
        public int Progress;
        public List<string> SavingData;
        public List<List<string>> PlaceableParameters;
    }

    public static class RaccoonSaveData
    {
        public const string DefaultSaveFileName = "SaveData";
        public const string PersistentSavingPath = "SavesDir/";
        public const string SavingDataPath = "../../SavesDir/";
        public const string SavingFileTail = ".sav";
        public const string FileID = "FileID";
        public const string FileValidation = "FileValidation";
        public const string FileName = "FileName";
        public const string CreateFileTime = "CreateFileTime";
        public const string SavingFileTime = "SavingFileTime";
        public const string SavingFileTimeStamp = "SavingFileTimeStamp";
        public const string PlayDuration = "PlayDuration";
        public const string UnlockItemData = "UnlockItemData";
        public const string Coins = "Coins";
        public const string GameMapData = "GameMapData";
        public const string TaskSavingData = "TaskSavingData";
        public const string CoinsTaskSavingData = "CoinsTaskSavingData";
        public const string LevelData = "LevelData";
        public const string IsAutoSaving = "IsAutoSaving";
        public const string LandNum = "LandNum";
        public const string GameVersion = "GameVersion";
        public const string WorldPropData = "WorldPropData";
        public const string FirstLoadGame = "FirstLoadGame";
        public const string FullScreen = "FullScreen";
        public const string ResolutionOption = "ResolutionOption";
        public const string ScreenWidth = "ScreenWidth";
        public const string ScreenHeight = "ScreenHeight";
        public const string IsBgSoundOn = "IsBgSoundOn";
        public const string IsSfxSoundOn = "IsSfxSoundOn";
        public const string IsEnvSoundOn = "IsEnvSoundOn";
        public const string BgVolume = "BgVolume";
        public const string SfxVolume = "SfxVolume";
        public const string EnvVolume = "EnvVolume";
        public const string IsAutoOpenConnect = "IsAutoOpenConnect";
        public const string IsAutoMute = "IsAutoMute";
        public const string IsZenMode = "IsZenMode";
        public const string GraphicsQuality = "Graphics Quality";

        public static long GetCurrentTimestamp()
        {
            return new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds();
        }

        public static string GetCurrentFileTime()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        }
    }
}