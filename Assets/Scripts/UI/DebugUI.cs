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
        [SerializeField] private Animator DebugLandUIAnimator;

        private List<GameDebugInputData> _debugInputData;
        private bool _isOnGm;
        private static readonly int IsOpen = Animator.StringToHash("IsOpen");
        private int ItemID { get; set; }
        private int ItemNum { get; set; }
        private bool IsOpenDebugItem { get; set; }

        private void Awake()
        {
            _debugInputData = GetComponentsInChildren<GameDebugInputData>().ToList();
        }

        private void Start()
        {
            _isOnGm = false;
            DebugPanel.SetActive(_isOnGm);
            IsOpenDebugItem = false;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                OpenGm();
            }

            if (Input.GetKeyDown(KeyCode.H))
            {
                IsOpenDebugItem = !IsOpenDebugItem;
                DebugBuildingUIAnimator.SetBool(IsOpen, IsOpenDebugItem);
                DebugLandUIAnimator.SetBool(IsOpen, IsOpenDebugItem);
            }
        }

        private void OpenGm()
        {
            _isOnGm = !_isOnGm;
            DebugPanel.SetActive(_isOnGm);
            Cursor.visible = true;
        }

        public void CloseGm()
        {
            _isOnGm = false;
            DebugPanel.SetActive(_isOnGm);
            Cursor.visible = false;
        }

        public void AddItem()
        {
            var itemID = Convert.ToInt32(_debugInputData[0].GetParameter(1));
            var itemNum = Convert.ToInt32(_debugInputData[0].GetParameter(0));
            GameData.Instance.AddItem(itemID, itemNum);
        }

        public void AddCoins()
        {
            var itemNum = Convert.ToInt32(_debugInputData[1].GetParameter(0));
            GameData.Instance.AddCoins(itemNum);
        }
    }
}