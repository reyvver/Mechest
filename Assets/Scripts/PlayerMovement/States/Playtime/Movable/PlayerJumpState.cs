using System;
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
        private float _targetOy, _jumpSpeed;
        
        public PlayerJumpState(InputHandlerBase inputHandler, PlayerTransformAccess transformAccess, 
            PlayerJumpStateData data) : base(inputHandler, transformAccess, data)
        {
            
        }

        public override void OnEnter(FSMStateBase previous)
        {
            base.OnEnter(previous);
            _landed = false;
            _jumpSpeed = 0;
            _heightReached = false;
            _targetOy = Transform.Position.y + Data.Height;
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            if (_landed) return;
            ChangePosition();
            ChangeJumpSpeed();
            DoJump();
        }
        
        void ChangeJumpSpeed()
        {
            if (_heightReached)
            {
                _jumpSpeed = GlobalParameters.GravityModifier;
                return;     
            }
            
            var newSpeed = _jumpSpeed + Data.Acceleration;
            _jumpSpeed = Math.Clamp(newSpeed, 0, Data.UpSpeed);
        }

        void DoJump()
        {
            var movementSign = _heightReached ? -1f : 1; 
            var step = Transform.Up * (_jumpSpeed * movementSign *  Time.deltaTime);
            Transform.Position += step;

            if (!_heightReached)
            {
                _heightReached = Transform.Position.y.ApproximatelyEqualOrMore(_targetOy);
            }
            else
            {
                _landed = Physics.Linecast(Transform.BottomPoint,
                    Transform.BottomPoint - Transform.Up * Data.CheckDistance, 
                    out var hit,
                    ~0);
                
                if (_landed) // snap to hit point
                {
                    var diff = hit.point - Transform.BottomPoint;
                    Transform.GlobalPosition += diff;
                }
            }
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