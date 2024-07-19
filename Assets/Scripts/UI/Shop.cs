using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class Shop : MonoBehaviour
    {
        [SerializeField] private GameObject ShopPanel;
        [SerializeField] private GameObject ShopMask;

        public bool IsOpen { get; private set; }

        private void Start()
        {
            Close();
        }

        public void Open()
        {
            IsOpen = true;
            ShopPanel.SetActive(true);
            ShopMask.SetActive(true);
            GameData.Instance.GameUI.SetItemSlot(false);
        }

        public void Close()
        {
            IsOpen = false;
            ShopPanel.SetActive(false);
            ShopMask.SetActive(false);
            GameData.Instance.GameUI.SetItemSlot(true);
        }

        public void ClickButton()
        {
            if (IsOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }
    }
}