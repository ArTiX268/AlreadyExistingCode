using ArTiX.Utils;
using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    public class PlayerVisual : MonoBehaviour
    {
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerDataSO datas;

        private Vector3 horizontalVelocity;

        private void LateUpdate()
        {
            if (movement.Velocity.magnitude > Math.FLOAT_THRESHOLD)
            {
                horizontalVelocity = movement.Velocity;
                horizontalVelocity.y = 0;
            }

            transform.rotation =
                Quaternion.Slerp(
                    a: transform.rotation,
                    b: Quaternion.LookRotation(horizontalVelocity, Vector3.up),
                    Time.deltaTime * datas.RotationSpeed
                );
        }
    }
}
