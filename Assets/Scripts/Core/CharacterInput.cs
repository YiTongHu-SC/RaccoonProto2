using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum InputWorkStatus
    {
        None,
        FindWork,
        OnWork,
        WorkDone
    }

    public class CharacterInput : InputManager
    {
        private Vector2 _target;
        public Vector2 WorkPos => CurrentWork.CurrentCell.Center;
        public float TargetDistance => (_target - Owner.Position).magnitude;

        private void Awake()
        {
            InputWorkStatus = InputWorkStatus.None;
        }

        public bool TryFindWork()
        {
            foreach (var coordWork in GameData.Instance.GameCoord.CoordWorkDict)
            {
                foreach (var work in coordWork.Value)
                {
                    if (work.WorkState == WorkState.Idle)
                    {
                        CurrentWork = work;
                        CurrentWork.SetState(WorkState.Process);
                        CurrentWork.SetInput(this);
                        InputWorkStatus = InputWorkStatus.FindWork;
                        return true;
                    }
                }
            }

            return false;
        }

        public void SetTarget(Vector2 targetPos)
        {
            _target = targetPos;
        }

        public void UpdateMoveVec()
        {
            Move = _target - Owner.Position;
        }
    }
}