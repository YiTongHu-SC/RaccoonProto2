using System;
using FMODUnity;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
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

        public enum BgType
        {
            Main,
            Play
        }

        public enum UIType
        {
            UI,
            Building,
            Crop,
            Error
        }

        public void PlayBg(BgType bgType)
        {
            switch (bgType)
            {
                case BgType.Main:
                    Debug.Log($"PlayBg {bgType}");
                    Main.Play();
                    Play.Stop();
                    break;
                case BgType.Play:
                    Debug.Log($"PlayBg {bgType}");
                    Main.Stop();
                    Play.Play();
                    break;
            }
        }

        public void PlayClickUI(UIType uiType)
        {
            Debug.Log($"PlayClickUI {uiType}");
            switch (uiType)
            {
                case UIType.UI:
                    ClickUI.Play();
                    break;
                case UIType.Building:
                    ClickUIBuilding.Play();
                    break;
                case UIType.Crop:
                    ClickUICrop.Play();
                    break;
                case UIType.Error:
                    ClickUIError.Play();
                    break;
            }
        }

        public void PlayPlace()
        {
            Debug.Log($"PlayPlace");
            var c = 0;
            Work.SetParameter("Place", c);
            Work.Play();
        }

        public void PlayWork()
        {
            Debug.Log($"PlayWork");
            var c = Random.Range(1, 4);
            Work.SetParameter("Place", c);
            Work.Play();
        }
    }
}