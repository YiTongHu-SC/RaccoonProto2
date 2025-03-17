#if !(UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX || UNITY_STANDALONE_OSX || STEAMWORKS_WIN || STEAMWORKS_LIN_OSX)
#define DISABLESTEAMWORKS
# endif

#if !DISABLESTEAMWORKS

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

#endif