using System.Collections;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class OverlayLoadingUI : MonoBehaviour
    {
        [SerializeField] private GameObject Socket;
        [SerializeField] private LoadingShowTip LoadingShowTip;

        private void Start()
        {
            Close();
        }

        private void SetPanelActive(bool enable)
        {
            Socket.SetActive(enable);
        }

        private void OnEnable()
        {
            GameEvent.Instance.OnEnterMainEvent.EventRaised += Close;
            GameEvent.Instance.OnEnterLoadingEvent.EventRaised += Open;
            GameEvent.Instance.OnPlayStartEvent.EventRaised += Close;
        }

        private void OnDisable()
        {
            GameEvent.Instance.OnEnterMainEvent.EventRaised -= Close;
            GameEvent.Instance.OnEnterLoadingEvent.EventRaised -= Open;
            GameEvent.Instance.OnPlayStartEvent.EventRaised -= Close;
        }

        private void Close()
        {
            SetPanelActive(false);
        }

        private void Open()
        {
            StartCoroutine(OpenDelay(0.8f));
        }

        IEnumerator OpenDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            SetPanelActive(true);
            var index = Random.Range(0, GameConfig.Instance.Tips.Count);
            LoadingShowTip.ShowTip(GameConfig.Instance.Tips[index]);
        }
    }
}