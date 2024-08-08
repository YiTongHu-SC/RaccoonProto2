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
        public bool IsFindTarget;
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

        private void UpdateMoveVec()
        {
            Move = TargetPos - Owner.Position;
        }

        private void SetCharacterStand()
        {
            // Debug.Log("SetCharacterStand");
            Move = Vector2.zero;
        }

        public void TryFindWork()
        {
            IsFindTarget = _findPathComponent.TryFindTargetPlace();
            if (IsFindTarget)
            {
                PathIndex = _findPathComponent.Path.Count - 1;
                SetTargetPos(_findPathComponent.Path[PathIndex].CurrentCell.Coord.Position);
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
                    SetTargetPos(_findPathComponent.Path[PathIndex].CurrentCell.Coord.Position);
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
            Work = false;
            IsFindTarget = false;
            IsArriveTarget = false;
            IsWorkDone = false;
            IsAllWorkDone = false;
        }

        public bool TryFindCropGlobal()
        {
            foreach (var pawn in GameData.Instance.Pawns)
            {
                if (pawn is Crop crop)
                {
                    if (!crop.IsDead)
                    {
                        SetTargetPos(crop.OffsetPos);
                        return true;
                    }
                }
            }

            return false;
        }

        public void LinearMove()
        {
            // Debug.Log("LinearMove");
            // if (IsArriveTarget) return;
            if (TargetDistance < RaccoonMath.MoveEpsilon)
            {
                // Debug.Log("IsArriveTarget");
                IsArriveTarget = true;
                SetCharacterStand();
            }
            else
            {
                IsArriveTarget = false;
                UpdateMoveVec();
            }
        }
    }
}