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
        private bool IsOnFindWork { get; set; }
        public bool HasTarget { get; set; }
        public bool FindTarget { get; private set; }
        public bool ArriveTarget { get; set; }
        private int PathIndex { get; set; }
        private HexCell CurrentCell { get; set; }
        public bool IsTired => _characterOwner.IsTired;

        private void Awake()
        {
            TryGetComponent(out _characterOwner);
            TryGetComponent(out _findPathComponent);
        }

        private void Start()
        {
            HasTarget = false;
            FindTarget = false;
            ArriveTarget = false;
            IsOnFindWork = false;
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

        public void TryFindWork()
        {
            if (!IsOnFindWork)
            {
                IsOnFindWork = true;
                StartCoroutine(FindingPath());
            }
        }

        IEnumerator FindingPath()
        {
            FindTarget = false;
            while (!FindTarget)
            {
                FindTarget = _findPathComponent.TryFindTargetPlace();

                yield return new WaitForSeconds(1);
            }

            PathIndex = _findPathComponent.Path.Count - 1;
            SetTarget(_findPathComponent.Path[PathIndex].CurrentCell.Coord.Position);
            ArriveTarget = false;
            IsOnFindWork = false;
            HasTarget = true;
            yield break;
        }

        public void PathMove()
        {
            if (ArriveTarget) return;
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
                    ArriveTarget = true;
                    CurrentCell = _findPathComponent.Path[PathIndex].CurrentCell;
                    SetIdle();
                    return;
                }
            }

            UpdateMoveVec();
        }

        public void DoWork()
        {
            if (GameData.Instance.BuildingDataManager.TryGetWork(CurrentCell, out Placeable placeable))
            {
                if (placeable.WorkState != WorkState.Done)
                {
                    Work = true;
                    return;
                }
            }

            Work = false;
            HasTarget = false;
        }
    }
}