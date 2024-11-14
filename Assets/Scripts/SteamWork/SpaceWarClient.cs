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
        public long CoinsAdded = 200;
        private SteamStatsAndAchievements _statsAndAchievements;
        private long _coins;
        private long _coinsProduce;

        private void Awake()
        {
            _statsAndAchievements = GetComponent<SteamStatsAndAchievements>();
        }

        private void Start()
        {
            Debug.Log("Achievement EClientGameActive");
            _coins = 0;
            _coinsProduce = 0;
            _statsAndAchievements.OnGameStateChange(EClientGameState.EClientGameActive);
        }

        private void OnGUI()
        {
            GUILayout.Label("_currentCoins: " + _coins);
            GUILayout.Label("_currentCoinsProduce: " + _coinsProduce);
            _statsAndAchievements.Render();
            GUILayout.Space(10);

            if (GUILayout.Button("Set State to Active"))
            {
                _coins = 0;
                _coinsProduce = 0;
                _statsAndAchievements.OnGameStateChange(EClientGameState.EClientGameActive);
            }

            if (GUILayout.Button("UnlockBuilding"))
            {
                _statsAndAchievements.OnGameStateChange(EClientGameState.UnlockBuilding);
            }

            if (GUILayout.Button("AddCoins"))
            {
                _coins += CoinsAdded;
                _statsAndAchievements.UpdateCoins(_coins);
            }

            if (GUILayout.Button("AddProduceCoins"))
            {
                _coinsProduce += CoinsAdded;
                _statsAndAchievements.UpdateProduceCoins(_coinsProduce);
            }
        }
    }
}