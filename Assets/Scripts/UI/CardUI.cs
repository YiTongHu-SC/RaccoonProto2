using System;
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
        [SerializeField] private TextMeshProUGUI Content;
        [SerializeField] private TextMeshProUGUI Title;
        private CardLockUI _cardLockUI;
        private CoinsCostUI _cost;
        public bool IsAlive { get; private set; }
        private ItemData ItemData => CardData.ItemData;
        public int ItemID => ItemData.ItemID;
        public CardData CardData { get; private set; }
        private bool EnableCost { get; set; }
        public bool IsLockedInShop { get; private set; }

        private void Awake()
        {
            _cost = GetComponentInChildren<CoinsCostUI>();
            _cardLockUI = GetComponentInChildren<CardLockUI>();
        }

        public void SetItem(int itemId)
        {
            CardData = GameData.Instance.ItemDataManager.GetCardData(itemId);
            Icon.sprite = GameData.Instance.ItemDataManager.GetSprite(ItemID);
            Content.text = ItemData.Description;
            Title.text = ItemData.Name;
            _cost.SetCoins(ItemData.Value);
        }

        public void OnChooseItem()
        {
            if (GameData.Instance.TryCostCoins(ItemData.Value))
            {
                GameData.Instance.GameUI.SetPlaceItem(CardData);
                GameEvent.Instance.ChooseCardEvent.RaiseEvent();
                KillSelf();
            }
            else
            {
                GameEvent.Instance.ShowTipEvent.RaiseEvent("金币不足");
            }
        }

        public void OnSpawn()
        {
            IsAlive = true;
            IsLockedInShop = false;
        }

        public void OnDespawn()
        {
            IsAlive = false;
        }

        public void KillSelf()
        {
            if (!IsAlive) return;
            LeanPool.Despawn(this);
        }

        public void SetCostEnable(bool enable)
        {
            EnableCost = enable;
            if (EnableCost)
            {
                _cost.gameObject.SetActive(true);
            }
            else
            {
                _cost.gameObject.SetActive(false);
            }
        }

        public void LockCard()
        {
            IsLockedInShop = !IsLockedInShop;
            _cardLockUI.SetStatus(IsLockedInShop);
        }
    }
}