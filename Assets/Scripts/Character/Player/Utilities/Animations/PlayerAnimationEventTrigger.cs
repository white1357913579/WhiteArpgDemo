using System.Collections;
using System.Collections.Generic;
using UnityEngine;



    public class PlayerAnimationEventTrigger : MonoBehaviour
    {
        private Player player;

        private PlayerCombatController playerCombatController;

     
     
        private void Awake()
        {
            player = transform.parent.GetComponent<Player>();

            playerCombatController = transform.parent .GetComponent<PlayerCombatController>();

           
        }

        public void TriggerOnMovementStateAnimationEnterEvent()
        {
          if (IsInAnimationTranistion())
          {
            return;
          }

            Debug.Log("111");
            player.OnMovementStateAnimationEnterEvent();
        }

        public void TriggerOnMovementStateAnimationExitEvent()
        {

            player.OnMovementStateAnimationExitEvent();
        }

        public void TriggerOnMovementStateAnimationTranistionEvent()
        {
            player.OnMovementStateAnimationTranistionEvent();
        }

        private bool IsInAnimationTranistion(int layerIndex = 0)
        {
            return player.Animator.IsInTransition(layerIndex);
        }


        public void WeaponDisappear()
        {
          player.weapon.SetActive(false);

          player.Input.InputActions.Enable();

          player.Rigidbody.velocity = Vector3.zero;
        }


        public void  PlayFoodStep()
        {
           player.footStepAudioSource.Play();
        }
       
    }

