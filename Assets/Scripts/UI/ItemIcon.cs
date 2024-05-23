using Lean.Pool;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public abstract class ItemIcon : MonoBehaviour, IPoolable
    {
        [SerializeField] protected Image IconImage;
        [SerializeField] private TextMeshProUGUI NumText;
        private Button _button;
        protected int ItemNum { get; set; }
        protected GameUI GameUI { get; set; }
        public GameObject ItemPrefab { get; private set; }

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

        public abstract int GetItemID();

        public virtual void SetItemData(int itemID)
        {
            IconImage.sprite = GameData.Instance.ItemDataManager.GetSprite(itemID);
            ItemPrefab = GameData.Instance.ItemDataManager.GetItemPrefab(itemID);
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

        public void OnSpawn()
        {
            SetItemNum(0);
        }

        public void OnDespawn()
        {
        }

        public virtual void OnChooseItem()
        {
        }
    }
}