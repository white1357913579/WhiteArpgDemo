using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

public class AttackAction : FSMAction
{
    public EnemyCombatController enemyCombatController;

    

    public override TaskStatus OnUpdate()
    {
        if (fsm.targetPoint != null)
        {
            fsm.agent.destination = fsm.targetPoint.position;
        }

        fsm.animator.Play("EnemyAttack");

        enemyCombatController._runningEventIndex.Rest();

        return TaskStatus.Success;

      

    }

    



}
