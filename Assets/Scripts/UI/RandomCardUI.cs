using System;
using System.Collections.Generic;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class RandomCardUI : MonoBehaviour
    {
        [SerializeField] private GameObject Panel;
        [SerializeField] private GameObject CardSocket;
        private GameUI _gameUI;

        private void Awake()
        {
            _gameUI = GetComponentInParent<GameUI>();
        }

        private void Start()
        {
            Close();
        }

        public void TryGetCard()
        {
            Panel.SetActive(true);
            AddCards();
        }

        public void Close()
        {
            Panel.SetActive(false);
        }

        private void AddCards()
        {
            for (int i = 0; i < 3; i++)
            {
                var card = LeanPool.Spawn(GameData.Instance.CardUIPrefab, CardSocket.transform, false);
                card.SetItem(GameData.Instance.ItemDataManager.BuildingIDs[i]);
                card.SetGameUI(_gameUI);
                card.SetOwner(this);
            }
        }
    }
}