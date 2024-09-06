using I2.Loc;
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
        [SerializeField] private Localize LocalizeTitle;
        [SerializeField] private Localize LocalizeContent;
        [SerializeField] private LocalizationParamsManager LocalizeScope;

        public void SetItem(ItemData itemData)
        {
            IconImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(itemData.ItemID);
            LocalizeTitle.Term = itemData.Name;
            LocalizeContent.Term = itemData.Description;
            LocalizeScope.SetParameterValue("Scope", itemData.Scope.ToString());
        }
    }
}