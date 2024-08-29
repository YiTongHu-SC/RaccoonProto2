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
        [SerializeField] private CoinsCostUI Cost;
        [SerializeField] private Button ChooseButton;
        [SerializeField] private GameObject UnlockGo;
        private ShopSlot _shopSlot;
        private CardComponent _cardComponent;
        private RectTransform _rectTransform;
        public bool IsAlive { get; private set; }
        public ItemData ItemData => CardData.ItemData;
        public int ItemID => ItemData.ItemID;
        public CardData CardData { get; private set; }
        private bool EnableCost { get; set; }

        private void Awake()
        {
            _cardComponent = GetComponent<CardComponent>();
        }

        private void Start()
        {
            _cardComponent.SetOwner(this);
        }

        public void RegisterSlot(ShopSlot shopSlot)
        {
            _shopSlot = shopSlot;
        }

        public void SetItem(int itemId)
        {
            CardData = GameData.Instance.ItemDataManager.GetCardData(itemId);
            Icon.sprite = GameData.Instance.ItemDataManager.GetIconSprite(ItemID);
            Title.text = ItemData.Name;
            CardBgUI.SetCard(ItemData);
        }

        public void OnSpawn()
        {
            IsAlive = true;
            UnlockGo.SetActive(false);
            _rectTransform = GetComponent<RectTransform>();
            ResetAnchor();
        }

        public void OnDespawn()
        {
            Debug.Log($"DeSpawnCard : {ItemID}");
            IsAlive = false;
            if (_shopSlot != null)
            {
                _shopSlot.HasCard = false;
                _shopSlot = null;
            }
        }

        public void KillSelf()
        {
            if (!IsAlive) return;
            LeanPool.Despawn(this);
        }

        public void ForceKillSelf()
        {
            IsAlive = false;
            LeanPool.Despawn(this);
        }

        public void SetCostEnable(bool enable)
        {
            EnableCost = enable;
            if (EnableCost)
            {
                Cost.gameObject.SetActive(true);
                Cost.SetCoins(GameData.Instance.GameCardRecord.GetPrice(ItemData));
            }
            else
            {
                Cost.gameObject.SetActive(false);
            }
        }

        public void SetChooseEnable(bool hasChoose)
        {
            ChooseButton.gameObject.SetActive(hasChoose);
        }

        public void EnableUnlockIcon()
        {
            UnlockGo.SetActive(true);
        }

        public void ResetAnchor()
        {
            _rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            _rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        }
    }
}