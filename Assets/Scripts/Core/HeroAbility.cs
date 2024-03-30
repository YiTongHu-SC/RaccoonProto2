using Matrix;
using Raccoon;
using UnityEngine;

namespace Core
{
    public abstract class HeroAbility : MonoBehaviour
    {
        protected Hero Owner;
        protected PawnController Controller;
        private InputManager _inputManager;
        protected Vector2 InputVec;
        public Vector2 CurrentInput { get; protected set; }

        public virtual void SetOwner(Hero owner)
        {
            Owner = owner;
        }

        public virtual void SetInputManager(InputManager newInputManager)
        {
            _inputManager = newInputManager;
        }

        public virtual void Initialization()
        {
            Controller = this.gameObject.GetComponent<PawnController>();
        }

        public virtual void InternalHandleInput()
        {
            if (_inputManager == null)
            {
                return;
            }

            InputVec.x = _inputManager.PrimaryMovement.x;
            InputVec.y = _inputManager.PrimaryMovement.y;
            CurrentInput = InputVec;
            HandleInput();
        }

        public virtual void ResetInput()
        {
            InputVec = Vector2.zero;
        }

        protected virtual void HandleInput()
        {
        }

        public virtual void ProcessAbility()
        {
        }

        public virtual void FixedProcessAbility()
        {
        }
    }
}