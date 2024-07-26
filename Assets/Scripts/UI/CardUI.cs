using System;
using System.Collections.Generic;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CardUI : MonoBehaviour, IPoolable
    {
        [SerializeField] private Image Icon;
        [SerializeField] private TextMeshProUGUI Title;
        // [SerializeField] private CardLockUI CardLockUI;
        [SerializeField] private bool HasCardLock;
        [SerializeField] private CardBgUI CardBgUI;
        private ShopSlot _shopSlot;
        // private CoinsCostUI _cost;
        private CardComponent _cardComponent;
        public bool IsAlive { get; private set; }
        public ItemData ItemData => CardData.ItemData;
        public int ItemID => ItemData.ItemID;
        public CardData CardData { get; private set; }
        private bool EnableCost { get; set; }
        public bool IsLockedInShop { get; private set; }
        // public int CurrentPrice { get; private set; }

        private void Awake()
        {
            // _cost = GetComponentInChildren<CoinsCostUI>();
            _cardComponent = GetComponent<CardComponent>();
        }

        private void Start()
        {
            _cardComponent.SetOwner(this);
            IsLockedInShop = false;
            // CardLockUI.gameObject.SetActive(HasCardLock);
        }

        public void RegisterSlot(ShopSlot shopSlot)
        {
            _shopSlot = shopSlot;
        }

        public void SetItem(int itemId)
        {
            CardData = GameData.Instance.ItemDataManager.GetCardData(itemId);
            Icon.sprite = GameData.Instance.ItemDataManager.GetSprite(ItemID);
            Title.text = ItemData.Name;
            // CurrentPrice = GameData.Instance.GameCardRecord.GetPrice(ItemData);
            // _cost.SetCoins(CurrentPrice);
            CardBgUI.SetCard(ItemData);
        }

        public void OnSpawn()
        {
            IsAlive = true;
        }

        public void OnDespawn()
        {
            Debug.Log($"DeSpawnCard : {ItemID}");
            IsAlive = false;
            IsLockedInShop = false;
            // CardLockUI.SetStatus(IsLockedInShop);
            _shopSlot.HasCard = false;
        }

        public void KillSelf()
        {
            if (!IsAlive) return;
            LeanPool.Despawn(this);
        }

        public void SetCostEnable(bool enable)
        {
            EnableCost = enable;
            // if (EnableCost)
            // {
            //     _cost.gameObject.SetActive(true);
            // }
            // else
            // {
            //     _cost.gameObject.SetActive(false);
            // }
        }

        public void LockCard()
        {
            // IsLockedInShop = !IsLockedInShop;
            // CardLockUI.SetStatus(IsLockedInShop);
        }
    }
}