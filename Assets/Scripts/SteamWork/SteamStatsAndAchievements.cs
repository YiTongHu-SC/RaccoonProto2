using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using Steamworks;
using UnityEngine;

// This is a port of StatsAndAchievements.cpp from SpaceWar, the official Steamworks Example.
namespace SteamWork
{
    public class SteamStatsAndAchievements : MonoBehaviour
    {
        private enum Achievement : int
        {
            UNLOCK_LAND,
            UNLOCK_ALL,
            TOTAL_COINS_0,
            TOTAL_COINS_1,
            TOTAL_COINS_2,
            TOTAL_COINS_3,
            GET_COINS_SINGLE_0,
            GET_COINS_SINGLE_1,
            GET_COINS_SINGLE_2,
            TOUCH_ANIMALS,
            COLLECT_ANIMALS,
            DRIVE_AWAY_BIRDS
        };

        public bool HasDebugGUI;

        protected Callback<UserStatsReceived_t> UserStatsReceived;
        protected Callback<UserStatsStored_t> UserStatsStored;
        protected Callback<UserAchievementStored_t> UserAchievementStored;

        private List<AchievementObject> _achievements;

        // Our GameID
        private CGameID _gameID;

        // Did we get the stats from Steam?
        private bool _isRequestedStats;

        private bool _isStatsValid;

        // Should we store stats this frame?
        private bool _isStoreStats;

        // Current Stat details

        // Persisted Stat details
        private int _unLockBuildings;
        private int _mostUnLockItems;
        private ulong _mostCoins;
        private ulong _mostCoinsProduce;
        private int _totalTouchAnimals;
        private int _mostCollectAnimals;
        private int _totalAttackBirds;

        private void Awake()
        {
            _achievements = new List<AchievementObject>();
            foreach (var achievementName in Enum.GetNames(typeof(Achievement)))
            {
                var achievement = Enum.Parse<Achievement>(achievementName);
                _achievements.Add(new AchievementObject(achievement, achievementName, achievementName + "_DESC"));
            }
        }

        void OnEnable()
        {
            if (!SteamManager.Initialized)
                return;

            // Cache the GameID for use in the Callbacks
            _gameID = new CGameID(SteamUtils.GetAppID());

            UserStatsReceived = Callback<UserStatsReceived_t>.Create(OnUserStatsReceived);
            UserStatsStored = Callback<UserStatsStored_t>.Create(OnUserStatsStored);
            UserAchievementStored = Callback<UserAchievementStored_t>.Create(OnAchievementStored);

            // These need to be reset to get the stats upon an Assembly reload in the Editor.
            _isRequestedStats = false;
            _isStatsValid = false;
        }

