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
        public Vector2 WorkPos => CurrentPlaceable.CurrentCell.Coord.Position;
        public float TargetDistance => (_target - Owner.Position).magnitude;

        private void Awake()
        {
            InputWorkStatus = InputWorkStatus.None;
        }

        public bool TryFindWork()
        {
            foreach (var coordWork in GameData.Instance.BuildingDataManager.Buildings)
            {
                if (coordWork.Value.IsHolding && coordWork.Value.CurrentPlaceable.WorkState == WorkState.Idle)
                {
                    CurrentPlaceable = coordWork.Value.CurrentPlaceable;
                    CurrentPlaceable.SetWorkState(WorkState.Process);
                    CurrentPlaceable.SetInput(this);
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

        // 行为树调用
        public void SetIdle()
        {
            Move = Vector2.zero;
        }
    }
}