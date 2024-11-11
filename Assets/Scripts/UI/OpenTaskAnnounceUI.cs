using System;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class OpenTaskAnnounceUI : MonoBehaviour
    {
        private PanelSettingUI _panelSettingUI;
        private PlaceVFX _vfx;

        private void Awake()
        {
            _panelSettingUI = GetComponent<PanelSettingUI>();
        }

        private void OnEnable()
        {
            GameEvent.Instance.OnTaskOpenEvent.EventRaised += Open;
        }

        private void OnDisable()
        {
            GameEvent.Instance.OnTaskOpenEvent.EventRaised -= Open;
        }

        private void Open()
        {
            _panelSettingUI.Open();
            _vfx = GameData.Instance.SpawnVfxCelebrate(Vector2.zero);
        }

        public void Close()
        {
            _panelSettingUI.Close();
            _vfx.KillSelf();
        }
    }
}