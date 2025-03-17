using Raccoon.Core;
using UnityEngine;

namespace Core.Input
{
    public enum InputMode
    {
        None,
        Player,
        Game
    }

    public class InputManager : MonoBehaviour
    {
        public bool IsWorkDone;
        public Vector2 Move;
        public bool MainTrigger;
        public bool IsArriveTarget;
        public bool IsFindTarget;
        public Placeable CurrentPlaceable { get; protected set; }
        public WorkState CurrentWorkState => CurrentPlaceable.WorkState;
        protected float TargetDistance => (TargetPos - Owner.Position).magnitude;
        public Pawn Owner { get; set; }
        protected Vector2 TargetPos;

        public void SetTargetPos(Vector2 targetPos)
        {
            TargetPos = targetPos;
            IsArriveTarget = TargetDistance < RaccoonMath.MoveEpsilon;
        }

        public virtual void ResetBehaviours()
        {
        }
    }
}