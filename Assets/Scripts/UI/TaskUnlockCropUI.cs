using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class TaskUnlockCropUI : MonoBehaviour
    {
        [SerializeField] private Image CropImage;
        [SerializeField] private TextMeshProUGUI CropName;

        public void SetCrop(int itemId)
        {
            CropImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(itemId);
            CropName.text = GameData.Instance.ItemDataManager.GetItemData(itemId).Name;
        }
    }
}