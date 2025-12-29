using FSM.Runtime.Data;
using PlayerInput;
using UnityEngine;

namespace PlayerMovement.States.Playtime
{
    public class PlayerStateBase<T> : FSMState<T> where T : FSMStateData
    {
        protected readonly InputHandlerBase InputHandler;
        protected readonly PlayerMovementShared Movement;
    
        protected PlayerStateBase(InputHandlerBase inputHandler, PlayerMovementShared movementShared, T data) : base(data)
        {
            Movement = movementShared;
            InputHandler = inputHandler;
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            Debug.Log($"Current player state {GetType().Name}");
        }
    }
}