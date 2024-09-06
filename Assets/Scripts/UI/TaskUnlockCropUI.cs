using I2.Loc;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class TaskUnlockCropUI : MonoBehaviour
    {
        [SerializeField] private Image CropImage;
        [SerializeField] private Localize CropLocalize;

        public void SetCrop(int itemId)
        {
            CropImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(itemId);
            CropLocalize.Term = GameData.Instance.ItemDataManager.GetItemData(itemId).Name;
        }
    }
}