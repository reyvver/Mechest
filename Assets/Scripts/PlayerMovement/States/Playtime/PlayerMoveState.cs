using System;
using PlayerInput;
using PlayerMovement.States.Data;
using UnityEngine;

namespace PlayerMovement.States.Playtime
{
    public class PlayerMoveState : PlayerStateBase<PlayerMoveStateData>
    {
        public PlayerMoveState(InputHandlerBase inputHandler, PlayerMovementShared playerMovementShared,
            PlayerMoveStateData data) : base(inputHandler, playerMovementShared, data)
        {
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            ChangeSpeed();
            ChangePosition();
        }

        void ChangeSpeed()
        {
            var newSpeed = Movement.CurrentSpeed + Data.Acceleration;
            newSpeed = Math.Clamp(newSpeed, 0, Data.MaxSpeed);
            Movement.CurrentSpeed = newSpeed;
        }

        void ChangePosition()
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
        
        bool AnyKeyPressedAndHold() => InputHandler.AnyMove;

        public override bool CanEnter()
        {
            return base.CanEnter() && AnyKeyPressedAndHold();
        }

        public override bool CanExit()
        {
            return base.CanExit() && !AnyKeyPressedAndHold();;
        }
    }
}