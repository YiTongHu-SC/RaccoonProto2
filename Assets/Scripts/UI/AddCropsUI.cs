using Raccoon.Singletons;

namespace UI
{
    public class AddCropsUI : AddPropsUI
    {
        public override void SetItem(int itemId, ulong num)
        {
            IconImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(itemId);
            Content.text = $"+{num}";
        }
    }
}