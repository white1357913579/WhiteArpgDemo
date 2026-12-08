using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

public class ChaseAction : FSMAction
{
    [SerializeField]
    private bool usePatrolPos = false;
    public override TaskStatus OnUpdate()
    {
      if(fsm.targetPoint != null)
        {
            fsm.agent.destination = usePatrolPos ? fsm.patrolPos : fsm.targetPoint.position;
        }
      return TaskStatus.Success;
    }
}
