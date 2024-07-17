using System;
using System.Collections.Generic;
using UnityEngine;

namespace Raccoon
{
    [Serializable]
    public struct TaskDataStruct
    {
        public int FoodID;
        public int MaxCount;
    }

    [CreateAssetMenu(fileName = "TaskData", menuName = "Data/TaskData", order = 0)]
    public class TaskData : ScriptableObject
    {
        public List<TaskDataStruct> TaskDataStructs;
    }
}