        private void Update()
        {
            if (!SteamManager.Initialized)
                return;

            if (!_isRequestedStats)
            {
                // Is Steam Loaded? if no, can't get stats, done
                if (!SteamManager.Initialized)
                {
                    _isRequestedStats = true;
                    return;
                }

                // If yes, request our stats
                bool bSuccess = SteamUserStats.RequestCurrentStats();

                // This function should only return false if we weren't logged in, and we already checked that.
                // But handle it being false again anyway, just ask again later.
                _isRequestedStats = bSuccess;
            }

            if (!_isStatsValid)
                return;

            // Get info from sources

            // Evaluate achievements
            foreach (AchievementObject achievement in _achievements)
            {
                if (achievement.IsAchieved)
                    continue;

                switch (achievement.AchievementID)
                {
                    case Achievement.UNLOCK_LAND:
                        if (_unLockBuildings >= GameConfig.Instance.AchUnLockIndex)
                        {
                            UnlockAchievement(achievement);
                        }

                        break;
                    case Achievement.UNLOCK_ALL:
                        if (_mostUnLockItems == GameData.Instance.TotalItems)
                        {
                            UnlockAchievement(achievement);
                        }

                        break;
                    case Achievement.TOTAL_COINS_0:
                        if (_mostCoins >= GameConfig.Instance.AchCoins0)
                        {
                            UnlockAchievement(achievement);
                        }

                        break;
                    case Achievement.TOTAL_COINS_1:
                        if (_mostCoins >= GameConfig.Instance.AchCoins1)
                        {
                            UnlockAchievement(achievement);
                        }

                        break;
                    case Achievement.TOTAL_COINS_2:
                        if (_mostCoins >= GameConfig.Instance.AchCoins2)
                        {
                            UnlockAchievement(achievement);
                        }

                        break;
                    case Achievement.TOTAL_COINS_3:
                        if (_mostCoins >= GameConfig.Instance.AchCoins3)
                        {
                            UnlockAchievement(achievement);
                        }

                        break;
                    case Achievement.GET_COINS_SINGLE_0:
                        if (_mostCoinsProduce >= GameConfig.Instance.AchCoinsProduce0)
                        {
                            UnlockAchievement(achievement);
                        }

                        break;
                    case Achievement.GET_COINS_SINGLE_1:
                        if (_mostCoinsProduce >= GameConfig.Instance.AchCoinsProduce1)
                        {
                            UnlockAchievement(achievement);
                        }

                        break;
                    case Achievement.GET_COINS_SINGLE_2:
                        if (_mostCoinsProduce >= GameConfig.Instance.AchCoinsProduce2)
                        {
                            UnlockAchievement(achievement);
                        }

                        break;
                    case Achievement.TOUCH_ANIMALS:
                        if (_totalTouchAnimals >= GameConfig.Instance.AchTouchAnimals)
                        {
                            UnlockAchievement(achievement);
                        }

                        break;
                    case Achievement.COLLECT_ANIMALS:
                        if (_mostCollectAnimals >= GameConfig.Instance.AchCollectAnimals)
                        {
                            UnlockAchievement(achievement);
                        }

                        break;
                    case Achievement.DRIVE_AWAY_BIRDS:
                        if (_totalAttackBirds >= GameConfig.Instance.AchAttackBirds)
                        {
                            UnlockAchievement(achievement);
                        }

                        break;
                }
            }

            // Store stats in the Steam database if necessary
            if (_isStoreStats)
            {
                // set stats
                SteamUserStats.SetStat("NumGames", _unLockBuildings);
                SteamUserStats.SetStat("UnlockItems", _mostUnLockItems);
                SteamUserStats.SetStat("MaxCoins", _mostCoins);
                SteamUserStats.SetStat("SingleCoins", _mostCoinsProduce);
                SteamUserStats.SetStat("TouchAnimalCount", _totalTouchAnimals);
                SteamUserStats.SetStat("CollectAnimals", _mostCollectAnimals);
                SteamUserStats.SetStat("AttackBirds", _totalAttackBirds);
                // Update average feet / second stat
                // SteamUserStats.UpdateAvgRateStat("AverageSpeed", m_flGameFeetTraveled, m_flGameDurationSeconds);
                // The averaged result is calculated for us
                // SteamUserStats.GetStat("AverageSpeed", out m_flAverageSpeed);

                bool bSuccess = SteamUserStats.StoreStats();
                // If this failed, we never sent anything to the server, try
                // again later.
                _isStoreStats = !bSuccess;
            }
        }

        //-----------------------------------------------------------------------------
        // Purpose: Accumulate distance traveled
        //-----------------------------------------------------------------------------
        public void AddDistanceTraveled(float flDistance)
        {
            // m_flGameFeetTraveled += flDistance;
        }

        public void AddCoins(ulong coins)
        {
            // _coins += coins;
        }

        //-----------------------------------------------------------------------------
        // Purpose: Game state has changed
        //-----------------------------------------------------------------------------
        public void OnGameStateChange(EClientGameState clientGameState)
        {
            if (!_isStatsValid)
                return;

            if (clientGameState == EClientGameState.EClientGameActive)
            {
                // Reset per-game stats
                // m_flGameFeetTraveled = 0;
                // m_ulTickCountGameStart = Time.time;
            }
            else
            {
                switch (clientGameState)
                {
                    case EClientGameState.UnlockBuilding:
                        // _unLockBuildings += 1;
                        break;
                    // case EClientGameState.UnlockItem:
                        break;
                }
            }
        }

