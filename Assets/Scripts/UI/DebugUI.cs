#if !(UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX || UNITY_STANDALONE_OSX || STEAMWORKS_WIN || STEAMWORKS_LIN_OSX)
#define DISABLESTEAMWORKS
#endif

using System;
using System.Collections.Generic;
using Raccoon.Core;
using Raccoon.Singletons;
using Raccoon.Tool;
using UnityEngine;
using UnityEngine.InputSystem;

#if !DISABLESTEAMWORKS
using SteamWork;
using Steamworks;
#endif

namespace UI
{
    public class DebugUI : MonoBehaviour
    {
        [SerializeField] private GameObject MainSocket;
        [SerializeField] private List<GameDebugInputData> DebugInputData;
        [SerializeField] private GameDebugInputData DebugInputCommand;
        private bool _isOnGm;

        private static readonly int IsOpen = Animator.StringToHash("IsOpen");

        // private bool IsOpenDebugItem { get; set; }
        private IGameUISocket _gameUISocket;

        private void Awake()
        {
            _gameUISocket = GetComponentInParent<IGameUISocket>();
        }

        private void Start()
        {
            _isOnGm = false;
            // IsOpenDebugItem = false;
            DebugInputCommand.Clear();
            CloseGm();
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (Keyboard.current.gKey.wasPressedThisFrame)
            {
                // GM工具
                OpenGm();
            }

            // if (Input.GetKeyDown(KeyCode.H))
            // {
            //     // 打开测试工具栏
            //     IsOpenDebugItem = !IsOpenDebugItem;
            //     if (DebugBuildingUIAnimator)
            //     {
            //         DebugBuildingUIAnimator.SetBool(IsOpen, IsOpenDebugItem);
            //     }
            // }

            if (Keyboard.current.mKey.wasPressedThisFrame)
            {
                // 自动刷新全局地图
                GameEvent.Instance.GameStartEnterEvent.RaiseEvent();
            }

            if (Keyboard.current.uKey.wasPressedThisFrame)
            {
                // 隐藏所有UI
                var open = !GameData.Instance.GameUI.IsMainSocketOn;
                GameData.Instance.GameUI.SetMainSocketsEnable(open);
            }

            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                RunCommand();
                DebugInputCommand.Clear();
            }
#endif
        }

        private void RunCommand()
        {
            var command = DebugInputCommand.GetParameter(0);
            var commandParameters = command.Split(" ");
            switch (commandParameters[0])
            {
                case "set_rain":
                    switch (commandParameters[1])
                    {
                        case "true":
                            Debug.Log("Rain start");
                            GameData.Instance.WorldPropManager.RainProps.RainStart();
                            break;
                        case "false":
                            Debug.Log("Rain stop");
                            GameData.Instance.WorldPropManager.RainProps.RainStop();
                            break;
                    }

                    break;
                case "set_coins":
                    if (long.TryParse(commandParameters[1], out var result))
                    {
                        GameData.Instance.SetCoins(result);
                        Debug.Log("Coins changed");
                    }

                    break;
                case "complete_task":
                    GameData.Instance.TaskManager.CompleteCurrentTask();
                    break;
            }
        }

        private void OpenGm()
        {
            _isOnGm = !_isOnGm;
            MainSocket.SetActive(_isOnGm);
            GameData.Instance.GameManager.SetPauseGame(_isOnGm);
            _gameUISocket.SetMainSocketsEnable(!_isOnGm);
        }

        public void CloseGm()
        {
            _isOnGm = false;
            MainSocket.SetActive(_isOnGm);
            GameData.Instance.GameManager.SetPauseGame(_isOnGm);
            _gameUISocket.SetMainSocketsEnable(!_isOnGm);
        }

        public void AddCoins()
        {
            var itemNum = DebugInputData[0].GetParameter(0);
            GameData.Instance.AddCoins(Convert.ToInt64(itemNum));
        }

        public void UnlockAllBuildings()
        {
            GameData.Instance.GameProcessManager.DebugUnlockAllBuildings();
        }

        public void UnlockAllCrops()
        {
            GameData.Instance.GameProcessManager.DebugUnlockAllCrops();
        }

        public void UnlockItem()
        {
            var itemID = DebugInputData[1].GetParameter(0);
            GameData.Instance.GameProcessManager.UnlockItem(Convert.ToInt32(itemID));
        }

        public void ClearSteamAchievement()
        {
            GameEvent.Instance.ResetAchievementStatEvent.RaiseEvent();
        }
    }
}