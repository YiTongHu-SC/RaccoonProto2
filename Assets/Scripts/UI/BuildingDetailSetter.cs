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
        [SerializeField] private LocalizationParamsManager LocalizeContentParamsManager;

        public void SetItem(ItemData itemData)
        {
            IconImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(itemData.ItemID);
            LocalizeTitle.Term = itemData.Name;
            LocalizeContent.Term = itemData.Description;
            LocalizeScope.SetParameterValue("Scope", itemData.Scope.ToString());
            var parameter = GameData.Instance.ItemDataManager.GetBuildingParameter(itemData.ItemID);
            LocalizeContentParamsManager.SetParameterValue("Par_0", $"{parameter.Parameter0}");
            LocalizeContentParamsManager.SetParameterValue("Par_1", $"{parameter.Parameter1}");
            LocalizeContentParamsManager.SetParameterValue("Par_2", $"{parameter.Parameter2}");
        }
    }
}