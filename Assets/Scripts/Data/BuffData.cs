using Buff;
using UnityEngine;

namespace Data
{
    [CreateAssetMenu(fileName = "BuffData", menuName = "Data/BuffData", order = 0)]
    public class BuffData : ScriptableObject
    {
        public string BuffName = "buffname";
        public BuffCountType BuffCountType = BuffCountType.Infinite;
        public int MaxCount = 999;
        public BuffSprintType BuffSprintType = BuffSprintType.Infinite;
        public float MaxLife = 999999;
        public float CoolDown = 0;

        public string BuffTypeName => "Buff." + BuffName;
    }
}