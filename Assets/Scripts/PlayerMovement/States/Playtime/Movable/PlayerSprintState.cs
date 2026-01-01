using PlayerInput;
using PlayerMovement.States.Data;

namespace PlayerMovement.States.Playtime.Movable
{
    public class PlayerSprintState : PlayerMoveState
    {
        public PlayerSprintState(InputHandlerBase inputHandler,
            PlayerTransformAccess playerTransformAccess,
            PlayerMoveStateData data) : base(inputHandler, playerTransformAccess, data)
        {
        }

        public override bool CanEnter()
        {
            return base.CanEnter() && InputHandler.Sprint;
        }

        public override bool CanExit()
        {
            return base.CanExit() && !InputHandler.Sprint;
        }
    }
}