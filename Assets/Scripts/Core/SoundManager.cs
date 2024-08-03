using System;
using FMODUnity;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    public enum SoundType
    {
        UI,
        Building,
        Crop,
        Error
    }

    public class SoundManager : MonoBehaviour
    {
        public StudioEventEmitter Main;
        public StudioEventEmitter Play;
        public StudioEventEmitter ClickUI;
        public StudioEventEmitter ClickUIBuilding;
        public StudioEventEmitter ClickUICrop;
        public StudioEventEmitter ClickUIError;
        public StudioEventEmitter Work;

        private void Awake()
        {
            GameData.Instance.SoundManager = this;
        }

        private void Start()
        {
            Main.Play();
            Play.Stop();
        }

        public enum BgType
        {
            Main,
            Play
        }

        private void OnEnable()
        {
            GameEvent.Instance.SoundEffectEvent.EventRaised += PlayUI;
            GameEvent.Instance.OnPlayPlaceEvent.EventRaised += PlayPlace;
            GameEvent.Instance.GameStartEvent.EventRaised += PlayBg;
        }

        private void OnDisable()
        {
            GameEvent.Instance.SoundEffectEvent.EventRaised -= PlayUI;
            GameEvent.Instance.OnPlayPlaceEvent.EventRaised -= PlayPlace;
            GameEvent.Instance.GameStartEvent.EventRaised -= PlayBg;
        }

        private void PlayUI(SoundType soundType)
        {
            switch (soundType)
            {
                case SoundType.UI:
                    ClickUI.Play();
                    break;
                case SoundType.Building:
                    ClickUIBuilding.Play();
                    break;
                case SoundType.Crop:
                    ClickUICrop.Play();
                    break;
                case SoundType.Error:
                    ClickUIError.Play();
                    break;
            }
        }

        public void PlayBg()
        {
            Main.Stop();
            Play.Play();
        }

        public void PlayPlace()
        {
            Debug.Log($"PlayPlace");
            var c = Random.Range(0, 4);
            Work.SetParameter("Place", c);
            Work.Play();
        }
    }
}