using FSM.Runtime.Data;
using PlayerInput;
using UnityEngine;

namespace PlayerMovement.States.Playtime.Movable
{
    public class PlayerMovableState<T> : PlayerStateBase<T> where T : FSMStateData
    {
        protected PlayerMovableState(InputHandlerBase inputHandler,
            PlayerMovementShared movementShared, T data) : base(inputHandler, movementShared, data)
        {
        }

        protected void ChangePosition()
        {
            Vector3 step = Vector3.zero;
            var deltaTime = Time.deltaTime;
            
            if (InputHandler.MoveForward)
                step += Movement.Forward * (Movement.CurrentSpeed * deltaTime);   
            
            if (InputHandler.MoveBackwards)
                step -= Movement.Forward * (Movement.CurrentSpeed * deltaTime);   
            
            if (InputHandler.MoveRight)
                step += Movement.Right * (Movement.CurrentSpeed * deltaTime);   
            
            if (InputHandler.MoveLeft)
                step -= Movement.Right * (Movement.CurrentSpeed * deltaTime);   
            
            Movement.Position += step; 
        }
    }
}