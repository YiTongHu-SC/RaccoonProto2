using System;
using System.Collections;
using System.Linq;
using Matrix.Tools;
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
        private IFindPathChecker _pathChecker;
        public bool CanFindWork;
        private int PathIndex;
        private HexCell _currentCell;
        public bool IsTired => _characterOwner.IsTired;
        public bool IsOutHome => _characterOwner.IsOutHome;
        private Pawn _currentCrop;

        public bool IsActive
        {
            get => _characterOwner.IsBaseActive & _characterOwner.IsDayActive & _characterOwner.IsRainActive;
            set => _characterOwner.IsBaseActive = value;
        }

        public bool IsOnRest => _characterOwner.IsOnRest;

        private void Awake()
        {
            TryGetComponent(out _characterOwner);
            TryGetComponent(out _findPathComponent);
            _pathChecker = GetComponent<IFindPathChecker>();
        }

        private void Start()
        {
            ResetBehaviours();
        }

        private void UpdateMoveVec()
        {
            Move = TargetPos - Owner.Position;
        }

        public void SetCharacterStand()
        {
            // Debug.Log("SetCharacterStand");
            Move = Vector2.zero;
        }

        public void TryFindTarget()
        {
            IsFindTarget = _findPathComponent.TryFindTargetPlace();
            if (IsFindTarget)
            {
                PathIndex = _findPathComponent.Path.Count - 1;
                SetTargetPos(_findPathComponent.Path[PathIndex].CurrentCell.Coord.Position);
                IsArriveTarget = false;
                IsWorkDone = false;
            }

            if (_findPathComponent.FindType == FindType.FindWork)
            {
                CanFindWork = IsFindTarget;
            }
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
                    MainTrigger = true;
                    return;
                }
            }

            ResetBehaviours();
        }

        public override void ResetBehaviours()
        {
            MainTrigger = false;
            IsFindTarget = false;
            IsArriveTarget = false;
            IsWorkDone = false;
            CanFindWork = true;
            _currentCrop = null;
        }

        public bool TryFindCropGlobal()
        {
            if (TryFindCrop())
            {
                SetTargetPos(_currentCrop.OffsetPos);
                return true;
            }

            return false;
        }

        private bool TryFindCrop()
        {
            if (_currentCrop && !_currentCrop.IsDead)
            {
                return true;
            }

            var crops = GameData.Instance.Pawns.Where((pawn => pawn is Crop && !pawn.IsDead)).ToList();
            crops.Shuffle();
            if (crops.Count > 0)
            {
                _currentCrop = crops[0];
                return true;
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

        public void UpdateTargetState()
        {
            IsFindTarget = _pathChecker.UpdateTargetState();
        }
    }
}