using System;
using Lean.Pool;
using Raccoon;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace UI
{
    public class ShowItemInfoUI : MonoBehaviour, IPoolable
    {
        [SerializeField] private TextMeshProUGUI ItemName;
        private RectTransform _rectTransform;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void SetInfo(ItemData itemData)
        {
            ItemName.text = itemData.Name;
        }

        public void SetPos(Vector2 mousePos)
        {
            RectTransformUtility.ScreenPointToWorldPointInRectangle(_rectTransform, mousePos, Camera.main,
                out Vector3 pos);
            _rectTransform.position = pos + (Vector3)GameConfig.Instance.Offset;
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }
    }
}