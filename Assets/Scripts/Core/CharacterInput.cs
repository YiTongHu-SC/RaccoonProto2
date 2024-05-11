using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class CharacterInput : InputManager
    {
        private Vector2 _target;
        public float TargetDistance => (_target - Owner.Position).magnitude;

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