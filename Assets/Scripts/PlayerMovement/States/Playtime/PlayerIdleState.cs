using PlayerInput;
using UnityEngine;

namespace PlayerMovement.States.Playtime
{
    public class PlayerIdleState : PlayerStateBase<Data.PlayerIdleStateData>
    {
        public PlayerIdleState(InputHandlerBase inputHandler,
            PlayerMovementShared movementShared,
            Data.PlayerIdleStateData data) : base(inputHandler, movementShared, data)
        {
            
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            Debug.LogError("IDLE");
        }
    }
}