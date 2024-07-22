using System;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace UI
{
    public class DebugUI : MonoBehaviour
    {
        [SerializeField] private GameObject DebugPanel;
        [SerializeField] private TMP_InputField ItemIDInput;
        [SerializeField] private TMP_InputField ItemNumInput;
        [SerializeField] private Animator DebugBuildingUIAnimator;
        [SerializeField] private Animator DebugLandUIAnimator;

        private bool _isOnGm;
        private static readonly int IsOpen = Animator.StringToHash("IsOpen");
        private int ItemID { get; set; }
        private int ItemNum { get; set; }
        private bool IsOpenDebugItem { get; set; }

        private void Start()
        {
            _isOnGm = false;
            DebugPanel.SetActive(_isOnGm);
            ItemIDInput.text = "100000";
            ItemNumInput.text = "1";
            GetItemInput();
            IsOpenDebugItem = false;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                _isOnGm = !_isOnGm;
                DebugPanel.SetActive(_isOnGm);
            }

            if (Input.GetKeyDown(KeyCode.H))
            {
                IsOpenDebugItem = !IsOpenDebugItem;
                DebugBuildingUIAnimator.SetBool(IsOpen, IsOpenDebugItem);
                DebugLandUIAnimator.SetBool(IsOpen, IsOpenDebugItem);
            }
        }

        public void AddItem()
        {
            GetItemInput();
            GameData.Instance.AddItem(ItemID, ItemNum);
        }

        public void GetItemInput()
        {
            ItemID = Convert.ToInt32(ItemIDInput.text);
            ItemNum = Convert.ToInt32(ItemNumInput.text);
        }

        public void CloseGm()
        {
            _isOnGm = false;
            DebugPanel.SetActive(_isOnGm);
        }
    }
}