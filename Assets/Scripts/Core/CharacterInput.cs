using System;
using System.Collections;
using Raccoon.Ability;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class CharacterInput : InputManager
    {
        private Character _characterOwner;
        private FindPathComponent _findPathComponent;
        private Vector2 _target;
        public Vector2 WorkPos => CurrentPlaceable.CurrentCell.Coord.Position;
        public float TargetDistance => (_target - Owner.Position).magnitude;
        public bool IsFindTarget;
        public bool IsArriveTarget;
        public bool IsWorkDone;
        public bool IsAllWorkDone;
        private int PathIndex;
        private HexCell _currentCell;
        public bool IsTired => _characterOwner.IsTired;
        public bool IsActive => _characterOwner.IsActive;
        public bool IsOnRest => _characterOwner.IsOnRest;

        private void Awake()
        {
            TryGetComponent(out _characterOwner);
            TryGetComponent(out _findPathComponent);
        }

        private void Start()
        {
            ResetBehaviours();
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
        public void SetCharacterStand()
        {
            Move = Vector2.zero;
        }

        public void TryFindWork()
        {
            IsFindTarget = _findPathComponent.TryFindTargetPlace();
            if (IsFindTarget)
            {
                PathIndex = _findPathComponent.Path.Count - 1;
                SetTarget(_findPathComponent.Path[PathIndex].CurrentCell.Coord.Position);
                IsArriveTarget = false;
                IsWorkDone = false;
            }

            IsAllWorkDone = _findPathComponent.FindType == FindType.FindWork && !IsFindTarget;
        }

        public void PathMove()
        {
            if (IsArriveTarget) return;
            // 更新目标地点
            if (TargetDistance < RaccoonMath.MoveEpsilon)
            {
                if (PathIndex > 0)
                {
                    PathIndex -= 1;
                    SetTarget(_findPathComponent.Path[PathIndex].CurrentCell.Coord.Position);
                }
                else
                {
                    IsArriveTarget = true;
                    _currentCell = _findPathComponent.Path[PathIndex].CurrentCell;
                    SetCharacterStand();
                    return;
                }
            }

            UpdateMoveVec();
        }

        public void DoWork()
        {
            if (GameData.Instance.BuildingDataManager.TryGetWork(_currentCell, out Placeable placeable))
            {
                if (placeable.WorkState != WorkState.Done)
                {
                    Work = true;
                    return;
                }
            }

            Work = false;
            ResetBehaviours();
        }

        public void ResetBehaviours()
        {
            IsFindTarget = false;
            IsArriveTarget = false;
            IsWorkDone = true;
            IsAllWorkDone = false;
        }

        private void Update()
        {
            // throw new NotImplementedException();
        }
    }
}