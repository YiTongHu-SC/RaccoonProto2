using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class ItemControllerUI : MonoBehaviour
    {
        [SerializeField] public Transform Socket;
        public List<ItemIcon> ItemIcons { get; private set; }
        protected GameUI GameUI { get; private set; }

        private void Awake()
        {
            ItemIcons = new List<ItemIcon>();
            GameUI = GetComponentInParent<GameUI>();
        }

        private void Start()
        {
            AddItemIcons();
        }

        protected virtual void AddItemIcons()
        {
        }

        private void Update()
        {
            foreach (var itemIcon in ItemIcons)
            {
                var num = 0;
                if (GameData.Instance.AllItemNum.ContainsKey(itemIcon.GetItemID()))
                {
                    num = GameData.Instance.AllItemNum[itemIcon.GetItemID()];
                }

                itemIcon.SetItemNum(num);
            }
        }
    }
}