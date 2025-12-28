using UnityEngine;

namespace PlayerInput
{
    public class KeyboardMouseInputHandler : InputHandlerBase
    {
        protected override void HandleMovement()
        {
            MoveForward = Input.GetKey(KeyCode.W);
            MoveRight = Input.GetKey(KeyCode.D);
            MoveLeft = Input.GetKey(KeyCode.A);
            MoveBackwards = Input.GetKey(KeyCode.S);
        }

        protected override void HandleCameraRotation()
        {
            CameraPointer = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        }
    }
}