using DefaultNamespace;
using FSM.Runtime.Data;
using UnityEngine;

namespace PlayerMovement.States.Data
{
    [CreateAssetMenu(fileName = nameof(PlayerMoveStateData), menuName = "PlayerMovement/" + nameof(PlayerMoveStateData))]
    public class PlayerMoveStateData : FSMStateData
    {
        [SerializeField] private float _maxSpeed; 
        [SerializeField] private float _acceleration;
    
        public float MaxSpeed => _maxSpeed * GlobalParameters.SpeedModifier;
        public float Acceleration => _acceleration * GlobalParameters.SpeedModifier;
    }
}