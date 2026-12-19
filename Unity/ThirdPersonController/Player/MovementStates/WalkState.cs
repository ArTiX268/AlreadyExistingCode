using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    public class WalkState : PlayerMovementState
    {
        public WalkState(PlayerDataSO datas, PlayerMovement movement) : base(datas, movement)
        {
        }

        public override void EnterState()
        {
            movement.Gravity = 0;
            Debug.Log("Walk");
        }

        public override void Update()
        {
            Vector2 inputVector = datas.MoveInput.ReadValue<Vector2>();

            Vector3 camForward = Camera.main.transform.forward;
            camForward.y = 0;
            camForward.Normalize();
            Vector3 camRight = Camera.main.transform.right;
            camRight.y = 0;
            camRight.Normalize();

            Vector3 moveDirection = Vector3.ClampMagnitude(
                vector: camRight * inputVector.x + camForward * inputVector.y,
                maxLength: 1
            );

            Vector3 acceleration = inputVector != Vector2.zero ?
                moveDirection * datas.Acceleration : -movement.Velocity * datas.Desceleration;

            movement.Acceleration = acceleration;
        }
    }
}
