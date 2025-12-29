using System;
using PlayerInput;
using PlayerMovement.States.Data;

namespace PlayerMovement.States.Playtime.Movable
{
    public class PlayerMoveState : PlayerMovableState<PlayerMoveStateData>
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
        
        bool AnyKeyPressedAndHold() => InputHandler.AnyMove;

        public override bool CanEnter()
        {
            return base.CanEnter() && AnyKeyPressedAndHold();
        }
    }
}