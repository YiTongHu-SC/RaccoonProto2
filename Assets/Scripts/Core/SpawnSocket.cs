using UnityEngine;

namespace Core
{
    public enum SpawnType
    {
        WorkAble,
        Enemy,
        Loot,
        Hero
    }

    public class SpawnSocket : MonoBehaviour
    {
        public SpawnType SpawnType = SpawnType.WorkAble;
    }
}