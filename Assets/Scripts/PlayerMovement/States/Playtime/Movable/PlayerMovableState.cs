using FSM.Runtime.Data;
using PlayerInput;
using UnityEngine;

namespace PlayerMovement.States.Playtime.Movable
{
    public class PlayerMovableState<T> : PlayerStateBase<T> where T : FSMStateData
    {
        protected PlayerMovableState(InputHandlerBase inputHandler,
            PlayerTransformAccess transformAccess, T data) : base(inputHandler, transformAccess, data)
        {
        }

        protected void ChangePosition()
        {
            Vector3 step = Vector3.zero;
            var deltaTime = Time.deltaTime;
            
            if (InputHandler.MoveForward)
                step += Transform.Forward * (Transform.CurrentSpeed * deltaTime);   
            
            if (InputHandler.MoveBackwards)
                step -= Transform.Forward * (Transform.CurrentSpeed * deltaTime);   
            
            if (InputHandler.MoveRight)
                step += Transform.Right * (Transform.CurrentSpeed * deltaTime);   
            
            if (InputHandler.MoveLeft)
                step -= Transform.Right * (Transform.CurrentSpeed * deltaTime);   
            
            Transform.Position += step; 
        }
    }
}