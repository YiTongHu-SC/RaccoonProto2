using UnityEngine;

namespace UI
{
    public class ItemSlot : MonoBehaviour
    {
        [SerializeField] private Transform Socket;
        [SerializeField] private GameObject SlotHighlight;
        private ItemIcon ItemIcon { get; set; }

        private void Start()
        {
            SetHighlight(false);
        }

        public void SetItem(ItemIcon itemIcon)
        {
            itemIcon.transform.SetParent(Socket, false);
            itemIcon.SetSlot(this);
            ItemIcon = itemIcon;
        }

        public void ClearItem()
        {
            ItemIcon.DespawnSelf();
        }

        public void SetHighlight(bool enable)
        {
            SlotHighlight.SetActive(enable);
        }
    }
}