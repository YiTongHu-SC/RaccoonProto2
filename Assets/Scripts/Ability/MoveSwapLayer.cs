using UnityEngine;
using UnityEngine.Rendering;

namespace Raccoon.Ability
{
    [RequireComponent(typeof(MoveComponent))]
    public class MoveSwapLayer : PawnComponent
    {
        [SerializeField] private SortingGroup PawnSortingGroup;
        public int SortingOrderIdle;
        public int SortingOrderMove;
        private MoveComponent _moveComponent;
        private MoveState _lastState;

        protected override void Awake()
        {
            base.Awake();
            _moveComponent = GetComponent<MoveComponent>();
        }

        public override void Init()
        {
            base.Init();
            _lastState = _moveComponent.CurrentMoveState;
        }

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);
            if (_lastState == _moveComponent.CurrentMoveState) return;
            _lastState = _moveComponent.CurrentMoveState;
            PawnSortingGroup.sortingOrder = _lastState switch
            {
                MoveState.Idle => SortingOrderIdle,
                MoveState.Move => SortingOrderMove,
                _ => PawnSortingGroup.sortingLayerID
            };
        }
    }
}