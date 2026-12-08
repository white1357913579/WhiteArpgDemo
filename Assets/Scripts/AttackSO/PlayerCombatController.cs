using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombatController : CombatControllerBase
{



    protected override void Update()
    {
        base.Update();
        
        CheckInput();
    }

    private void CheckInput()
    {

        if(GameInputManager.MainInstance.LAttack.Triggered)
        {
            if(_canExecuteCombo)
            {
                player.weapon.SetActive(true);

                //绑定到角色手腕为父物体，保持世界位置不飘
                player.weapon.transform.SetParent(player.wrist, false);

                player.Input.InputActions.Disable();

                
                ExecuteCombo();

                GameInputManager.MainInstance.LAttack.ResetTrigger();
            }
        }
    }
}
