using System;
using System.Collections.Generic;
using System.Linq;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    [Serializable]
    public struct CardPackDataStruct
    {
        public int CardPackID;
        public List<int> UnLockCards;
    }

    [Serializable]
    public struct CompTaskDataStruct
    {
        public int UnLockCrop;
        public long TotalVal;
        public List<TaskDataStruct> TaskDataStructs;
    }

    [Serializable]
    public struct TaskDataStruct
    {
        public int CropID;
        public long MaxCount;
    }

    [Serializable]
    public struct RawTaskData
    {
        public int TaskID;
        public int UnLockID;
        public int Task0;
        public long TaskCount0;
        public int Task1;
        public long TaskCount1;
        public int Task2;
        public long TaskCount2;
        public long TotalVal;
    }

    [Serializable]
    public struct RawCardPackData
    {
        public int CardPackID;
        public int UnLockCard0;
        public int UnLockCard1;
        public int UnLockCard2;
    }

    public class TaskDataManager
    {
        public Dictionary<int, CompTaskDataStruct> AllTask { get; private set; } = new();
        public List<CardPackDataStruct> AllCardPackTask { get; private set; } = new();
        private List<RawTaskData> _rawTaskDataList = new();
        private List<RawCardPackData> _rawCardPackDataList = new();

        public void Init()
        {
            // 加载任务数据
            var dataTable = Resources.Load<TextAsset>("Data/GameSheets/TaskData");
            _rawTaskDataList = CSVSerializer.Deserialize<RawTaskData>(dataTable.text).ToList();
            // 组装任务数据
            foreach (var rawTaskData in _rawTaskDataList)
            {
                AllTask.Add(rawTaskData.UnLockID, new CompTaskDataStruct()
                {
                    UnLockCrop = rawTaskData.UnLockID,
                    TotalVal = rawTaskData.TotalVal,
                    TaskDataStructs = new List<TaskDataStruct>()
                });

                if (rawTaskData.Task0 != 0)
                {
                    AllTask[rawTaskData.UnLockID].TaskDataStructs.Add(new TaskDataStruct()
                    {
                        CropID = rawTaskData.Task0,
                        MaxCount = rawTaskData.TaskCount0,
                    });
                }

                if (rawTaskData.Task1 != 0)
                {
                    AllTask[rawTaskData.UnLockID].TaskDataStructs.Add(new TaskDataStruct()
                    {
                        CropID = rawTaskData.Task1,
                        MaxCount = rawTaskData.TaskCount1,
                    });
                }

                if (rawTaskData.Task2 != 0)
                {
                    AllTask[rawTaskData.UnLockID].TaskDataStructs.Add(new TaskDataStruct()
                    {
                        CropID = rawTaskData.Task2,
                        MaxCount = rawTaskData.TaskCount2,
                    });
                }
            }

            // 加载卡包数据
            var cardPackTable = Resources.Load<TextAsset>("Data/GameSheets/CardPackTaskData");
            _rawCardPackDataList = CSVSerializer.Deserialize<RawCardPackData>(cardPackTable.text).ToList();
            // 组装任务数据
            int count = 0;
            foreach (var rawCardPackData in _rawCardPackDataList)
            {
                AllCardPackTask.Add(new CardPackDataStruct()
                {
                    CardPackID = rawCardPackData.CardPackID,
                    UnLockCards = new List<int>()
                });

                if (rawCardPackData.UnLockCard0 != 0)
                {
                    AllCardPackTask[count].UnLockCards.Add(rawCardPackData.UnLockCard0);
                }

                if (rawCardPackData.UnLockCard1 != 0)
                {
                    AllCardPackTask[count].UnLockCards.Add(rawCardPackData.UnLockCard1);
                }

                if (rawCardPackData.UnLockCard2 != 0)
                {
                    AllCardPackTask[count].UnLockCards.Add(rawCardPackData.UnLockCard2);
                }

                count++;
            }

            GameData.Instance.ItemDataManager.ReSortBuildings();
        }
    }
}