        //-----------------------------------------------------------------------------
        // Purpose: Unlock this achievement
        //-----------------------------------------------------------------------------
        private void UnlockAchievement(AchievementObject achievement)
        {
            achievement.IsAchieved = true;

            // the icon may change once it's unlocked
            //achievement.m_iIconImage = 0;

            // mark it down
            SteamUserStats.SetAchievement(achievement.AchievementID.ToString());

            // Store stats end of frame
            _isStoreStats = true;
        }

        //-----------------------------------------------------------------------------
        // Purpose: We have stats data from Steam. It is authoritative, so update
        //			our data with those results now.
        //-----------------------------------------------------------------------------
        private void OnUserStatsReceived(UserStatsReceived_t pCallback)
        {
            if (!SteamManager.Initialized)
                return;

            // we may get callbacks for other games' stats arriving, ignore them
            if ((ulong)_gameID == pCallback.m_nGameID)
            {
                if (EResult.k_EResultOK == pCallback.m_eResult)
                {
                    Debug.Log("Received stats and achievements from Steam\n");

                    _isStatsValid = true;

                    // load achievements
                    foreach (AchievementObject ach in _achievements)
                    {
                        bool ret = SteamUserStats.GetAchievement(ach.AchievementID.ToString(), out ach.IsAchieved);
                        if (ret)
                        {
                            ach.AchievementName =
                                SteamUserStats.GetAchievementDisplayAttribute(ach.AchievementID.ToString(), "name");
                            ach.Description =
                                SteamUserStats.GetAchievementDisplayAttribute(ach.AchievementID.ToString(), "desc");
                        }
                        else
                        {
                            Debug.LogWarning("SteamUserStats.GetAchievement failed for Achievement " +
                                             ach.AchievementID + "\nIs it registered in the Steam Partner site?");
                        }
                    }

                    // TODO: load stats
                    SteamUserStats.GetStat("NumGames", out _unLockBuildings);
                    SteamUserStats.GetStat("UnlockItems", out _mostUnLockItems);
                    // TODO: GetStat ulong
                    // SteamUserStats.GetStat("MaxCoins", out _mostCoins);
                    // SteamUserStats.GetStat("SingleCoins", out _mostCoinsProduce);
                    SteamUserStats.GetStat("TouchAnimalCount", out _totalTouchAnimals);
                    SteamUserStats.GetStat("CollectAnimals", out _mostCollectAnimals);
                    SteamUserStats.GetStat("AttackBirds", out _totalAttackBirds);
                }
                else
                {
                    Debug.Log("RequestStats - failed, " + pCallback.m_eResult);
                }
            }
        }

        //-----------------------------------------------------------------------------
        // Purpose: Our stats data was stored!
        //-----------------------------------------------------------------------------
        private void OnUserStatsStored(UserStatsStored_t pCallback)
        {
            // we may get callbacks for other games' stats arriving, ignore them
            if ((ulong)_gameID == pCallback.m_nGameID)
            {
                if (EResult.k_EResultOK == pCallback.m_eResult)
                {
                    Debug.Log("StoreStats - success");
                }
                else if (EResult.k_EResultInvalidParam == pCallback.m_eResult)
                {
                    // One or more stats we set broke a constraint. They've been reverted,
                    // and we should re-iterate the values now to keep in sync.
                    Debug.Log("StoreStats - some failed to validate");
                    // Fake up a callback here so that we re-load the values.
                    UserStatsReceived_t callback = new UserStatsReceived_t();
                    callback.m_eResult = EResult.k_EResultOK;
                    callback.m_nGameID = (ulong)_gameID;
                    OnUserStatsReceived(callback);
                }
                else
                {
                    Debug.Log("StoreStats - failed, " + pCallback.m_eResult);
                }
            }
        }

