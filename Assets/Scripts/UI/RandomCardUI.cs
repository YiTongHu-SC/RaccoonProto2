using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    public class RandomCardUI : MonoBehaviour
    {
        [SerializeField] private GameObject Panel;
        [SerializeField] private GameObject CardSocket;

        private void Start()
        {
            Close();
        }

        public void TryGetCard()
        {
            Panel.SetActive(true);
        }

        public void Close()
        {
            Panel.SetActive(false);
        }

        public void ChooseItem()
        {
        }
    }
}