using I2.Loc;
using Raccoon.Core;
using UnityEngine;

namespace UI
{
    public class UIDetailSetter : MonoBehaviour, IItemSetter
    {
        [SerializeField] private Localize LocalizeTitle;
        [SerializeField] private Localize LocalizeContent;

        public void SetItem(ItemData itemData)
        {
        }

        public void SetInfo(string title, string content)
        {
            LocalizeTitle.Term = title;
            LocalizeContent.Term = content;
        }
    }
}