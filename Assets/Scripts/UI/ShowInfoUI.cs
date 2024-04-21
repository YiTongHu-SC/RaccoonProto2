using System;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class ShowInfoUI : MonoBehaviour
    {
        [SerializeField] private RectTransform UISocket;
        private ShowItemInfoUI _showItemInfo;
        private PointerState _currentPointerState;
        private ItemIcon _activeIcon;

        public enum PointerState
        {
            Free,
            Hover,
            Hold
        }

        private void Start()
        {
            _currentPointerState = PointerState.Free;
        }

        private void OnEnable()
        {
            GameEvent.Instance.OnPointerEnterEvent.EventRaised += PointerEnterItem;
            GameEvent.Instance.OnPointerExitEvent.EventRaised += PointerExitItem;
            GameEvent.Instance.OnPointerMoveEvent.EventRaised += PointerMoveItem;
            GameEvent.Instance.OnPointerHoldEvent.EventRaised += PointerHoldItem;
            GameEvent.Instance.OnPointerFreeEvent.EventRaised += PointerFreeItem;
        }

        private void OnDisable()
        {
            GameEvent.Instance.OnPointerEnterEvent.EventRaised -= PointerEnterItem;
            GameEvent.Instance.OnPointerExitEvent.EventRaised -= PointerExitItem;
            GameEvent.Instance.OnPointerMoveEvent.EventRaised -= PointerMoveItem;
            GameEvent.Instance.OnPointerHoldEvent.EventRaised -= PointerHoldItem;
            GameEvent.Instance.OnPointerFreeEvent.EventRaised -= PointerFreeItem;
        }

        private void PointerEnterItem()
        {
            ChangeToHoverState();
            if (_currentPointerState == PointerState.Hover)
            {
                _showItemInfo = LeanPool.Spawn(GameData.Instance.ShowItemInfoGo, UISocket);
                _showItemInfo.SetInfo(GameData.Instance.CurrentPointerItem);
                Debug.Log("PointerEnterItem");
            }
        }

        private void PointerExitItem()
        {
            if (_currentPointerState == PointerState.Hover)
            {
                LeanPool.Despawn(_showItemInfo);
                Debug.Log("PointerExitItem");
            }

            ExitHoverState();
        }

        private void PointerMoveItem()
        {
        }

        private void PointerHoldItem()
        {
            PointerExitItem();
            ChangeToHoldState();
        }

        private void PointerFreeItem()
        {
            ChangeToFreeState();
            _activeIcon.ResetPos();
        }

        private void Update()
        {
            switch (_currentPointerState)
            {
                case PointerState.Free:
                    break;
                case PointerState.Hover:
                    _showItemInfo.SetPos(GameData.Instance.MousePosition);
                    break;
                case PointerState.Hold:
                    _activeIcon.SetPos(GameData.Instance.MousePosition);
                    break;
            }
        }

        public void SetActiveIcon(ItemIcon icon)
        {
            _activeIcon = icon;
        }

        private void ChangeToHoverState()
        {
            if (_currentPointerState == PointerState.Free)
            {
                _currentPointerState = PointerState.Hover;
            }
        }

        private void ExitHoverState()
        {
            if (_currentPointerState == PointerState.Hover)
            {
                _currentPointerState = PointerState.Free;
            }
        }

        private void ChangeToHoldState()
        {
            if (_currentPointerState == PointerState.Free)
            {
                _currentPointerState = PointerState.Hold;
            }
        }

        private void ChangeToFreeState()
        {
            _currentPointerState = PointerState.Free;
        }
    }
}