using System;
using Lean.Pool;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Raccoon.Core
{
    public class CropDetail : MonoBehaviour, IPoolable
    {
        [SerializeField] private Image IconImage;
        [SerializeField] private TextMeshProUGUI TitleText;
        [SerializeField] private TextMeshProUGUI ValueText;
        [SerializeField] private TextMeshProUGUI FoodNumText;
        [SerializeField] private TextMeshProUGUI LoopTimesText;
        [SerializeField] private TextMeshProUGUI HarvestDurationText;
        private RectTransform _rectTransform;
        private RectTransform _canvasRectTransform;
        public bool IsAlive { get; set; }

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _canvasRectTransform = GameData.Instance.GameUI.GetComponent<RectTransform>();
        }

        public void SetItem(ItemData itemData)
        {
            TitleText.text = itemData.Name;
            var foodData = GameData.Instance.ItemDataManager.CropDataDict[itemData.ItemID];
            var foodValue = GameData.Instance.ItemDataManager.GetItemData(foodData.FoodItemID).Value;
            var foodNum = foodData.FoodNum;
            var loopTimes = foodData.LoopNum;
            var harvestDuration = (foodData.Grow1 + foodData.Grow2 + foodData.Grow3);

            ValueText.text = $"果实价值：{foodValue}";
            FoodNumText.text = $"果实数量：{foodNum}";
            LoopTimesText.text = $"收获次数：{loopTimes}";
            HarvestDurationText.text = $"成熟时间：{harvestDuration}秒";

            IconImage.sprite = GameData.Instance.ItemDataManager.GetSprite(itemData.ItemID);
            UpdatePos();
        }

        public void OnSpawn()
        {
            IsAlive = true;
        }

        public void OnDespawn()
        {
            IsAlive = false;
        }

        private void Update()
        {
            UpdatePos();
        }

        private void UpdatePos()
        {
            // 跟随指针位置
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRectTransform, Input.mousePosition,
                GameData.Instance.UICamera, out var pos);
            _rectTransform.anchoredPosition = pos + GameConfig.Instance.DetailOffset;
        }

        public void KillSelf()
        {
            if (!IsAlive) return;
            LeanPool.Despawn(this);
        }
    }
}