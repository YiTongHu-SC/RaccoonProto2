using System;
using Raccoon.Core;
using UnityEngine;

namespace UI
{
    public class WorkUI : MonoBehaviour
    {
        [SerializeField] public Work WorkGameGo;

        private GameUI _gameUI;

        private void Awake()
        {
            _gameUI = GetComponentInParent<GameUI>();
        }

        public void Choose()
        {
            _gameUI.SetBuildingActive(this, true);
        }
    }
}