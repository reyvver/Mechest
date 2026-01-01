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
        private readonly PlayerTransformAccess _playerTransformAccess;
        private readonly InputHandlerBase _inputHandler;

        public PlayerStatesFactory(PlayerTransformAccess playerTransformAccess, IObjectResolver objectResolver)
        {
            _playerTransformAccess = playerTransformAccess;
            _inputHandler = objectResolver.Resolve<InputHandlerBase>();
            _objectResolver = objectResolver;
            _objectResolver.Resolve<InputHandlerBase>();
        }
        
        public FSMStateBase ResolveState(FSMStateData data)
        {
            switch (data)
            {
                case Data.PlayerIdleStateData playerIdleState:
                    return new Playtime.PlayerIdleState(_inputHandler, _playerTransformAccess, playerIdleState);
                
                case Data.PlayerSprintStateData playerSprintStateData:
                    return new PlayerSprintState(_inputHandler, _playerTransformAccess, playerSprintStateData);    
                
                case Data.PlayerMoveStateData playerMoveStateData:
                    return new PlayerMoveState(_inputHandler, _playerTransformAccess, playerMoveStateData);   
                
                case Data.PlayerJumpStateData playerJumpStateData:
                    return new PlayerJumpState(_inputHandler, _playerTransformAccess, playerJumpStateData);
            }

            return new Playtime.PlayerIdleState(_inputHandler, _playerTransformAccess, null);
        }
    }
}