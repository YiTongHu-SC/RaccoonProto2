using Matrix;
using Raccoon;
using UnityEngine;

namespace Core
{
    public abstract class HeroAbility : MonoBehaviour
    {
        protected PawnController Controller;
        private InputManager _inputManager;
        protected float HorizontalInput;
        protected float VerticalInput;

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

            HorizontalInput = _inputManager.PrimaryMovement.x;
            VerticalInput = _inputManager.PrimaryMovement.y;
            HandleInput();
        }

        public virtual void ResetInput()
        {
            HorizontalInput = 0f;
            VerticalInput = 0f;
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