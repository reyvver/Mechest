using FSM.Runtime.Core;
using FSM.Runtime.Data;
using PlayerInput;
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
                
                case Data.PlayerMoveStateData playerMoveStateData:
                    return new Playtime.PlayerMoveState(_inputHandler, _playerMovementShared, playerMoveStateData);
            }

            return new Playtime.PlayerIdleState(_inputHandler, _playerMovementShared, null);
        }
    }
}