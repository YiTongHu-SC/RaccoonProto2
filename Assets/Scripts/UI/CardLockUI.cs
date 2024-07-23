using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CardLockUI : MonoBehaviour
    {
        [SerializeField] private Image ButtonImage;
        [SerializeField] private TextMeshProUGUI LockText;
        [SerializeField] private Color LockedColor;
        [SerializeField] private Color UnLockedColor;
        [SerializeField] private GameObject LockIcon;

        private void Start()
        {
            SetStatus(false);
        }

        public void SetStatus(bool locked)
        {
            LockText.text = locked ? "已锁定" : "未锁定";
            ButtonImage.color = locked ? LockedColor : UnLockedColor;
            LockIcon.SetActive(locked);
        }
    }
}