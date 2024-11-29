using System;
using System.Collections.Generic;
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
    public class TaskDataStruct
    {
        public int CropID;
        public long MaxCount;
    }

    [Serializable]
    public class RawTaskData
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
    public class TaskDataArray
    {
        public List<RawTaskData> TaskDatas;
    }

    [Serializable]
    public class TaskDataCardPack
    {
        public int CardPackID;
        public int UnLockCard0;
        public int UnLockCard1;
        public int UnLockCard2;
    }

    [Serializable]
    public class TaskDataCardPackArray
    {
        public List<TaskDataCardPack> TaskDataCardPacks;
    }

    public class TaskDataManager
    {
        public Dictionary<int, CompTaskDataStruct> AllTask { get; private set; } = new();
        public List<CardPackDataStruct> AllCardPackTask { get; private set; } = new();
        private TaskDataArray _taskDataArray = new();
        private TaskDataCardPackArray _taskDataCardPackArray = new();

        public void Init()
        {
            // 加载任务数据
            var taskDataTextAsset = Resources.Load<TextAsset>("Data/GameSheets/TaskDatas");
            _taskDataArray = JsonUtility.FromJson<TaskDataArray>(taskDataTextAsset.text);
            // 组装任务数据
            foreach (var rawTaskData in _taskDataArray.TaskDatas)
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
            var taskDataCardPacksTextArray = Resources.Load<TextAsset>("Data/GameSheets/TaskDataCardPacks");
            _taskDataCardPackArray = JsonUtility.FromJson<TaskDataCardPackArray>(taskDataCardPacksTextArray.text);
            // 组装任务数据
            int count = 0;
            foreach (var taskDataCardPack in _taskDataCardPackArray.TaskDataCardPacks)
            {
                AllCardPackTask.Add(new CardPackDataStruct()
                {
                    CardPackID = taskDataCardPack.CardPackID,
                    UnLockCards = new List<int>()
                });

                if (taskDataCardPack.UnLockCard0 != 0)
                {
                    AllCardPackTask[count].UnLockCards.Add(taskDataCardPack.UnLockCard0);
                }

                if (taskDataCardPack.UnLockCard1 != 0)
                {
                    AllCardPackTask[count].UnLockCards.Add(taskDataCardPack.UnLockCard1);
                }

                if (taskDataCardPack.UnLockCard2 != 0)
                {
                    AllCardPackTask[count].UnLockCards.Add(taskDataCardPack.UnLockCard2);
                }

                count++;
            }

            GameData.Instance.ItemDataManager.ReSortBuildings();
        }
    }
}