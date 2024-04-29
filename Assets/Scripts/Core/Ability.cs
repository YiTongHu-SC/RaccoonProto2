using Matrix;
using Raccoon;
using UnityEngine;

namespace Core
{
    public abstract class Ability : MonoBehaviour
    {
        [SerializeField] public int Order = 0;
        protected AbstractPawn Owner;
        protected PawnController Controller;
        protected InputManager InputManager;
        protected Vector2 InputVec;
        protected bool Permitted;
        public Vector2 CurrentInput { get; protected set; }

        public virtual void SetOwner(AbstractPawn owner)
        {
            Owner = owner;
        }

        public virtual void SetInputManager(InputManager newInputManager)
        {
            InputManager = newInputManager;
        }

        public virtual void InitAbility()
        {
            Controller = this.gameObject.GetComponent<PawnController>();
            Permitted = true;
        }

        public virtual void InternalHandleInput()
        {
            if (InputManager == null)
            {
                return;
            }

            InputVec.x = InputManager.PrimaryMovement.x;
            InputVec.y = InputManager.PrimaryMovement.y;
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