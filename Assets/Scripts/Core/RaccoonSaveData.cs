using System.Collections.Generic;
using Raccoon.Grid;

namespace Raccoon.Core
{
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

        public void Clear()
        {
            HexCellDataList.Clear();
        }
    }

    public class HexCellData
    {
        public int CellID;
        public HexCellState HexCellState;
        public bool IsHoldItem;
        public HoldItem HoldItem;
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
        public const string HasSaveData = "HasSaveData";
        public const string UnlockItemData = "UnlockItemData";
        public const string Coins = "Coins";
        public const string GameMapData = "GameMapData";
        public const string TaskSavingData = "TaskSavingData";
        public const string CoinsTaskSavingData = "CoinsTaskSavingData";
        public const string LevelData = "LevelData";
        public const string IsAutoSaving = "IsAutoSaving";
        public const string LandNum = "LandNum";
    }
}