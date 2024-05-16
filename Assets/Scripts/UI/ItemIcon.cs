using System;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ItemIcon : MonoBehaviour, IPoolable
    {
        [SerializeField] private Image Image;
        [SerializeField] private TextMeshProUGUI Text;
        private ItemData _itemData;
        private int _itemNum;
        private GameUI _gameUI;
        public int ItemID => _itemData.ItemID;
        public GameObject WorkGameGo { get; private set; }

        public void SetItemData(int itemID)
        {
            _itemData = GameData.Instance.ItemDataManager.GetData(itemID);
            Image.sprite = GameData.Instance.ItemDataManager.GetSprite(itemID);
            WorkGameGo = GameData.Instance.ItemDataManager.GetItemGo(itemID);
        }

        public void SetItemNum(int num)
        {
            _itemNum = num;
            Text.text = num.ToString();
        }

        public void SetGameUI(GameUI gameUI)
        {
            _gameUI = gameUI;
        }

        public void OnSpawn()
        {
            SetItemNum(0);
        }

        public void OnDespawn()
        {
        }

        public void OnChooseItem()
        {
            _gameUI.SetBuildingActive(this, true);
        }
    }
}