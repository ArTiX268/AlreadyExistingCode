using UnityEngine;

namespace ArTiX.SoulsLike.Player
{
    public class IdleState : PlayerMovementState
    {
        public IdleState(PlayerDataSO datas, PlayerMovement movement) : base(datas, movement)
        {
        }

        public override void EnterState()
        {
            movement.KillMovement();
            Debug.Log("Idle");
        }
    }
}
