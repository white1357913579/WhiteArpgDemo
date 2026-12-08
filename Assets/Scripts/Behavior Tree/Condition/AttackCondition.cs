using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;


public class AttackCondition : FSMCondition
{
    public SharedVector3 dir;

    private Vector3 temp;

    [SerializeField] private float angleOffset = 0;

    [SerializeField] private bool ignoreY = false;

    public override TaskStatus OnUpdate()
    {
        if(fsm.targetPoint == null)
         return TaskStatus.Failure;

        dir.Value = (fsm.transform.position-fsm.targetPoint.position).normalized;

        temp = dir.Value;

        if(ignoreY)
        {
            temp.y = 0;
        }

        if(Vector3.Angle(fsm.transform.forward.normalized,temp)>=(angleOffset))
            return TaskStatus.Success;
        else
            return TaskStatus.Failure;

    }
}
