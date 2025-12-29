using UnityEngine;
using VContainer.Unity;

namespace PlayerInput
{
    public abstract class InputHandlerBase : ITickable
    {
        public Vector2 CameraPointer { get; protected set; } = Vector2.zero;
        public bool MoveForward { get; protected set; }
        public bool MoveLeft { get; protected set; }
        public bool MoveRight { get; protected set; }
        public bool MoveBackwards { get; protected set; }
        public bool Sprint { get; protected set; }
        public bool Jump { get; protected set; }
        
        public bool AnyMove => MoveForward || MoveLeft || MoveRight || MoveBackwards;
        
        public void Tick()
        {
            HandleMovement();
            HandleCameraRotation();
        }
        
        protected abstract void HandleMovement();
        protected abstract void HandleCameraRotation();
    }
}