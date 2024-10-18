using System.Collections;
using DG.Tweening;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ShowSavingDataUI : MonoBehaviour
    {
        [SerializeField] private GameObject Socket;
        [SerializeField] private Image Icon;
        [SerializeField] private TextMeshProUGUI Text;
        private Color _iconColor;
        private Color _textColor;

        private void Start()
        {
            _iconColor = Icon.color;
            _iconColor.a = 0;
            _textColor = Text.color;
            _textColor.a = 0;
            Icon.color = _iconColor;
            Text.color = _textColor;
            Socket.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvent.Instance.OnGameSaving.EventRaised += OnGameSaving;
        }

        private void OnGameSaving()
        {
            StartCoroutine(FadeCoroutine());
        }

        IEnumerator FadeCoroutine()
        {
            Socket.SetActive(true);
            Icon.color = _iconColor;
            Text.color = _textColor;
            Icon.DOFade(1, 0.1f);
            Text.DOFade(1, 0.1f);
            yield return new WaitForSeconds(1);
            while (!GameData.Instance.SaveManager.IsSaveGameSucceed)
            {
                yield return new WaitForSeconds(0.1f);
            }

            Icon.DOFade(0, 1);
            Text.DOFade(0, 1);
            yield return new WaitForSeconds(2);
            Socket.SetActive(false);
        }

        private void OnDisable()
        {
            GameEvent.Instance.OnGameSaving.EventRaised -= OnGameSaving;
        }
    }
}