using System;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class SwitchBuildButton : MonoBehaviour
    {
        [SerializeField] private Animator SwitchItemAnimator;
        [SerializeField] private Transform PackSocket;
        [SerializeField] private Transform HammerSocket;
        private static readonly int IsCrop = Animator.StringToHash("IsCrop");
        private Animator SwitchIconAnimator { get; set; }
        private BuildState Current { get; set; }

        private enum BuildState
        {
            Crop,
            Building
        }

        private void Awake()
        {
            SwitchIconAnimator = GetComponent<Animator>();
        }

        private void Start()
        {
            Current = BuildState.Crop;
        }

        public void OnPerform()
        {
            GameData.Instance.ClosePlaceable();
            switch (Current)
            {
                case BuildState.Crop:
                    SetBuild();
                    break;
                case BuildState.Building:
                    SetCrop();
                    break;
            }
        }

        private void SetCrop()
        {
            SwitchIconAnimator.SetBool(IsCrop, true);
            SwitchItemAnimator.SetBool(IsCrop, true);
            Debug.Log("SetCrop");
            Current = BuildState.Crop;
        }

        private void SetBuild()
        {
            SwitchIconAnimator.SetBool(IsCrop, false);
            SwitchItemAnimator.SetBool(IsCrop, false);
            Debug.Log("SetBuild");
            Current = BuildState.Building;
        }
    }
}