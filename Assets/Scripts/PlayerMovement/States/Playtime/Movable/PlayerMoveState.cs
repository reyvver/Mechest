using System;
using PlayerInput;
using PlayerMovement.States.Data;

namespace PlayerMovement.States.Playtime.Movable
{
    public class PlayerMoveState : PlayerMovableState<PlayerMoveStateData>
    {
        public PlayerMoveState(InputHandlerBase inputHandler, PlayerTransformAccess playerTransformAccess,
            PlayerMoveStateData data) : base(inputHandler, playerTransformAccess, data)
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
            var newSpeed = Transform.CurrentSpeed + Data.Acceleration;
            newSpeed = Math.Clamp(newSpeed, 0, Data.MaxSpeed);
            Transform.CurrentSpeed = newSpeed;
        }
        
        bool AnyKeyPressedAndHold() => InputHandler.AnyMove;

        public override bool CanEnter()
        {
            return base.CanEnter() && AnyKeyPressedAndHold();
        }
    }
}