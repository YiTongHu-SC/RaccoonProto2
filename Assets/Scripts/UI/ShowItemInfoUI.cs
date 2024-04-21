using Raccoon;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace UI
{
    public class ShowItemInfoUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI ItemName;

        public void SetInfo(ItemData itemData)
        {
            ItemName.text = itemData.Name;
        }

        public void SetPos(Vector2 pos)
        {
            transform.position = pos + GameConfig.Instance.Offset;
        }
    }
}