        //-----------------------------------------------------------------------------
        // Purpose: An achievement was stored
        //-----------------------------------------------------------------------------
        private void OnAchievementStored(UserAchievementStored_t pCallback)
        {
            // We may get callbacks for other games' stats arriving, ignore them
            if ((ulong)_gameID == pCallback.m_nGameID)
            {
                if (0 == pCallback.m_nMaxProgress)
                {
                    Debug.Log("Achievement '" + pCallback.m_rgchAchievementName + "' unlocked!");
                }
                else
                {
                    Debug.Log("Achievement '" + pCallback.m_rgchAchievementName + "' progress callback, (" +
                              pCallback.m_nCurProgress + "," + pCallback.m_nMaxProgress + ")");
                }
            }
        }

        //-----------------------------------------------------------------------------
        // Purpose: Display the user's stats and achievements
        //-----------------------------------------------------------------------------
        public void Render()
        {
            if (!HasDebugGUI) return;
            if (!SteamManager.Initialized)
            {
                GUILayout.Label("Steamworks not Initialized");
                return;
            }

            // TODO: Show Stats 
            // GUILayout.Label("m_ulTickCountGameStart: " + m_ulTickCountGameStart);
            // GUILayout.Label("m_flGameDurationSeconds: " + m_flGameDurationSeconds);
            // GUILayout.Label("m_flGameFeetTraveled: " + m_flGameFeetTraveled);
            // GUILayout.Space(10);
            // GUILayout.Label("NumGames: " + m_nTotalGamesPlayed);
            // GUILayout.Label("NumWins: " + m_nTotalNumWins);
            // GUILayout.Label("NumLosses: " + m_nTotalNumLosses);
            // GUILayout.Label("FeetTraveled: " + m_flTotalFeetTraveled);
            // GUILayout.Label("MaxFeetTraveled: " + m_flMaxFeetTraveled);
            // GUILayout.Label("AverageSpeed: " + m_flAverageSpeed);
            // GUILayout.Label("UnlockBuilding: " + _buildingUnlockNum);
            // GUILayout.Label("TotalCoins: " + _coins);
            //
            // GUILayout.BeginArea(new Rect(Screen.width - 300, 0, 300, 800));
            // foreach (Achievement_t ach in _achievements)
            // {
            //     GUILayout.Label(ach.m_eAchievementID.ToString());
            //     GUILayout.Label(ach.m_strName + " - " + ach.m_strDescription);
            //     GUILayout.Label("Achieved: " + ach.m_bAchieved);
            //     GUILayout.Space(20);
            // }

            // TODO: FOR TESTING PURPOSES ONLY!
            // if (GUILayout.Button("RESET STATS AND ACHIEVEMENTS"))
            // {
            //     SteamUserStats.ResetAllStats(true);
            //     SteamUserStats.RequestCurrentStats();
            //     OnGameStateChange(EClientGameState.k_EClientGameActive);
            // }

            // GUILayout.EndArea();
        }

        private class AchievementObject
        {
            public readonly Achievement AchievementID;
            public string AchievementName;
            public string Description;
            public bool IsAchieved;

            /// <summary>
            /// Creates an Achievement. You must also mirror the data provided here in https://partner.steamgames.com/apps/achievements/yourappid
            /// </summary>
            /// <param name="achievementID">The "API Name Progress Stat" used to uniquely identify the achievement.</param>
            /// <param name="achievementName">The "Display Name" that will be shown to players in game and on the Steam Community.</param>
            /// <param name="achievementDesc">The "Description" that will be shown to players in game and on the Steam Community.</param>
            public AchievementObject(Achievement achievementID, string achievementName, string achievementDesc)
            {
                AchievementID = achievementID;
                AchievementName = achievementName;
                Description = achievementDesc;
                IsAchieved = false;
            }
        }
    }
}