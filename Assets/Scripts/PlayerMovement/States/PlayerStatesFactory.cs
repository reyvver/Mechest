using FSM.Runtime.Core;
using FSM.Runtime.Data;
using PlayerInput;
using PlayerMovement.States.Playtime.Movable;
using VContainer;

namespace PlayerMovement.States
{
    public class PlayerStatesFactory : IFSMStatesResolver
    {
        private readonly IObjectResolver _objectResolver;
        private readonly PlayerMovementShared _playerMovementShared;
        private readonly InputHandlerBase _inputHandler;

        public PlayerStatesFactory(PlayerMovementShared playerMovementShared, IObjectResolver objectResolver)
        {
            _playerMovementShared = playerMovementShared;
            _inputHandler = objectResolver.Resolve<InputHandlerBase>();
            _objectResolver = objectResolver;
            _objectResolver.Resolve<InputHandlerBase>();
        }
        
        public FSMStateBase ResolveState(FSMStateData data)
        {
            switch (data)
            {
                case Data.PlayerIdleStateData playerIdleState:
                    return new Playtime.PlayerIdleState(_inputHandler, _playerMovementShared, playerIdleState);
                
                case Data.PlayerSprintStateData playerSprintStateData:
                    return new PlayerSprintState(_inputHandler, _playerMovementShared, playerSprintStateData);    
                
                case Data.PlayerMoveStateData playerMoveStateData:
                    return new PlayerMoveState(_inputHandler, _playerMovementShared, playerMoveStateData);   
                
                case Data.PlayerJumpStateData playerJumpStateData:
                    return new PlayerJumpState(_inputHandler, _playerMovementShared, playerJumpStateData);
            }

            return new Playtime.PlayerIdleState(_inputHandler, _playerMovementShared, null);
        }
    }
}