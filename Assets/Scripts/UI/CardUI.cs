using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CardUI : MonoBehaviour
    {
        [SerializeField] private Image Icon;
        [SerializeField] private TextMeshProUGUI Content;
        
        public ItemData ItemData { get; private set; }
        public int ItemID => ItemData.ItemID;
        
        public void SetItem(int itemId)
        {
            ItemData = GameData.Instance.ItemDataManager.GetItemData(itemId);
            Icon.sprite = GameData.Instance.ItemDataManager.GetSprite(ItemID);
        }
    }
}