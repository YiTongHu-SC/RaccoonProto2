using System;
using System.Collections.Generic;
using UnityEngine;

namespace Raccoon
{
    [Serializable]
    public struct CompTaskDataStruct
    {
        public int UnLockCrop;
        public List<TaskDataStruct> TaskDataStructs;
    }

    [Serializable]
    public struct TaskDataStruct
    {
        public int CropID;
        public int MaxCount;
    }

    [CreateAssetMenu(fileName = "TaskData", menuName = "Data/TaskData", order = 0)]
    public class TaskData : ScriptableObject
    {
        public List<CompTaskDataStruct> AllTask;
    }
}