using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class AddCropsUI : AddPropsUI
    {
        public override void SetItem(int itemId, float num)
        {
            IconImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(itemId);
            Content.text = $"+{Mathf.Round(num):F0}";
        }
    }
}