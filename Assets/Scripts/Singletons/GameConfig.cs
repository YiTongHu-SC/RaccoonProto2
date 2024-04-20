using Matrix;
using UnityEngine;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Singleton/GameConfig", order = 0)]
    public class GameConfig : SingletonScriptableObject<GameConfig>
    {
        public int TotalTimeLen = 1000;
        public float DayDuration = 8.0f;

        public override void Init()
        {
        }
    }
}