using System;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

namespace UI
{
    public class SettleUI : MonoBehaviour
    {
        [SerializeField] private GameObject Panel;
        [SerializeField] private TextMeshProUGUI TipText;

        private void Start()
        {
            Close();
        }

        private void Open()
        {
            Panel.SetActive(true);
            int rnd = Random.Range(0, GameConfig.Instance.Tips.Count);
            TipText.text = $"Tip:{GameConfig.Instance.Tips[rnd]}";
        }

        private void Close()
        {
            Panel.SetActive(false);
        }

        public void Continue()
        {
            // GameEvent.Instance.GameContinueEvent.RaiseEvent();
            Close();
        }

        private void OnEnable()
        {
            // GameEvent.Instance.GameSettleEvent.EventRaised += Open;
        }

        private void OnDisable()
        {
            // GameEvent.Instance.GameSettleEvent.EventRaised -= Open;
        }
    }
}