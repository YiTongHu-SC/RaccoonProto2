using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Raccoon.Core
{
    [Serializable]
    public struct CompTaskDataStruct
    {
        public TaskType TaskType;
        public int UnLockCrop;
        public List<TaskDataStruct> TaskDataStructs;
    }

    [Serializable]
    public struct TaskDataStruct
    {
        public int CropID;
        public int MaxCount;
    }

    [Serializable]
    public struct RawTaskData
    {
        public int TaskID;
        public TaskType TaskType;
        public int UnLockID;
        public int Task0;
        public int TaskCount0;
        public int Task1;
        public int TaskCount1;
        public int Task2;
        public int TaskCount2;
    }

    public class TaskDataManager
    {
        public List<CompTaskDataStruct> AllTask { get; private set; } = new();
        private List<RawTaskData> _rawTaskDataList = new();

        public void Init()
        {
            // 加载任务数据
            var dataTable = Resources.Load<TextAsset>("Data/TaskData");
            _rawTaskDataList = CSVSerializer.Deserialize<RawTaskData>(dataTable.text).ToList();
            // 组装任务数据
            foreach (var rawTaskData in _rawTaskDataList)
            {
                AllTask.Add(new CompTaskDataStruct()
                {
                    TaskType = rawTaskData.TaskType,
                    UnLockCrop = rawTaskData.UnLockID,
                    TaskDataStructs = new List<TaskDataStruct>()
                });

                if (rawTaskData.Task0 != 0)
                {
                    AllTask[rawTaskData.TaskID].TaskDataStructs.Add(new TaskDataStruct()
                    {
                        CropID = rawTaskData.Task0,
                        MaxCount = rawTaskData.TaskCount0,
                    });
                }

                if (rawTaskData.Task1 != 0)
                {
                    AllTask[rawTaskData.TaskID].TaskDataStructs.Add(new TaskDataStruct()
                    {
                        CropID = rawTaskData.Task1,
                        MaxCount = rawTaskData.TaskCount1,
                    });
                }

                if (rawTaskData.Task2 != 0)
                {
                    AllTask[rawTaskData.TaskID].TaskDataStructs.Add(new TaskDataStruct()
                    {
                        CropID = rawTaskData.Task2,
                        MaxCount = rawTaskData.TaskCount2,
                    });
                }
            }
        }
    }
}