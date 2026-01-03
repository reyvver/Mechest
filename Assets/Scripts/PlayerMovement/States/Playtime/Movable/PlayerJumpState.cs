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
        
        public PlayerJumpState(InputHandlerBase inputHandler, PlayerTransformAccess transformAccess, 
            PlayerJumpStateData data) : base(inputHandler, transformAccess, data)
        {
            
        }

        public override void OnEnter(FSMStateBase previous)
        {
            base.OnEnter(previous);
            _landed = false;
            _heightReached = false;
            _targetOy = Transform.Position.y + Data.Height;
        }

        public override void OnFixedUpdate()
        {
            base.OnFixedUpdate();
            if (_landed) return;
            ChangePosition();
            DoJump();
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
         
        }

        void DoJump()
        {
            var deltaTime = Time.deltaTime;
            Vector3 step = Vector3.zero;
            
            if (!_heightReached)
            {
                step += Transform.Up * (Data.UpSpeed * deltaTime);
                _heightReached = Transform.Position.y.ApproximatelyEqual(_targetOy);
            }
            else
            {
                step += -Transform.Up * (GlobalParameters.GravityModifier * deltaTime);
                _landed = Physics.Linecast(Transform.GlobalPosition, Transform.GlobalPosition - Transform.Up * Data.CheckDistance, ~0);
            }
            
            Transform.Position += step;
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