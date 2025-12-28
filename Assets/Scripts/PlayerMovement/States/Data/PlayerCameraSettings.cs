using UnityEngine;

namespace PlayerMovement.States.Data
{
    [CreateAssetMenu(fileName = nameof(PlayerCameraSettings), menuName = "PlayerMovement/" + nameof(PlayerCameraSettings))]
    public class PlayerCameraSettings : ScriptableObject
    {
        [field: SerializeField] public float Sensitivity { get; set; } = 5f;
        [field: SerializeField] public float MinPitch { get; set; } = -80f;
        [field: SerializeField] public float MaxPitch { get; set; } = 80f;
    }
}