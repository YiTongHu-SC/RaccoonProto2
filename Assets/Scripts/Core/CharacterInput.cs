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
        public Vector2 WorkPos => CurrentWork.CurrentCell.Coordinates.Position;
        public float TargetDistance => (_target - Owner.Position).magnitude;

        private void Awake()
        {
            InputWorkStatus = InputWorkStatus.None;
        }

        public bool TryFindWork()
        {
            foreach (var coordWork in GameData.Instance.GridWorkManager.CellWorks)
            {
                if (coordWork.Value.HasWork && coordWork.Value.CurrentWork.WorkState == WorkState.Idle)
                {
                    CurrentWork = coordWork.Value.CurrentWork;
                    CurrentWork.SetState(WorkState.Process);
                    CurrentWork.SetInput(this);
                    InputWorkStatus = InputWorkStatus.FindWork;
                    return true;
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