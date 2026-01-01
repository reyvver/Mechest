using DefaultNamespace.Utils;
using UnityEngine;

namespace PlayerMovement
{
    public class PlayerTransformAccess
    {
        private readonly Transform _playerTransform;
        
        private float _currentSpeed;
        public float CurrentSpeed
        {
            get => _currentSpeed;
            set
            {
                if (_currentSpeed.ApproximatelyEqual(value)) return;
                _currentSpeed = value;
            }
        }
        
        public Vector3 Position
        {
            get => _playerTransform.localPosition;
            set => _playerTransform.localPosition = value;
        }
        
        public Vector3 GlobalPosition => _playerTransform.position;
        
        public Vector3 Forward => _playerTransform.forward;
        public Vector3 Right => _playerTransform.right;
        public Vector3 Up => _playerTransform.up;

        public Vector3 Rotation
        {
            get => _playerTransform.eulerAngles;
            set => _playerTransform.eulerAngles = value;
        }   
        
        public PlayerTransformAccess(Transform playerTransform)
        {
            _playerTransform = playerTransform;
        }
    }
}