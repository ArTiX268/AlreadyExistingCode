using ArTiX.Utils;

namespace ArTiX.SoulsLike.Player
{
    public abstract class PlayerMovementState : IState
    {
        protected readonly PlayerDataSO datas;
        protected readonly PlayerMovement movement;

        public PlayerMovementState(PlayerDataSO datas, PlayerMovement movement)
        {
            this.datas = datas;
            this.movement = movement;
        }

        public virtual void EnterState() { }
        public virtual void Update() { }
        public virtual void ExitState() { }
    }
}
