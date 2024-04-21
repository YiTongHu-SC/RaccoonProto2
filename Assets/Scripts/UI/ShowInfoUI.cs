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
        private PointerState _pointerState;

        public enum PointerState
        {
            Free,
            Hover,
            Hold
        }

        private void Start()
        {
            _pointerState = PointerState.Free;
        }

        private void OnEnable()
        {
            GameEvent.Instance.OnPointerEnterEvent.EventRaised += PointerEnterItem;
            GameEvent.Instance.OnPointerExitEvent.EventRaised += PointerExitItem;
            GameEvent.Instance.OnPointerMoveEvent.EventRaised += PointerMoveItem;
        }

        private void OnDisable()
        {
            GameEvent.Instance.OnPointerEnterEvent.EventRaised -= PointerEnterItem;
            GameEvent.Instance.OnPointerExitEvent.EventRaised -= PointerExitItem;
            GameEvent.Instance.OnPointerMoveEvent.EventRaised -= PointerMoveItem;
        }

        private void PointerEnterItem()
        {
            _pointerState = PointerState.Hover;
            _showItemInfo = LeanPool.Spawn(GameData.Instance.ShowItemInfoGo, UISocket);
            _showItemInfo.SetInfo(GameData.Instance.CurrentPointerItem);
            Debug.Log("PointerEnterItem");
        }

        private void PointerExitItem()
        {
            _pointerState = PointerState.Free;
            LeanPool.Despawn(_showItemInfo);
            Debug.Log("PointerExitItem");
        }

        private void PointerMoveItem()
        {
        }

        private void Update()
        {
            switch (_pointerState)
            {
                case PointerState.Free:
                    break;
                case PointerState.Hover:
                    _showItemInfo.SetPos(GameData.Instance.MousePosition);
                    break;
            }
        }
    }
}