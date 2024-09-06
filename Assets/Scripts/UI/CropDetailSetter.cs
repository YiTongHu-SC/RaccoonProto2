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
        [SerializeField] private TextMeshProUGUI ValueText;
        [SerializeField] private TextMeshProUGUI FoodNumText;
        [SerializeField] private TextMeshProUGUI LoopTimesText;
        [SerializeField] private TextMeshProUGUI HarvestDurationText;

        public void SetItem(ItemData itemData)
        {
            LocalizeTitle.Term = itemData.Name;
            var foodData = GameData.Instance.ItemDataManager.CropDataDict[itemData.ItemID];
            var foodValue = GameData.Instance.ItemDataManager.GetItemData(foodData.FoodItemID).Value;
            var foodNum = foodData.FoodNum;
            var loopTimes = foodData.LoopNum;
            var harvestDuration = (foodData.Grow1 + foodData.Grow2 + foodData.Grow3);

            ValueText.text = $"果实价值：{foodValue}";
            FoodNumText.text = $"果实数量：{foodNum}";
            LoopTimesText.text = $"收获次数：{loopTimes}";
            HarvestDurationText.text = $"成熟时间：{harvestDuration}秒";

            IconImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(itemData.ItemID);
        }
    }
}