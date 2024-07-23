using System;
using TMPro;
using UnityEngine;

namespace UI
{
    public class CardLockUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI LockText;

        private void Start()
        {
            SetStatus(false);
        }

        public void SetStatus(bool locked)
        {
            LockText.text = locked ? "已锁定" : "未锁定";
        }
    }
}