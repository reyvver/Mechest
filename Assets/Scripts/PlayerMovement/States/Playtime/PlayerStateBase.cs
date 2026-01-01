using FSM.Runtime.Data;
using PlayerInput;
using UnityEngine;

namespace PlayerMovement.States.Playtime
{
    public class PlayerStateBase<T> : FSMState<T> where T : FSMStateData
    {
        protected readonly InputHandlerBase InputHandler;
        protected readonly PlayerTransformAccess Transform;
    
        protected PlayerStateBase(InputHandlerBase inputHandler, PlayerTransformAccess transformAccess, T data) : base(data)
        {
            Transform = transformAccess;
            InputHandler = inputHandler;
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            Debug.Log($"Current player state {GetType().Name}");
        }
    }
}