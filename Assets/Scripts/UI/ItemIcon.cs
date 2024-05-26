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
        [SerializeField] protected Image IconImage;
        [SerializeField] private TextMeshProUGUI NumText;
        private Button _button;
        protected int ItemNum { get; set; }
        protected GameUI GameUI { get; set; }
        public GameObject ItemPrefab { get; private set; }
        public LandMass LandMass { get; set; }
        public bool WithBuilding { get; set; }
        public bool WithLand { get; set; }
        public ItemControllerUI Owner { get; set; }
        public int ItemID => ItemData.ItemID;
        public ItemData ItemData { get; private set; }
        public ItemType ItemType => ItemData.ItemType;

        public virtual void Awake()
        {
            _button = GetComponentInChildren<Button>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnChooseItem);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnChooseItem);
        }


        public virtual void SetItemData(int itemid)
        {
            ItemData = GameData.Instance.ItemDataManager.GetItemData(itemid);
            IconImage.sprite = GameData.Instance.ItemDataManager.GetSprite(ItemID);
            ItemPrefab = GameData.Instance.ItemDataManager.GetItemPrefab(ItemID);
            LandMass = GameData.Instance.LandMassData.GetLandData(ItemID);
            switch (ItemType)
            {
                case ItemType.Land:
                    WithBuilding = false;
                    WithLand = true;
                    break;
                case ItemType.Building:
                    WithBuilding = true;
                    WithLand = true;
                    break;
                case ItemType.Crop:
                    WithBuilding = false;
                    WithLand = false;
                    break;
                case ItemType.Food:
                    WithBuilding = false;
                    WithLand = false;
                    break;
            }
        }

        public void SetItemNum(int num)
        {
            ItemNum = num;
            NumText.text = num.ToString();
        }

        public void SetGameUI(GameUI gameUI)
        {
            GameUI = gameUI;
        }

        public void SetOwner(ItemControllerUI controller)
        {
            Owner = controller;
        }

        public void OnSpawn()
        {
            SetItemNum(0);
            WithBuilding = false;
            WithLand = false;
        }

        public void OnDespawn()
        {
        }

        public virtual void OnChooseItem()
        {
            Owner.SelectItem(ItemID);
            switch (ItemType)
            {
                case ItemType.Land:
                case ItemType.Building:
                case ItemType.Crop:
                    GameUI.SetCurrentItem(this);
                    break;
            }
        }

        public void SetSelectIcon(bool show)
        {
            IconImage.color = show ? Color.green : Color.white;
        }
    }
}