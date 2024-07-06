using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CardUI : MonoBehaviour, IPoolable
    {
        [SerializeField] private Image Icon;
        [SerializeField] private TextMeshProUGUI Content;
        [SerializeField] private TextMeshProUGUI Title;
        private Button _button;
        private GameUI GameUI { get; set; }
        private RandomCardUI Owner { get; set; }
        public ItemData ItemData { get; private set; }
        public int ItemID => ItemData.ItemID;
        public CardData CardData { get; private set; }

        public virtual void Awake()
        {
            _button = GetComponentInChildren<Button>();
        }

        public void SetItem(int itemId)
        {
            ItemData = GameData.Instance.ItemDataManager.GetItemData(itemId);
            CardData = GameData.Instance.ItemDataManager.GetCardData(itemId);
            Icon.sprite = GameData.Instance.ItemDataManager.GetSprite(ItemID);
            Content.text = ItemData.Description;
            Title.text = ItemData.Name;
        }

        public void OnChooseItem()
        {
            GameUI.PlaceItem(CardData);
            Owner.Close();
        }

        public void SetGameUI(GameUI gameUI)
        {
            GameUI = gameUI;
        }

        public void SetOwner(RandomCardUI owner)
        {
            Owner = owner;
        }

        public void OnSpawn()
        {
            _button.onClick.AddListener(OnChooseItem);
        }

        public void OnDespawn()
        {
            _button.onClick.RemoveListener(OnChooseItem);
            transform.SetParent(null);
        }
    }
}