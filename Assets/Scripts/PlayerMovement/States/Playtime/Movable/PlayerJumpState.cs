using DefaultNamespace;
using DefaultNamespace.Utils;
using FSM.Runtime.Core;
using PlayerInput;
using PlayerMovement.States.Data;
using UnityEngine;

namespace PlayerMovement.States.Playtime.Movable
{
    public class PlayerJumpState : PlayerMovableState<PlayerJumpStateData>
    {
        private bool _landed, _heightReached;
        private float _targetOy;
        
        public PlayerJumpState(InputHandlerBase inputHandler, PlayerMovementShared movementShared, 
            PlayerJumpStateData data) : base(inputHandler, movementShared, data)
        {
            
        }

        public override void OnEnter(FSMStateBase previous)
        {
            base.OnEnter(previous);
            _landed = false;
            _heightReached = false;
            _targetOy = Movement.Position.y + Data.Height;
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            if (_landed) return;
            ChangePosition();
            DoJump();
        }

        void DoJump()
        {
            var deltaTime = Time.deltaTime;
            Vector3 step = Vector3.zero;
            
            if (!_heightReached)
            {
                step += Movement.Up * (Data.UpSpeed * deltaTime);
                _heightReached = Movement.Position.y.ApproximatelyEqual(_targetOy);
            }
            else
            {
                step += -Movement.Up * (GlobalParameters.GravityModifier * deltaTime);
                _landed = Physics.Linecast(Movement.GlobalPosition, Movement.GlobalPosition - Movement.Up * Data.CheckDistance, ~0);
            }
            
            Movement.Position += step;
        }
 
        public override bool CanEnter()
        {
            return base.CanEnter() && InputHandler.Jump;
        }

        public override bool CanExit()
        {
            return base.CanExit() && _landed;
        }
    }
}