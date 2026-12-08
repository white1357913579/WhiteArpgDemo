
    public class PlayerMovingState : PlayerGroundedState
    {
        public PlayerMovingState(PlayerMovemStateMachine playerMovemStateMachine) : base(playerMovemStateMachine)
        {
        }

        #region IState Methods
        public override void Enter()
        {
            base.Enter();

            StartAnimation(stateMachine.Player.AnimationData.MovingParameterHash);
        }

        public override void Exit()
        {
            base.Exit();

            StopAnimation(stateMachine.Player.AnimationData.MovingParameterHash);
        }
        #endregion
    }

