using FSM.Runtime.Core;
using PlayerInput;

namespace PlayerMovement.States.Playtime
{
    public class PlayerIdleState : PlayerStateBase<Data.PlayerIdleStateData>
    {
        public PlayerIdleState(InputHandlerBase inputHandler,
            PlayerTransformAccess transformAccess,
            Data.PlayerIdleStateData data) : base(inputHandler, transformAccess, data)
        {
            
        }

        public override void OnEnter(FSMStateBase previous)
        {
            base.OnEnter(previous);
            Transform.CurrentSpeed = 0;
        }

        public override bool CanEnter() => !InputHandler.AnyMove;
    }
}