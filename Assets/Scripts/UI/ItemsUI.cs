using System;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class ItemsUI : MonoBehaviour
    {
        [SerializeField] private Transform Socket;

        private void Start()
        {
            AddItems();
        }

        private void AddItems()
        {
            foreach (var itemID in GameData.Instance.ItemDataManager.ItemIDs)
            {
                var item = GameData.Instance.SpawnItemIcon(Socket);
                item.SetItemData(itemID);
            }
        }
    }
}