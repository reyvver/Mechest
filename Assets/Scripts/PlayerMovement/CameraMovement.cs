using PlayerInput;
using PlayerMovement.States.Data;
using UnityEngine;

namespace PlayerMovement
{
    public class CameraMovement //TODO сделать чисто в playtime scp[e
    {
        private readonly InputHandlerBase _inputHandler;
        private readonly PlayerCameraSettings _cameraSettings;
        private readonly PlayerMovementShared _playerMovementShared;
        private readonly Transform _cameraTransform;
        
        private float _cameraYaw, _cameraPitch;

        public CameraMovement(InputHandlerBase inputHandlerBase, PlayerCameraSettings settings, 
            Transform cameraTransform, PlayerMovementShared playerMovementShared)
        {
            _inputHandler = inputHandlerBase;
            _cameraSettings = settings;
            _cameraTransform = cameraTransform;
            _playerMovementShared = playerMovementShared;
        }
        
        void RotateCamera()
        {
            _cameraYaw += _inputHandler.CameraPointer.x * _cameraSettings.Sensitivity;
            _cameraPitch -= _inputHandler.CameraPointer.y * _cameraSettings.Sensitivity;  
            _cameraPitch = Mathf.Clamp(_cameraPitch, _cameraSettings.MinPitch, _cameraSettings.MaxPitch);
            _playerMovementShared.Rotation = new Vector3(0f, _cameraYaw, 0f);
           _cameraTransform.localRotation = Quaternion.Euler(_cameraPitch, 0 , 0f);

        }

        public void Update()
        {
            RotateCamera();
        }
    }
}