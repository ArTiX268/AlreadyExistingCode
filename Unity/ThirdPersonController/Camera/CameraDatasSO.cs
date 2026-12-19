using UnityEngine;
using UnityEngine.InputSystem;

namespace ArTiX.SoulsLike
{
    [CreateAssetMenu(fileName = "CameraDatasSO", menuName = "Scriptable Objects/CameraDatasSO")]
    public class CameraDatasSO : ScriptableObject
    {
        [SerializeField] private InputActionReference lookInput;

        public InputAction LookInput
        {
            get
            {
                lookInput.action.Enable();
                return lookInput.action;
            }
        }

        [Header("Base params")]
        [SerializeField, Min(0)] private float delayBeforeReturningToDefault;
        [SerializeField, Min(0)] private float speedToDefaultPitch;
        [SerializeField, Min(0)] private float speedToDefaultYaw;
        [SerializeField] private float defaultPitch;
        [SerializeField] private float defaultYaw = 0;
        [SerializeField] private float minPitch;
        [SerializeField] private float maxPitch;
        [SerializeField, Min(0)] private float xSensitivity;
        [SerializeField, Min(0)] private float ySensitivity;
        [SerializeField, Min(0)] private float catchupSpeedWhenMovingSideways = 2;
        [SerializeField] private bool inverseY;

        public float DelayBeforeReturningToDefault => delayBeforeReturningToDefault;
        public float SpeedToDefaultPitch => speedToDefaultPitch;
        public float SpeedToDefaultYaw => speedToDefaultYaw;
        public float DefaultPitch => defaultPitch;
        public float DefaultYaw => defaultYaw;
        public float MinPitch => minPitch;
        public float MaxPitch => maxPitch;
        public float XSensitivity => xSensitivity;
        public float YSensitivity => ySensitivity;
        public float CatchupSpeedWhenMovingSideways => catchupSpeedWhenMovingSideways;
        public float InverseY => inverseY ? 1 : -1;
    }
}
