using System;
using UnityEngine;

namespace UI
{
    public class SwitchBuildButton : MonoBehaviour
    {
        [SerializeField] private Animator SwitchItemAnimator;
        [SerializeField] private Transform PackSocket;
        [SerializeField] private Transform HammerSocket;
        private static readonly int Crop = Animator.StringToHash("Crop");
        private static readonly int Build = Animator.StringToHash("Build");
        private Animator SwitchAnimator { get; set; }
        private BuildState Current { get; set; }

        private enum BuildState
        {
            Crop,
            Building
        }

        private void Awake()
        {
            SwitchAnimator = GetComponentInChildren<Animator>();
        }

        private void Start()
        {
            Current = BuildState.Crop;
        }

        public void OnPerform()
        {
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
            SwitchAnimator.SetTrigger(Crop);
            SwitchItemAnimator.SetTrigger(Crop);
            Debug.Log("SetCrop");
            Current = BuildState.Crop;
        }

        private void SetBuild()
        {
            SwitchAnimator.SetTrigger(Build);
            SwitchItemAnimator.SetTrigger(Build);
            Debug.Log("SetBuild");
            Current = BuildState.Building;
        }
    }
}