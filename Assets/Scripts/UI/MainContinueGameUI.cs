using Raccoon.Core;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class MainContinueGameUI : MonoBehaviour
    {
        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void Start()
        {
            _button.interactable = ES3.Load<bool>(RaccoonSaveData.HasSaveData, false);
        }
    }
}