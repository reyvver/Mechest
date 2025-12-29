using FSM.Runtime.Core;
using PlayerInput;

namespace PlayerMovement.States.Playtime
{
    public class PlayerIdleState : PlayerStateBase<Data.PlayerIdleStateData>
    {
        public PlayerIdleState(InputHandlerBase inputHandler,
            PlayerMovementShared movementShared,
            Data.PlayerIdleStateData data) : base(inputHandler, movementShared, data)
        {
            
        }

        public override void OnEnter(FSMStateBase previous)
        {
            base.OnEnter(previous);
            Movement.CurrentSpeed = 0;
        }

        public override bool CanEnter() => !InputHandler.AnyMove;
    }
}