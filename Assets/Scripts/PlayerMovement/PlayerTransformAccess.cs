using DefaultNamespace.Utils;
using UnityEngine;

namespace PlayerMovement
{
    public class PlayerTransformAccess
    {
        private readonly Transform _playerTransform, _bottomPoint;
        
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

        public Vector3 GlobalPosition
        {
            get => _playerTransform.position;
            set => _playerTransform.position = value;
        }
        
        public Vector3 Forward => _playerTransform.forward;
        public Vector3 Right => _playerTransform.right;
        public Vector3 Up => _playerTransform.up;
        public Vector3 BottomPoint => _bottomPoint.position;

        public Vector3 Rotation
        {
            get => _playerTransform.eulerAngles;
            set => _playerTransform.eulerAngles = value;
        }   
        
        public PlayerTransformAccess(Transform playerTransform, Transform bottomPoint)
        {
            _playerTransform = playerTransform;
            _bottomPoint = bottomPoint;
        }
    }
}