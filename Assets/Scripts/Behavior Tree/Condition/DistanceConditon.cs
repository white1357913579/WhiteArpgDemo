using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;


public class DistanceConditon : FSMCondition
{
    
    private float distanceToPlayer;
    [SerializeField]
    private float checkDistance;

    [SerializeField]
    private bool usePatrolPos=false;
    public override TaskStatus OnUpdate()
    {
        if(fsm.targetPoint == null)
         return TaskStatus.Failure;

        distanceToPlayer = (fsm.transform.position - (usePatrolPos ? fsm.patrolPos : fsm.targetPoint.position)).sqrMagnitude;

       if(distanceToPlayer > checkDistance * checkDistance)
            return TaskStatus.Success;
       else
            return TaskStatus.Failure;
    }
}
