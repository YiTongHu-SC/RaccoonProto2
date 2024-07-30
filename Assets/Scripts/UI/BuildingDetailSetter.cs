using Raccoon.Core;
using TMPro;
using UnityEngine;

namespace UI
{
    public class BuildingDetailSetter : MonoBehaviour, IItemSetter
    {
        [SerializeField] private TextMeshProUGUI TitleText;
        [SerializeField] private TextMeshProUGUI ContentText;
        [SerializeField] private TextMeshProUGUI ScopeText;

        public void SetItem(ItemData itemData)
        {
            TitleText.text = itemData.Name;
            ContentText.text = itemData.Description;
            ScopeText.text = $"作用范围：{itemData.Scope}";
        }
    }
}