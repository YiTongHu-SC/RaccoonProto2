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
        public bool IsAlive { get; private set; }
        public ItemData ItemData { get; private set; }
        public int ItemID => ItemData.ItemID;
        public CardData CardData { get; private set; }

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
            GameData.Instance.GameUI.SetPlaceItem(CardData);
            GameEvent.Instance.ChooseCardEvent.RaiseEvent();
            KillSelf();
        }

        public void OnSpawn()
        {
            IsAlive = true;
        }

        public void OnDespawn()
        {
            IsAlive = false;
        }

        public void KillSelf()
        {
            if (!IsAlive) return;
            LeanPool.Despawn(this);
        }
    }
}