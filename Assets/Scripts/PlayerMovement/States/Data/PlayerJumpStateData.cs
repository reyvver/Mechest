using DefaultNamespace;
using FSM.Runtime.Data;
using UnityEngine;

namespace PlayerMovement.States.Data
{
    [CreateAssetMenu(fileName = nameof(PlayerJumpStateData), menuName = "PlayerMovement/" + nameof(PlayerJumpStateData))]
    public class PlayerJumpStateData : FSMStateData
    {
        [SerializeField] private float _height;
        [SerializeField] private float _checkDist;
        [SerializeField] private float _upSpeed;
        [SerializeField] private float _upAccel;
        
        public float Height => _height;
        public float CheckDistance => _checkDist;
        public float UpSpeed => _upSpeed * GlobalParameters.SpeedModifier;
        public float Acceleration => _upAccel * GlobalParameters.SpeedModifier;
    }
}