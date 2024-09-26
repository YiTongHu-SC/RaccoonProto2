using Raccoon.Singletons;
using UnityEngine.UI;

namespace UI
{
    public class AddCropsUI : AddPropsUI
    {
        private Image _iconImage;

        protected override void Awake()
        {
            base.Awake();
            _iconImage = GetComponentInChildren<Image>();
        }

        public override void SetItem(int itemId, int num)
        {
            _iconImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(itemId);
            Content.text = $"+{num}";
        }
    }
}