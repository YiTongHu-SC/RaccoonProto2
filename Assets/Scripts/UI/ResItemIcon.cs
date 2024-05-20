using System;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ResItemIcon : MonoBehaviour, IPoolable
    {
        [SerializeField] private Image Image;
        [SerializeField] private TextMeshProUGUI Text;
        private GameResData _itemData;
        private int _itemNum;
        private GameUI _gameUI;
        private Button _button;
        public int ItemID => _itemData.ItemID;
        public GameObject WorkGameGo { get; private set; }
        public ResItemsUI Owner { get; private set; }

        private void Awake()
        {
            _button = GetComponentInChildren<Button>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(SelectItem);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(SelectItem);
        }

        public void SetItemData(int itemID)
        {
            _itemData = GameData.Instance.ItemDataManager.GetResData(itemID);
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

        public void SetOwner(ResItemsUI resItemsUI)
        {
            Owner = resItemsUI;
        }

        public void OnSpawn()
        {
            SetItemNum(0);
        }

        public void OnDespawn()
        {
        }

        private void SelectItem()
        {
            Debug.Log("select Item");
            Owner.SelectItem(ItemID);
        }

        public void SetSelectIcon(bool show)
        {
            Image.color = show ? Color.green : Color.white;
        }
    }
}