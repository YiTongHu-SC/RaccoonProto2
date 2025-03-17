using UnityEngine;

namespace SteamWork
{
    [RequireComponent(typeof(SteamStatsAndAchievements))]
    public class AchievementClient : MonoBehaviour
    {
#if UNITY_STANDALONE
        private SteamStatsAndAchievements _statsAndAchievements;

        private void Awake()
        {
            _statsAndAchievements = GetComponent<SteamStatsAndAchievements>();
        }
        
        private void Start()
        {
            _statsAndAchievements.OnGameStateChange(EClientGameState.EClientGameActive);
        }
#endif
    }
}