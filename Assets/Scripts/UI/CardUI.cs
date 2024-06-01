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
        private GameUI GameUI { get; set; }
        public ItemData ItemData { get; private set; }
        public int ItemID => ItemData.ItemID;
        public CardData CardData { get; private set; }

        public void SetItem(int itemId)
        {
            ItemData = GameData.Instance.ItemDataManager.GetItemData(itemId);
            CardData = GameData.Instance.ItemDataManager.GetCardData(itemId);
            Icon.sprite = GameData.Instance.ItemDataManager.GetSprite(ItemID);
        }

        public void OnChoose()
        {
            GameUI.SetCurrentItem(this.CardData);
        }

        public void SetGameUI(GameUI gameUI)
        {
            GameUI = gameUI;
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }
    }
}