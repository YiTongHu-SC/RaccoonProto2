using System;
using System.Collections.Generic;
using System.Linq;
using Raccoon.Singletons;
using Raccoon.Tool;
using UnityEngine;

namespace UI
{
    public class DebugUI : MonoBehaviour
    {
        [SerializeField] private GameObject DebugPanel;
        [SerializeField] private Animator DebugBuildingUIAnimator;

        private List<GameDebugInputData> _debugInputData;
        private bool _isOnGm;
        private static readonly int IsOpen = Animator.StringToHash("IsOpen");
        private bool IsOpenDebugItem { get; set; }

        private void Start()
        {
            _isOnGm = false;
            IsOpenDebugItem = false;
            OpenGm();
            _debugInputData = GetComponentsInChildren<GameDebugInputData>().ToList();
            CloseGm();
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.G))
            {
                // GM工具
                OpenGm();
            }

            if (Input.GetKeyDown(KeyCode.H))
            {
                // 打开测试工具栏
                IsOpenDebugItem = !IsOpenDebugItem;
                if (DebugBuildingUIAnimator)
                {
                    DebugBuildingUIAnimator.SetBool(IsOpen, IsOpenDebugItem);
                }
            }

            if (Input.GetKeyDown(KeyCode.M))
            {
                // 自动刷新全局地图
                GameEvent.Instance.GameStartEnterEvent.RaiseEvent();
            }

            if (Input.GetKeyDown(KeyCode.U))
            {
                // 隐藏所有UI
                var open = !GameData.Instance.GameUI.IsMainSocketOn;
                GameData.Instance.GameUI.SetMainSocketsEnable(open);
            }
#endif
        }

        private void OpenGm()
        {
            _isOnGm = !_isOnGm;
            DebugPanel.SetActive(_isOnGm);
        }

        public void CloseGm()
        {
            _isOnGm = false;
            DebugPanel.SetActive(_isOnGm);
        }

        public void AddCoins()
        {
            var itemNum = Convert.ToInt32(_debugInputData[0].GetParameter(0));
            GameData.Instance.AddCoins(itemNum);
        }

        public void UnlockAllBuildings()
        {
            GameData.Instance.GameProcessManager.DebugUnlockAllBuildings();
        }

        public void UnlockAllCrops()
        {
            GameData.Instance.GameProcessManager.DebugUnlockAllCrops();
        }
    }
}