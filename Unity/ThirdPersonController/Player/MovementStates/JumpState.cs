
using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    public class JumpState : PlayerMovementState
    {
        public JumpState(PlayerDataSO datas, PlayerMovement movement) : base(datas, movement)
        {
        }

        public override void EnterState()
        {
            Debug.Log("Jump");

            movement.Gravity = GetGravity();
            movement.SetYVelocity(InitialJumpVelocity());

            movement.IsJumping = true;
        }

        private float InitialJumpVelocity()
        {
            return 2 * datas.MaxJumpPeak * datas.MaxWalkSpeed / datas.DistanceToPeak;
        }

        private float GetGravity()
        {
            return (-2 * datas.MaxJumpPeak * datas.MaxAirHorizontalSpeed * datas.MaxAirHorizontalSpeed) /
                (datas.DistanceToPeak * datas.DistanceToPeak);
        }

        public override void ExitState()
        {
            movement.IsJumping = false;
            movement.Gravity = 0;
        }
    }
}
