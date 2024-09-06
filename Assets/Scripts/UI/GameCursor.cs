using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public enum PointerStatus
    {
        Pointer = 0,
        Plant = 1,
        Grow = 2,
        Harvest = 3,
        Build = 4,
        Check = 5,
        Delete = 6
    }

    public class GameCursor : MonoBehaviour
    {
        private Animator _cursorAnimator;
        private PointerStatus PointerStatus { get; set; }
        private static readonly int PointerNum = Animator.StringToHash("PointerNum");
        private static readonly int PressOn = Animator.StringToHash("Press_On");

        private void Awake()
        {
            _cursorAnimator = GetComponent<Animator>();
        }

        private void Start()
        {
            SetStatus(PointerStatus.Pointer);
            GameData.Instance.GamePlayerInput.SetGameCursor(this);
        }

        public void SetStatus(PointerStatus pointerStatus)
        {
            PointerStatus = pointerStatus;
            _cursorAnimator.SetInteger(PointerNum, (int)PointerStatus);
        }

        public void UpdatePosition(Vector2 pos)
        {
            transform.position = pos;
        }

        public void SetPress(bool enable)
        {
            _cursorAnimator.SetBool(PressOn, enable);
        }
    }
}