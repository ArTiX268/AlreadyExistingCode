using UnityEngine;
using UnityEngine.InputSystem;

namespace ArTiX.SoulsLike.Player
{
    [CreateAssetMenu(fileName = "PlayerDataSO", menuName = "Scriptable Objects/PlayerDataSO")]
    public class PlayerDataSO : ScriptableObject
    {
        [SerializeField] private LayerMask environmentLayer;

        public LayerMask EnvironmentLayer => environmentLayer;

        [Header("Input")]
        [SerializeField] private InputActionReference moveInput;
        [SerializeField] private InputActionReference jumpInput;

        public InputAction MoveInput
        {
            get
            {
                moveInput.action.Enable();
                return moveInput.action;
            }
        }
        public InputAction JumpInput
        {
            get
            {
                jumpInput.action.Enable();
                return jumpInput.action;
            }
        }

        [Header("Walk")]
        [SerializeField, Min(0)] private float maxWalkSpeed;
        [SerializeField, Min(0)] private float acceleration;
        [SerializeField, Min(0)] private float desceleration;
        [SerializeField, Min(0)] private float maxSlopeAngle;

        public float MaxWalkSpeed => maxWalkSpeed;
        public float Acceleration => acceleration;
        public float Desceleration => desceleration;
        public float MaxSlopeAngle => maxSlopeAngle;

        [Header("Jump")]
        [SerializeField, Min(0)] private float maxJumpPeak;
        [SerializeField, Min(0)] private float distanceToPeak;
        [SerializeField, Range(0, 0.3f)] private float jumpBufferDuration;
        [SerializeField, Min(0)] private float maxFallSpeed;
        [SerializeField, Min(0)] private float maxAirHorizontalSpeed;

        public float MaxJumpPeak => maxJumpPeak;
        public float DistanceToPeak => distanceToPeak;
        public float JumpBufferDuration => jumpBufferDuration;
        public float MaxFallSpeed => maxFallSpeed;
        public float MaxAirHorizontalSpeed => maxAirHorizontalSpeed;

        [Header("Animations")]
        [SerializeField] private float rotationSpeed = 1;

        public float RotationSpeed => rotationSpeed;
    }
}
