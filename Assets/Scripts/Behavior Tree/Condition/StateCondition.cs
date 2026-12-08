using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
public class StateCondition : FSMCondition
{
    [SerializeField]
    private EnemyState state;

    public override TaskStatus OnUpdate()
    {
        if (fsm.currentState == state)
            return TaskStatus.Success;
        else
            return TaskStatus.Failure;
    }
}
