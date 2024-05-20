using System;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class BuildingItemIcon : MonoBehaviour, IPoolable
    {
        [SerializeField] private Image Image;
        [SerializeField] private TextMeshProUGUI Text;
        private GameBuildingData _gameBuildingData;
        private int _itemNum;
        private GameUI _gameUI;
        public int ItemID => _gameBuildingData.ItemID;
        public GameObject WorkGameGo { get; private set; }

        public void SetItemData(int itemID)
        {
            _gameBuildingData = GameData.Instance.ItemDataManager.GetBuildingData(itemID);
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
            _gameUI.BuildingActive(this);
        }
    }
}