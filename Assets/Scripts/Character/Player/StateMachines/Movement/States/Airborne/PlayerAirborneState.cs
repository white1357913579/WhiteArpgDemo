using System.Collections;
using System.Collections.Generic;
using UnityEngine;


    public class PlayerAirborneState : PlayerMovementState
    {
        public PlayerAirborneState(PlayerMovemStateMachine playerMovemStateMachine) : base(playerMovemStateMachine)
        {
        }

        #region IState Methods
        public override void Enter()
        {
            base.Enter();

            stateMachine.Player.gameInputManager._inputAction.Disable();

            StartAnimation(stateMachine.Player.AnimationData.AirborneParameterHash);

            RestSprintState();
        }

        public override void Exit()
        {
            base.Exit();

            StopAnimation(stateMachine.Player.AnimationData.AirborneParameterHash);
        }
        #endregion

        #region Main Methods
        protected override void OnContactWithGround(Collider collider)
        {
            stateMachine.ChangeState(stateMachine.LightLandingState);
        }

        protected virtual void RestSprintState()
        {
            stateMachine.ReusableData.ShouldSprint = false;
        }
        #endregion
    }
