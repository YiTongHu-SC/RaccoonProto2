using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ItemIcon : MonoBehaviour, IPoolable
    {
        [SerializeField] protected Image IconImage;
        [SerializeField] private Color UnlockColor;
        [SerializeField] private TextMeshProUGUI PriceText;
        [SerializeField] private GameObject CoinIcon;
        private Animator _animator;
        private Material _unlockMaterial;

        private Button _button;

        // private static readonly int GhostBlend = Shader.PropertyToID("_GhostBlend");
        private static readonly int Color1 = Shader.PropertyToID("_Color");
        private ItemSlot Slot { get; set; }
        private CardData CardData { get; set; }
        private GameUI GameUI { get; set; }
        private ItemControllerUI Owner { get; set; }
        public int ItemID => ItemData.ItemID;
        private ItemData ItemData => CardData.ItemData;
        private ItemType ItemType => ItemData.ItemType;
        private int Value => ItemData.Value;
        private ItemUnlockStatus _unlockStatus;
        private static readonly int Bounce = Animator.StringToHash("Bounce");

        public virtual void Awake()
        {
            _button = GetComponentInChildren<Button>();
            _unlockMaterial = Instantiate(IconImage.material);
            IconImage.material = _unlockMaterial;
            _animator = GetComponentInChildren<Animator>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnChooseItem);
            GameEvent.Instance.ItemUnlockEvent.EventRaised += OnUnlockItem;
        }


        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnChooseItem);
            GameEvent.Instance.ItemUnlockEvent.EventRaised -= OnUnlockItem;
        }

        public void SetSlot(ItemSlot slot)
        {
            Slot = slot;
        }

        public void SetItem(int itemId)
        {
            CardData = GameData.Instance.ItemDataManager.GetCardData(itemId);
            IconImage.sprite = GameData.Instance.ItemDataManager.GetSprite(ItemID);
            PriceText.text = Value.ToString();
        }

        public void SetGameUI(GameUI gameUI)
        {
            GameUI = gameUI;
        }

        public void SetOwner(ItemControllerUI controller)
        {
            Owner = controller;
        }

        public void OnSpawn()
        {
            _unlockStatus = ItemUnlockStatus.Locked;
        }

        public void OnDespawn()
        {
            transform.SetParent(null);
        }

        public virtual void OnChooseItem()
        {
            if (_unlockStatus == ItemUnlockStatus.Locked)
            {
                GameEvent.Instance.ShowTipEvent.RaiseEvent("完成任务解锁");
                return;
            }

            switch (ItemType)
            {
                case ItemType.Land:
                    GameData.Instance.GameUI.SetPlaceItem(CardData);
                    GameEvent.Instance.ChooseCardEvent.RaiseEvent();
                    break;
                case ItemType.Building:
                    GameData.Instance.GameUI.SetPlaceItem(CardData);
                    GameEvent.Instance.ChooseCardEvent.RaiseEvent();
                    break;
                case ItemType.Crop:
                    GameUI.SetPlaceItem(this.CardData, PlaceMode.Multi, Value);
                    Owner.CloseSlotHighlight();
                    Slot.SetHighlight(true);
                    break;
            }

            _animator.SetTrigger(Bounce);
        }

        public void DespawnSelf()
        {
            LeanPool.Despawn(this);
        }

        public void SetUnlock(ItemUnlockStatus unlockStatus)
        {
            Debug.Log($"SetUnlock {ItemID}:{unlockStatus}");
            _unlockStatus = unlockStatus;
            _unlockMaterial.SetColor(Color1,
                _unlockStatus == ItemUnlockStatus.Unlock ? Color.white : UnlockColor);
            PriceText.gameObject.SetActive(_unlockStatus == ItemUnlockStatus.Unlock);
            CoinIcon.SetActive(_unlockStatus == ItemUnlockStatus.Unlock);
        }

        private void OnUnlockItem(int itemID)
        {
            if (itemID == ItemID)
            {
                SetUnlock(ItemUnlockStatus.Unlock);
            }
        }
    }
}