using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class BuildingDetailSetter : MonoBehaviour, IItemSetter
    {
        [SerializeField] private Image IconImage;
        [SerializeField] private TextMeshProUGUI TitleText;
        [SerializeField] private TextMeshProUGUI ContentText;
        [SerializeField] private TextMeshProUGUI ScopeText;

        public void SetItem(ItemData itemData)
        {
            IconImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(itemData.ItemID);
            TitleText.text = itemData.Name;
            ContentText.text = itemData.Description;
            ScopeText.text = $"作用范围：{itemData.Scope}";
        }
    }
}