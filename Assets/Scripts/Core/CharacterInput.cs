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
        private FindPathComponent _findPathComponent;
        private Vector2 _target;
        public Vector2 WorkPos => CurrentPlaceable.CurrentCell.Coord.Position;
        public float TargetDistance => (_target - Owner.Position).magnitude;
        private bool IsOnFindWork { get; set; }
        public bool HasWork { get; private set; }
        public bool FindWork { get; private set; }
        public bool OnMove { get; private set; }
        private int PathIndex { get; set; }
        private HexCell CurrentCell { get; set; }

        private void Awake()
        {
            TryGetComponent(out _findPathComponent);
        }

        private void Start()
        {
            HasWork = false;
            FindWork = false;
            OnMove = false;
            IsOnFindWork = false;
        }

        // public bool TryFindWork()
        // {
        //     foreach (var coordWork in GameData.Instance.BuildingDataManager.Buildings)
        //     {
        //         if (coordWork.Value.IsHolding && coordWork.Value.CurrentPlaceable.WorkState == WorkState.Idle)
        //         {
        //             CurrentPlaceable = coordWork.Value.CurrentPlaceable;
        //             CurrentPlaceable.SetWorkState(WorkState.Process);
        //             CurrentPlaceable.SetInput(this);
        //             // InputWorkStatus = InputWorkStatus.FindWork;
        //             return true;
        //         }
        //     }
        //
        //     return false;
        // }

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
            FindWork = false;
            while (!FindWork)
            {
                FindWork = _findPathComponent.TryFindWorkPlace();

                yield return new WaitForSeconds(1);
            }

            PathIndex = _findPathComponent.Path.Count - 1;
            SetTarget(_findPathComponent.Path[PathIndex].CurrentCell.Coord.Position);
            OnMove = true;
            IsOnFindWork = false;
            HasWork = true;
            yield break;
        }

        public void PathMove()
        {
            if (!OnMove) return;
            // 更新目标地点
            if (TargetDistance < GameConfig.Instance.Epsilon)
            {
                if (PathIndex > 0)
                {
                    PathIndex -= 1;
                    SetTarget(_findPathComponent.Path[PathIndex].CurrentCell.Coord.Position);
                }
                else
                {
                    OnMove = false;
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
            HasWork = false;
        }
    }
}