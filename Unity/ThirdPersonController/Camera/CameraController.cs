using ArTiX.SoulsLike.Player;
using ArTiX.Utils;
using System.Collections;
using UnityEngine;

namespace ArTiX.SoulsLike
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Transform cameraAnchor;
        [SerializeField] private CameraDatasSO datas;
        [SerializeField] private PlayerMovement playerMovement;

        private float yaw;
        private float pitch;

        private Vector3 lookRotation;

        private float speedToYaw;
        private float speedToPitch;

        private Coroutine pitchToDefaultCoroutine;
        private Coroutine yawToDefaultCoroutine;
        private bool returnYawToDefault;
        private bool returnPitchToDefault;

        private void Awake()
        {
            pitch = cameraAnchor.eulerAngles.x;
            yaw = cameraAnchor.eulerAngles.y;
        }

        private void LateUpdate()
        {
            Vector2 lookInput = datas.LookInput.ReadValue<Vector2>();

            if (lookInput != Vector2.zero)
            {
                KillCoroutine(ref yawToDefaultCoroutine);
                KillCoroutine(ref pitchToDefaultCoroutine);

                pitch += lookInput.y * datas.YSensitivity * datas.InverseY;
                pitch = Mathf.Clamp(pitch, datas.MinPitch, datas.MaxPitch);
                yaw += lookInput.x * datas.XSensitivity;
                yaw %= 360;

                returnYawToDefault = false;
                returnPitchToDefault = false;
            }
            else
            {
                if (playerMovement.Velocity.magnitude > Math.FLOAT_THRESHOLD)
                {
                    KillCoroutine(ref yawToDefaultCoroutine);

                    returnYawToDefault = false;
                    lookRotation = Quaternion.LookRotation(playerMovement.Velocity, Vector3.up).eulerAngles;
                    yaw = Mathf.LerpAngle(yaw, lookRotation.y, datas.CatchupSpeedWhenMovingSideways * Time.deltaTime);
                }
                else
                {
                    if (returnYawToDefault)
                    {
                        yaw = Mathf.SmoothDampAngle(yaw, lookRotation.y, ref speedToYaw, datas.SpeedToDefaultYaw);
                    }
                    else if (yawToDefaultCoroutine == null)
                    {
                        yawToDefaultCoroutine = StartCoroutine(YawToDefault());
                    }
                }

                if (returnPitchToDefault)
                {
                    pitch = Mathf.SmoothDampAngle(pitch, lookRotation.x + datas.DefaultPitch, ref speedToPitch,
                        datas.SpeedToDefaultPitch);
                }
                else if (pitchToDefaultCoroutine == null)
                {
                    pitchToDefaultCoroutine = StartCoroutine(PitchToDefault());
                }
            }

            cameraAnchor.rotation = Quaternion.Euler(pitch, yaw, 0);
        }

        private IEnumerator YawToDefault()
        {
            yield return new WaitForSeconds(datas.DelayBeforeReturningToDefault);

            returnYawToDefault = true;
            yawToDefaultCoroutine = null;
        }

        private IEnumerator PitchToDefault()
        {
            yield return new WaitForSeconds(datas.DelayBeforeReturningToDefault);

            returnPitchToDefault = true;
            pitchToDefaultCoroutine = null;
        }

        private void KillCoroutine(ref Coroutine coroutine)
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
                coroutine = null;
            }
        }
    }
}
