using I2.Loc;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CropDetailSetter : MonoBehaviour, IItemSetter
    {
        [SerializeField] private Image IconImage;
        [SerializeField] private Localize LocalizeTitle;
        [SerializeField] private LocalizationParamsManager LocalizeValue;
        [SerializeField] private LocalizationParamsManager LocalizeNum;
        [SerializeField] private LocalizationParamsManager LocalizeTimes;
        [SerializeField] private LocalizationParamsManager LocalizeDuration;

        public void SetItem(ItemData itemData)
        {
            LocalizeTitle.Term = itemData.Name;
            var foodData = GameData.Instance.ItemDataManager.CropDataDict[itemData.ItemID];
            var foodValue = GameData.Instance.ItemDataManager.GetItemData(foodData.FoodItemID).Value;
            var foodNum = foodData.FoodNum;
            var loopTimes = foodData.LoopNum;
            var harvestDuration = (foodData.Grow1 + foodData.Grow2 + foodData.Grow3);

            IconImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(itemData.ItemID);
            LocalizeValue.SetParameterValue("Value", foodValue.ToString());
            LocalizeNum.SetParameterValue("Value", foodNum.ToString());
            LocalizeTimes.SetParameterValue("Value", loopTimes.ToString());
            LocalizeDuration.SetParameterValue("Value", harvestDuration.ToString());
        }

        public void SetInfo(string title, string content)
        {
        }
    }
}