using UnityEngine;

namespace SteamWork
{
    [RequireComponent(typeof(SteamStatsAndAchievements))]
    public class AchievementClient : MonoBehaviour
    {
        private SteamStatsAndAchievements _statsAndAchievements;

        private void Awake()
        {
            _statsAndAchievements = GetComponent<SteamStatsAndAchievements>();
        }
        
        private void Start()
        {
            _statsAndAchievements.OnGameStateChange(EClientGameState.EClientGameActive);
        }
    }
}