namespace Com.IsartDigital.Rush
{
    public class StateMachine
    {
        private IState currentState;

        public void Update()
        {
            currentState?.Update();
        }

        public void SwitchState(IState newState)
        {
            if (currentState == newState) return;

            currentState?.ExitState();
            currentState = newState;
            currentState?.EnterState();
        }
    }
}
