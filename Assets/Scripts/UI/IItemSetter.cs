using Raccoon.Core;

namespace UI
{
    public interface IItemSetter
    {
        public void SetItem(ItemData itemData);
        public void SetInfo(string title, string content);
    }
}