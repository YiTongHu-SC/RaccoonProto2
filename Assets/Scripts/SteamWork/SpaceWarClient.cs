using System;
using UnityEngine;

namespace SteamWork
{
    // Enum for possible game states on the client
    public enum EClientGameState
    {
        EClientGameActive,
        UnlockBuilding,
    };

    [RequireComponent(typeof(SteamStatsAndAchievements))]
    public class SpaceWarClient : MonoBehaviour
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

        private void OnGUI()
        {
            _statsAndAchievements.Render();
            GUILayout.Space(10);

            if (GUILayout.Button("Set State to Active"))
            {
                _statsAndAchievements.OnGameStateChange(EClientGameState.EClientGameActive);
            }

            if (GUILayout.Button("UnlockBuilding"))
            {
                _statsAndAchievements.OnGameStateChange(EClientGameState.UnlockBuilding);
            }

            if (GUILayout.Button("AddCoins"))
            {
                _statsAndAchievements.UpdateCoins(1000);
            }
        }
    }
}